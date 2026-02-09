using UnityEngine;

public class ParkingSlotMarker : MonoBehaviour
{
    public bool isOccupied = false;
    
    void OnDrawGizmos()
    {
        // Рисуем разметку в редакторе
        Gizmos.color = isOccupied ? Color.red : Color.green;
        
        // Парковочное место (3x5 метров)
        Vector3 size = new Vector3(3f, 0.1f, 5f);
        Gizmos.DrawWireCube(transform.position + Vector3.up * 0.1f, size);
        
        // Стрелка направления
        Gizmos.color = Color.blue;
        Vector3 forward = transform.forward * 2.5f;
        Gizmos.DrawLine(transform.position, transform.position + forward);
        Gizmos.DrawLine(transform.position + forward, transform.position + forward - transform.right * 0.5f);
        Gizmos.DrawLine(transform.position + forward, transform.position + forward + transform.right * 0.5f);
    }
    
    void OnTriggerStay(Collider other)
    {
        if (other.CompareTag("Car"))
        {
            isOccupied = true;
        }
    }
    
    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Car"))
        {
            isOccupied = false;
        }
    }
}