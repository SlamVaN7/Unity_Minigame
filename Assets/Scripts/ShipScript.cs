using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class ShipScript : MonoBehaviour
{
    public GameObject bullet;
    public Rigidbody2D shipRigid;
    public Animator animator;

    public float spawnDistanceFromCenter;
    public float Speed = 15;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        print(Camera.main.orthographicSize);
        print(Camera.main.aspect);
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.leftArrowKey.isPressed)
        {
            shipRigid.linearVelocityX -= Speed * Time.deltaTime;
            animator.SetBool("turningLeft", true);
        }
        else
        {
            animator.SetBool("turningLeft", false);
        }

        if (Keyboard.current.rightArrowKey.isPressed)
        {
            shipRigid.linearVelocityX += Speed * Time.deltaTime;
            animator.SetBool("turningRight", true);
        }
        else
        {
            animator.SetBool("turningRight", false);
        }

        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            Instantiate(bullet, new Vector3(transform.position.x, transform.position.y + spawnDistanceFromCenter, 1), transform.rotation);
        }

        if (transform.position.x > (Camera.main.orthographicSize * Camera.main.aspect) + (transform.localScale.x / 2) + 1)
        {
            transform.position = new Vector3(-((Camera.main.orthographicSize * Camera.main.aspect) + (transform.localScale.x / 2)),
                                            transform.position.y,
                                            transform.position.z);
        }

        if (transform.position.x < -((Camera.main.orthographicSize * Camera.main.aspect) + (transform.localScale.x / 2) + 1))
        {
            transform.position = new Vector3((Camera.main.orthographicSize * Camera.main.aspect) + (transform.localScale.x / 2),
                                            transform.position.y,
                                            transform.position.z);
        }
    }
}
