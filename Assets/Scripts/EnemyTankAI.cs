using UnityEngine;

public class EnemyTankAI : MonoBehaviour
{
    public Transform Target;
    private TankController tank;
    private float thinkTimer;
    private float fireTimer;
    private Vector3 roamDirection;
    private int hitPoints = 1;
    private int kind;
    public int ScoreValue => kind == 2 ? 250 : (kind == 1 ? 150 : 100);

    private void Awake() { tank = GetComponent<TankController>(); tank.IsPlayer = false; }
    public void Configure(int type, int level)
    {
        kind = type;
        hitPoints = type == 2 ? 3 : 1;
        tank.MoveSpeed = type == 1 ? 3.5f : (type == 2 ? 1.65f : 2.15f);
        tank.FireCooldown = type == 1 ? .85f : (type == 2 ? 1.35f : 1.1f);
        if (type == 2)
        {
            transform.localScale = Vector3.one * 1.18f;
            var renderer = GetComponentInChildren<Renderer>();
            if (renderer != null) renderer.material.color = new Color(.35f,.38f,.48f);
        }
        else if (type == 1)
        {
            var renderer = GetComponentInChildren<Renderer>();
            if (renderer != null) renderer.material.color = new Color(.95f,.68f,.18f);
        }
    }
    private void Update()
    {
        if (Target == null) return;
        thinkTimer -= Time.deltaTime;
        fireTimer -= Time.deltaTime;
        Vector3 toTarget = Target.position - transform.position;
        toTarget.y = 0;
        if (thinkTimer <= 0)
        {
            thinkTimer = Random.Range(.8f, 1.8f);
            roamDirection = toTarget.magnitude < 7f ? Vector3.Cross(toTarget.normalized, Vector3.up) * (Random.value > .5f ? 1 : -1) : toTarget.normalized;
        }
        // Keep every enemy tank inside the arena. The outer wall blocks are centered
        // at +/-10 with a 1-unit thickness; leave extra clearance for the tank hull.
        const float arenaLimit = 8.65f;
        Vector3 position = transform.position;
        Vector3 move = roamDirection;

        // Turn back toward the arena before reaching an edge. This also prevents
        // diagonal movement from slipping past the thin wall-collision ray.
        if (position.x > arenaLimit - 1f) move.x = Mathf.Min(move.x, -0.35f);
        else if (position.x < -arenaLimit + 1f) move.x = Mathf.Max(move.x, 0.35f);
        if (position.z > arenaLimit - 1f) move.z = Mathf.Min(move.z, -0.35f);
        else if (position.z < -arenaLimit + 1f) move.z = Mathf.Max(move.z, 0.35f);

        move.y = 0f;
        if (move.sqrMagnitude < 0.01f) move = -position;
        move.Normalize();

        // SphereCastAll can report colliders belonging to this tank. Ignore our
        // own hierarchy so the AI does not mistake its hull for a wall and reverse.
        RaycastHit[] blocks = Physics.SphereCastAll(position + Vector3.up * .35f, .48f, move, .85f);
        bool blocked = false;
        foreach (RaycastHit hit in blocks)
        {
            if (hit.collider == null) continue;
            Transform hitTransform = hit.collider.transform;
            if (hitTransform == transform || hitTransform.IsChildOf(transform)) continue;
            blocked = true;
            break;
        }
        if (blocked)
        {
            move = Vector3.ProjectOnPlane(-move + Vector3.Cross(Vector3.up, move) * (Random.value > .5f ? 1f : -1f), Vector3.up).normalized;
            thinkTimer = 0f;
        }

        position += move * tank.MoveSpeed * Time.deltaTime;
        position.x = Mathf.Clamp(position.x, -arenaLimit, arenaLimit);
        position.z = Mathf.Clamp(position.z, -arenaLimit, arenaLimit);
        transform.position = position;

        if (move.sqrMagnitude > .01f)
            transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(move), 5f * Time.deltaTime);
        tank.AimAt(Target.position);
        if (fireTimer <= 0 && toTarget.magnitude < 13f)
        {
            fireTimer = Random.Range(tank.FireCooldown, tank.FireCooldown + .65f);
            tank.Fire();
        }
    }

    public void TakeHit()
    {
        hitPoints--;
        if (hitPoints > 0)
        {
            TankEffects.Burst(transform.position, Vector3.up, new Color(.95f,.45f,.15f), 5);
            return;
        }
        GameBootstrap.Instance.EnemyDestroyed(this);
        TankEffects.Burst(transform.position, Vector3.up, new Color(1f,.35f,.12f), 14);
        Destroy(gameObject);
    }
}
