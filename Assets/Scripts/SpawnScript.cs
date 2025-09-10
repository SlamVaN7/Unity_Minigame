using UnityEngine;

public class SpawnScript : MonoBehaviour
{
    public GameObject asteroid;
    public float offSet = 0;
    public float spawnRate = 2;
    private float timer = 0;
    void Update() {
        
        if (timer < spawnRate)
        {
            timer += Time.deltaTime;
        }
        else
        {
            Instantiate(asteroid, new Vector3(transform.position.x + Random.Range(-offSet, offSet), transform.position.y, transform.position.z), Quaternion.Euler(new Vector3(0, 0, Random.Range(0, 360))));
            timer = 0;
        }
    }
}
