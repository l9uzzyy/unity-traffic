using UnityEngine;
using System.Collections;

public class CarSpawner : MonoBehaviour
{
    public GameObject carPrefab;      // Префаб машины
    public float spawnTime = 2f;      // Каждые 2 секунды
    public Transform[] spawnPoints;   // Где появляться
    
    void Start()
    {
        // Запускаем спавн каждые spawnTime секунд
        InvokeRepeating("SpawnCar", 1f, spawnTime);
    }
    
    void SpawnCar()
    {
        if (spawnPoints.Length == 0) return;
        if (carPrefab == null) return;
        
        // Берем случайную точку
        int index = Random.Range(0, spawnPoints.Length);
        Transform point = spawnPoints[index];
        
        // Создаем машину
        GameObject car = Instantiate(carPrefab, point.position, point.rotation);
    }
}