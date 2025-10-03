using UnityEngine;

public class SpinningTop : MonoBehaviour
{
    [Header("Rotation Settings")]
    public float spinSpeed = 500f; 
    public Vector3 spinAxis = Vector3.up; 

    void Update()
    {
        transform.Rotate(spinAxis * spinSpeed * Time.deltaTime, Space.World);
    }
}
