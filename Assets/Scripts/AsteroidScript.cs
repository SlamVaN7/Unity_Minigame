using UnityEngine;

public class AsteroidScript : MonoBehaviour
{
    public LogicScript logic;
    public float movingSpeed;
    public float yDeadzone;

    private float rotationNumber;
    void Start()
    {
        logic = GameObject.FindGameObjectWithTag("logic").GetComponent<LogicScript>();
        rotationNumber = Random.Range(-20, 20);
    }

    void Update()
    {
        transform.position += Vector3.down
                            * movingSpeed
                            * Time.deltaTime;

        transform.eulerAngles += new Vector3(0, 0, rotationNumber)
                            * Time.deltaTime;

        if (transform.position.y < yDeadzone)
        {
            Destroy(gameObject);
            logic.scoreAdd(-1);
        }
    }
}
