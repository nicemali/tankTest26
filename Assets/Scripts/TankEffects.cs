using UnityEngine;

public static class TankEffects
{
    public static void Burst(Vector3 position, Vector3 normal, Color color, int count = 7)
    {
        var flash = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        flash.name = "Impact Flash";
        flash.transform.position = position;
        flash.transform.localScale = Vector3.one * .18f;
        var collider = flash.GetComponent<Collider>();
        if (collider != null) Object.Destroy(collider);
        var renderer = flash.GetComponent<Renderer>();
        var shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null) shader = Shader.Find("Standard");
        renderer.material = new Material(shader);
        renderer.material.color = color;
        Object.Destroy(flash, .12f);

        for (int i = 0; i < count; i++)
        {
            var spark = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            spark.name = "Impact Spark";
            spark.transform.position = position + Random.insideUnitSphere * .12f;
            spark.transform.localScale = Vector3.one * Random.Range(.045f,.09f);
            var sparkCollider = spark.GetComponent<Collider>();
            if (sparkCollider != null) Object.Destroy(sparkCollider);
            var sparkRenderer = spark.GetComponent<Renderer>();
            sparkRenderer.material = new Material(shader);
            sparkRenderer.material.color = color;
            var motion = spark.AddComponent<ImpactSpark>();
            motion.Velocity = (Random.onUnitSphere + normal * .5f).normalized * Random.Range(2f,5f);
            Object.Destroy(spark, .35f);
        }
    }
}

public class ImpactSpark : MonoBehaviour
{
    public Vector3 Velocity;
    private void Update()
    {
        transform.position += Velocity * Time.deltaTime;
        Velocity += Vector3.down * 7f * Time.deltaTime;
        transform.localScale *= 1f - 2.2f * Time.deltaTime;
    }
}
