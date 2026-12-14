using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform Target;
    private Vector3 offset;
    private void Start() { if (Target != null) offset = transform.position - Target.position; }
    private void LateUpdate()
    {
        if (Target == null) return;
        Vector3 desired = Target.position + offset;
        transform.position = Vector3.Lerp(transform.position, desired, 4f * Time.deltaTime);
    }
}
