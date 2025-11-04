using UnityEngine;

public class TopDownCameraFollow : MonoBehaviour
{
    public Transform target; // pos
    public float height = 20f; //Dist vert
    public float smooth = 5f; // quanto maior mais suave


    private Vector3 offset; //salva o Y fixo

    
    void Start()
    {
        offset = transform.position - target.position;
        offset.y = height;
    }

    
    void LateUpdate()
    {
        if (!target) return;

        Vector3 desiredPos = target.position + offset;
        desiredPos.y = height;

        transform.position = 
            Vector3.Lerp(transform.position, desiredPos, Time.deltaTime * smooth);

    }
}
