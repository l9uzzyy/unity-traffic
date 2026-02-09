using UnityEngine;

public class Destroyer : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        // Если машина заехала в триггер
        Destroy(other.gameObject);
    }
}