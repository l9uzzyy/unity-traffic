using UnityEngine;

public class CarDriver : MonoBehaviour
{
    public enum Destination { Straight, Parking }
    
    public float speed = 5f;
    public float turnSpeed = 120f;
    
    private Destination currentDestination;
    private Transform targetParkingSpot;
    private Transform[] allParkingSpots;
    private bool hasParked = false;
    
    void Update()
    {
        switch (currentDestination)
        {
            case Destination.Straight:
                MoveStraight();
                break;
                
            case Destination.Parking:
                MoveToParking();
                break;
        }
    }
    
    void MoveStraight()
    {
        // Просто едем вперед
        transform.Translate(Vector3.forward * speed * Time.deltaTime);
    }
    
    void MoveToParking()
    {
        if (hasParked) return;
        
        if (targetParkingSpot == null && allParkingSpots != null)
        {
            // Выбираем свободное место
            foreach (Transform spot in allParkingSpots)
            {
                // Проверяем, свободно ли место (простая проверка)
                Collider[] colliders = Physics.OverlapBox(spot.position, new Vector3(1, 1, 2));
                bool occupied = false;
                
                foreach (Collider col in colliders)
                {
                    if (col.CompareTag("Car") && col.gameObject != gameObject)
                    {
                        occupied = true;
                        break;
                    }
                }
                
                if (!occupied)
                {
                    targetParkingSpot = spot;
                    break;
                }
            }
            
            // Если все места заняты - едем прямо
            if (targetParkingSpot == null)
            {
                currentDestination = Destination.Straight;
                return;
            }
        }
        
        if (targetParkingSpot != null)
        {
            // Поворачиваем к парковочному месту
            Vector3 direction = targetParkingSpot.position - transform.position;
            direction.y = 0;
            
            if (direction.magnitude > 0.5f)
            {
                // Поворот
                Quaternion targetRotation = Quaternion.LookRotation(direction);
                transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, turnSpeed * Time.deltaTime);
                
                // Движение
                transform.Translate(Vector3.forward * speed * Time.deltaTime);
            }
            else
            {
                // Приехали - паркуемся
                ParkCar();
            }
        }
    }
    
    void ParkCar()
    {
        // Ставим точно на место
        transform.position = targetParkingSpot.position;
        transform.rotation = targetParkingSpot.rotation;
        hasParked = true;
        speed = 0f; // Останавливаемся
    }
    
    public void SetDestination(Destination dest, Transform[] parkingSpots = null)
    {
        currentDestination = dest;
        allParkingSpots = parkingSpots;
    }
}