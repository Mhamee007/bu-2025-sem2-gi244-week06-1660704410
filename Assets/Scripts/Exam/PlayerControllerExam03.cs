using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerControllerExam03 : MonoBehaviour
{
    public float speed;
    public float xRange = 10;
    public GameObject projectilePrefab;

    public bool enableAutoFireMode = true;
    public float autoFireInterval = 1f;
    public float nextSpawnTime;

    private float horizontalInput;
    private InputAction moveAction;
    private InputAction shootAction;

    private void Awake()
    {
        moveAction = InputSystem.actions.FindAction("Move");
        //shootAction = InputSystem.actions.FindAction("Shoot");
        
    }

    // Update is called once per frame
    void Update()
    {
        horizontalInput = moveAction.ReadValue<Vector2>().x;
        transform.Translate(horizontalInput * speed * Time.deltaTime * Vector3.right);

        if (transform.position.x < -xRange)
        {
            transform.position = new Vector3(-xRange, transform.position.y, transform.position.z);
        }
        if (transform.position.x > xRange)
        {
            transform.position = new Vector3(xRange, transform.position.y, transform.position.z);
        }

        /*if (shootAction.triggered)
        {
            Instantiate(projectilePrefab, transform.position, transform.rotation);
        }*/

        Shoot();
    }

    void Shoot()
    {
        if (enableAutoFireMode == true)
        {
            if (nextSpawnTime <= Time.time)
            {
                nextSpawnTime = Time.time + autoFireInterval;
                Instantiate(projectilePrefab, transform.position, transform.rotation);
            }
        }
       
    }
}
