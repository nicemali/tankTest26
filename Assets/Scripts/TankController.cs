using UnityEngine;

public class TankController : MonoBehaviour
{
    public Transform Turret;
    public bool IsPlayer;
    public Color BodyColor;
    public float MoveSpeed = 4.2f;
    public float FireCooldown = .55f;
    private float nextFire;
    private float boostTimer;
    private Camera aimCamera;
    public void ApplySpeedBoost(float seconds) { boostTimer = Mathf.Max(boostTimer, seconds); }

    private void Update()
    {
        if (!IsPlayer) return;
        if (aimCamera == null)
        {
            aimCamera = Camera.main;
            if (aimCamera == null) aimCamera = FindObjectOfType<Camera>();
        }
        boostTimer = Mathf.Max(0, boostTimer - Time.deltaTime);
        float x = 0, z = 0;
        if (Input.GetKey(KeyCode.W)) z += 1;
        if (Input.GetKey(KeyCode.S)) z -= 1;
        if (Input.GetKey(KeyCode.A)) x -= 1;
        if (Input.GetKey(KeyCode.D)) x += 1;
        Vector3 move = new Vector3(x,0,z).normalized;
        if (move.sqrMagnitude > .01f)
        {
            float distance = MoveSpeed * (boostTimer > 0 ? 1.55f : 1f) * Time.deltaTime;
            Vector3 origin = transform.position + Vector3.up * .25f;
            if (!Physics.SphereCast(origin, .48f, move, out RaycastHit block, distance + .12f))
                transform.position += move * distance;
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(move), 12f * Time.deltaTime);
        }
        AimAtMouse();
        if (Input.GetMouseButton(0) && Time.time >= nextFire) Fire();
    }

    private void AimAtMouse()
    {
        if (Turret == null) return;

        // The arena camera is orthographic. A ray/ground-plane intersection
        // fails for mouse positions above the camera horizon, which made the
        // player's turret appear to stop responding in part of the screen.
        // Convert the mouse position to a point in front of the camera instead;
        // this works across the entire game view with an orthographic camera.
        if (aimCamera == null || !aimCamera.isActiveAndEnabled)
        {
            aimCamera = Camera.main;
            if (aimCamera == null)
            {
                Camera[] cameras = FindObjectsOfType<Camera>();
                foreach (Camera candidate in cameras)
                {
                    if (candidate != null && candidate.isActiveAndEnabled)
                    {
                        aimCamera = candidate;
                        break;
                    }
                }
            }
        }
        if (aimCamera == null) return;

        Vector3 mousePosition = Input.mousePosition;
        Rect view = aimCamera.pixelRect;
        mousePosition.x = Mathf.Clamp(mousePosition.x, view.xMin, view.xMax);
        mousePosition.y = Mathf.Clamp(mousePosition.y, view.yMin, view.yMax);

        float depth = Mathf.Max(20f, Vector3.Distance(aimCamera.transform.position, Turret.position) + 20f);
        Vector3 screenPoint = aimCamera.ScreenToWorldPoint(
            new Vector3(mousePosition.x, mousePosition.y, depth));

        Vector3 direction = screenPoint - Turret.position;
        direction.y = 0f;
        if (direction.sqrMagnitude < 0.0001f) return;

        float worldYaw = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;
        // Turret is a child of the hull. Apply the desired world yaw as a local
        // yaw relative to the hull, so hull steering never cancels mouse aiming.
        float localYaw = worldYaw - transform.eulerAngles.y;
        Turret.localRotation = Quaternion.Euler(0f, localYaw, 0f);
    }

    public void AimAt(Vector3 point)
    {
        if (Turret == null) return;
        Vector3 d = point - Turret.position; d.y = 0;
        if (d.sqrMagnitude > .1f) Turret.rotation = Quaternion.LookRotation(d);
    }

    public void Fire()
    {
        if (Time.time < nextFire) return;
        nextFire = Time.time + FireCooldown;
        Vector3 direction = Turret != null ? Turret.forward : transform.forward;
        Vector3 start = (Turret != null ? Turret.position : transform.position) + direction * .95f + Vector3.up * .12f;
        var shot = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        shot.name = "Tank Shell";
        shot.transform.position = start;
        shot.transform.localScale = Vector3.one * .24f;
        shot.GetComponent<Renderer>().material.color = new Color(1f,.78f,.22f);
        var col = shot.GetComponent<Collider>(); Destroy(col);
        var projectile = shot.AddComponent<TankProjectile>();
        projectile.Direction = direction.normalized;
        projectile.OwnerIsPlayer = IsPlayer;
        projectile.Owner = transform;
    }
}
