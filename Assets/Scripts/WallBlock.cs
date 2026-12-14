using UnityEngine;

public class WallBlock : MonoBehaviour
{
    public int HitPoints = 2;
    private bool destroyed;

    public void TakeHit()
    {
        if (destroyed) return;
        HitPoints--;
        if (HitPoints <= 0)
        {
            destroyed = true;
            TankEffects.Burst(transform.position, Vector3.up, new Color(.8f,.42f,.2f), 12);
            Destroy(gameObject);
        }
        else
        {
            transform.localScale *= .92f;
            var renderer = GetComponent<Renderer>();
            if (renderer != null) renderer.material.color = new Color(.42f,.25f,.16f);
        }
    }
}
