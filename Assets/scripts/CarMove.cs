using UnityEngine;

public class CarMove : MonoBehaviour
{
    public float speed = 5f;  // Скорость
    
    void Update()
    {
        // Просто едем вперед
        transform.position += transform.forward * speed * Time.deltaTime;
    }
}