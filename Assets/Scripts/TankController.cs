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

        // Reacquire the camera if the scene camera was recreated (for example,
        // after restarting the game). Never overwrite the turret with an invalid ray.
        if (aimCamera == null)
        {
            aimCamera = Camera.main;
            if (aimCamera == null) aimCamera = FindObjectOfType<Camera>();
        }
        if (aimCamera == null) return;

        Vector3 mousePosition = Input.mousePosition;
        // Keep the pointer on the game view so edge/out-of-window coordinates
        // cannot produce an unusable screen ray.
        Rect view = aimCamera.pixelRect;
        mousePosition.x = Mathf.Clamp(mousePosition.x, view.xMin, view.xMax);
        mousePosition.y = Mathf.Clamp(mousePosition.y, view.yMin, view.yMax);

        Ray ray = aimCamera.ScreenPointToRay(mousePosition);
        Vector3 direction = Vector3.zero;

        // Preferred path: intersect the ray with the horizontal arena plane.
        Plane ground = new Plane(Vector3.up, Vector3.zero);
        if (ground.Raycast(ray, out float distance) && distance >= 0f)
        {
            Vector3 point = ray.GetPoint(distance);
            direction = point - Turret.position;
            direction.y = 0f;
        }

        // Fallback for a parallel/behind-camera ray: use the ray's horizontal
        // direction at a fixed distance instead of leaving aim stuck.
        if (direction.sqrMagnitude < 0.01f)
        {
            direction = Vector3.ProjectOnPlane(ray.direction, Vector3.up);
            if (Vector3.Dot(direction, aimCamera.transform.forward) < 0f)
                direction = -direction;
        }

        if (direction.sqrMagnitude > 0.01f)
            Turret.rotation = Quaternion.LookRotation(direction.normalized, Vector3.up);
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
