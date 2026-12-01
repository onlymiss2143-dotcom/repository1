using UnityEngine;

public class npc : MonoBehaviour
{
    int health = 5;
    float speed = 1.2f;
    int level = 1;
    void Start()
    {
        print("Здоровье", health);
    }
    void Update()
    {
        health = health + level;
        Vector3 newPosition = transform.position;
        newPosition.z += speed * Time.deltaTime;
        transform.position = newPosition;
    }
}
