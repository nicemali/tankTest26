using UnityEngine;

public class SupplyPickup : MonoBehaviour
{
    private float life = 12f;
    private Vector3 baseScale;
    private void Start() { baseScale = transform.localScale; }

    private void Update()
    {
        life -= Time.deltaTime;
        transform.Rotate(0, 90f * Time.deltaTime, 0);
        transform.localScale = baseScale * (1f + Mathf.Sin(Time.time * 5f) * .12f);
        if (life <= 0) { Destroy(gameObject); return; }
        var player = FindObjectOfType<TankController>();
        if (player != null && player.IsPlayer && Vector3.Distance(player.transform.position, transform.position) < 1.05f)
        {
            GameBootstrap.Instance.CollectPickup();
            TankEffects.Burst(transform.position, Vector3.up, new Color(.2f,.85f,1f), 10);
            Destroy(gameObject);
        }
    }
}
