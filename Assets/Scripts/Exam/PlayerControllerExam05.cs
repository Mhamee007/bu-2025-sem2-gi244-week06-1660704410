using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerControllerExam05 : MonoBehaviour
{
    public float speed;
    public float xRange = 10;
    public GameObject projectilePrefab;


    // Exam 05 ...
    public int maxBulletCount = 10;
    public int currentBullet;
    public float bulletRegenerateCooldown;


    // ...

    private float horizontalInput;
    private InputAction moveAction;
    private InputAction shootAction;

    private void Awake()
    {
        moveAction = InputSystem.actions.FindAction("Move");
        shootAction = InputSystem.actions.FindAction("Shoot");
        currentBullet = maxBulletCount;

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

        
        Shoot();
        if (Time.time >= bulletRegenerateCooldown)
        {
            if (currentBullet < maxBulletCount)
            {
                currentBullet++;
                bulletRegenerateCooldown = Time.time + 5f;
                Debug.Log("Reloading");
            }


        }


    }
    void Shoot()
    {
        if (shootAction.triggered)
        {
          
            Debug.Log(currentBullet);
            

            if (currentBullet > 0)
            {
                Instantiate(projectilePrefab, transform.position, transform.rotation);
                currentBullet--;

                

            }
            else
            {
                
                Debug.Log("Bullet is on cooldown!");
            
            }
            
        }
    }
}
