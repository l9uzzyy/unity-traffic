using UnityEngine;

public class TrafficSystem : MonoBehaviour
{
    public GameObject carPrefab;            // Один префаб для всех машин
    public Transform[] roadStartPoints;     // Начало дороги
    public Transform[] parkingStartPoints;  // Начало поворота на парковку
    public Transform[] parkingSlots;        // Места на парковке
    
    public float spawnDelay = 3f;           // Задержка между машинами
    public int parkingPercent = 30;         // Процент машин на парковку
    
    private float timer;
    
    void Update()
    {
        timer += Time.deltaTime;
        
        if (timer >= spawnDelay)
        {
            CreateCar();
            timer = 0f;
        }
    }
    
    void CreateCar()
    {
        // Случайно решаем: парковка или дорога
        bool goToParking = Random.Range(0, 100) < parkingPercent;
        
        Transform startPoint;
        CarDriver.Destination destination;
        
        if (goToParking && parkingStartPoints.Length > 0 && parkingSlots.Length > 0)
        {
            // Машина на парковку
            startPoint = parkingStartPoints[Random.Range(0, parkingStartPoints.Length)];
            destination = CarDriver.Destination.Parking;
        }
        else
        {
            // Машина прямо по дороге
            startPoint = roadStartPoints[Random.Range(0, roadStartPoints.Length)];
            destination = CarDriver.Destination.Straight;
        }
        
        // Создаем машину
        GameObject car = Instantiate(carPrefab, startPoint.position, startPoint.rotation);
        
        // Настраиваем ее маршрут
        CarDriver driver = car.GetComponent<CarDriver>();
        driver.SetDestination(destination, parkingSlots);
    }
}