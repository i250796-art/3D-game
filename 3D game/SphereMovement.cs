using UnityEngine;

public class SphereMovement : MonoBehaviour
{

    Rigidbody rg;

    [SerializeField] float speed = 10f;
   [SerializeField] float jump = 5f;
    [SerializeField] Transform GroundCheck;
    [SerializeField] LayerMask groundLayer;
    [SerializeField] AudioSource jumpsound;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rg = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        float horizontalInput = Input.GetAxis("Horizontal");
        float verticalInput = Input.GetAxis("Vertical");

        rg.linearVelocity = new Vector3(horizontalInput * speed, rg.linearVelocity.y, verticalInput * speed);

        
        if (Input.GetButtonDown("Jump")&&TouchedGround())
        {
            Jump();
        }

        if (rg.linearVelocity.y < 0)
{
    rg.linearVelocity += Vector3.up * Physics.gravity.y * 2 * Time.deltaTime;
}
        }


    void Jump()
    {
        rg.linearVelocity = new Vector3(rg.linearVelocity.x, jump, rg.linearVelocity.z);
        jumpsound.Play();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Enemyhead"))
        {
            Destroy(collision.transform.parent.gameObject);
            Jump();
        }
    }

    bool TouchedGround()
    {
    return Physics.CheckSphere(GroundCheck.position, 0.1f,groundLayer); 

    }

    }
