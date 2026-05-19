using UnityEngine;
using UnityEngine.InputSystem;

public class wlak : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float moveSpeed = 5f;
    public float jumpforce = 6.5f;

    private Rigidbody rb;

    void Start()
    {

        rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
       if (Input.GetKey(KeyCode.W)) 
       { 
        rb.AddForce(Vector3.forward* moveSpeed);
        rb.linearVelocity = new Vector3(rb.linearVelocity.x, rb.linearVelocity.y, moveSpeed);
       }
       if (Input.GetKey(KeyCode.S)) 
       {
        rb.AddForce(Vector3.back * moveSpeed);
        rb.linearVelocity = new Vector3(rb.linearVelocity.x, rb.linearVelocity.y, moveSpeed* -0);
        }
    }
}
