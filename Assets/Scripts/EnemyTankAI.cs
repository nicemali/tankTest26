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
        Vector3 move = roamDirection;
        if (Physics.Raycast(transform.position + Vector3.up*.3f, move, 1.1f)) move = -move;
        transform.position += move * tank.MoveSpeed * Time.deltaTime;
        if (move.sqrMagnitude > .01f) transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(move), 5f*Time.deltaTime);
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
