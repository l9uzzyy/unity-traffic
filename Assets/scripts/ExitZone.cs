using UnityEngine;

public class ExitZone : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        // Уничтожаем только машины, которые не припаркованы
        CarDriver car = other.GetComponent<CarDriver>();
        if (car != null)
        {
            Destroy(other.gameObject, 1f);
        }
    }
}