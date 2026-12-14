using UnityEngine;

public class EnemyTankAI : MonoBehaviour
{
    public Transform Target;
    private TankController tank;
    private float thinkTimer;
    private float fireTimer;
    private Vector3 roamDirection;

    private void Awake() { tank = GetComponent<TankController>(); tank.IsPlayer = false; }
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
        transform.position += move * 2.15f * Time.deltaTime;
        if (move.sqrMagnitude > .01f) transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.LookRotation(move), 5f*Time.deltaTime);
        tank.AimAt(Target.position);
        if (fireTimer <= 0 && toTarget.magnitude < 13f)
        {
            fireTimer = Random.Range(1.1f,2f);
            tank.Fire();
        }
    }

    public void TakeHit()
    {
        GameBootstrap.Instance.EnemyDestroyed(this);
        Destroy(gameObject);
    }
}
