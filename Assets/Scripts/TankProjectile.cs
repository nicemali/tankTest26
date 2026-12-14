using UnityEngine;

public class TankProjectile : MonoBehaviour
{
    public Vector3 Direction;
    public bool OwnerIsPlayer;
    public float Speed = 13f;
    private float life = 3f;

    private void Update()
    {
        float step = Speed * Time.deltaTime;
        if (Physics.Raycast(transform.position, Direction, out RaycastHit hit, step))
        {
            var enemy = hit.collider.GetComponentInParent<EnemyTankAI>();
            var player = hit.collider.GetComponentInParent<TankController>();
            if (OwnerIsPlayer && enemy != null) enemy.TakeHit();
            else if (!OwnerIsPlayer && player != null && player.IsPlayer) GameBootstrap.Instance.PlayerHit();
            else
            {
                var wall = hit.collider.GetComponentInParent<WallBlock>();
                if (wall != null) wall.TakeHit();
                TankEffects.Burst(hit.point, hit.normal, OwnerIsPlayer ? new Color(1f,.72f,.2f) : new Color(.9f,.28f,.18f));
            }
            Destroy(gameObject);
            return;
        }
        transform.position += Direction * step;
        life -= Time.deltaTime;
        if (life <= 0) Destroy(gameObject);
    }
}
