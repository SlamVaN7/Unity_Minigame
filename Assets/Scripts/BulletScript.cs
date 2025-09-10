using JetBrains.Annotations;
using UnityEngine;

public class BulletScript : MonoBehaviour
{
    public LogicScript logic;
    public GameObject explosion;
    public float speed = 8;
    public float yDeadzone;
    void Start()
    {
        logic = GameObject.FindGameObjectWithTag("logic").GetComponent<LogicScript>();
    }

    void Update()
    {
        transform.position += Vector3.up * speed * Time.deltaTime;

        if (transform.position.y > yDeadzone)
        {
            Destroy(gameObject);
            logic.scoreAdd(-1);
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        Instantiate(explosion, new Vector3(collision.contacts[0].point.x, collision.contacts[0].point.y, -2), transform.rotation).GetComponent<ParticleSystem>().Play();
        Destroy(gameObject);
        Destroy(collision.collider.gameObject);
        logic.scoreAdd(1);
    }
}
