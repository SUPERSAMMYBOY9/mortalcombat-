using UnityEngine;
using UnityEngine.InputSystem;

public class beterwalk : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
   
    
        // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float moveSpeed = 5f;
    public float jumpforce = 6.5f;
    public float turnspeed = 1f;
    public float raylenght = 20f;
    private Rigidbody rb;

    void Start()
    {
     rb = GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (Input.GetKey(KeyCode.W))
        {
            transform.position += transform.forward * moveSpeed * Time.deltaTime;
        }
        if (Input.GetKey(KeyCode.S))
        {
            transform.position -= transform.forward * moveSpeed * Time.deltaTime;
        }
        if (Input.GetKey(KeyCode.D))
        {
            transform.Rotate(Vector3.up, turnspeed + Time.deltaTime);
        }
        if (Input.GetKey(KeyCode.A))
        {
            transform.Rotate(Vector3.up, -turnspeed + Time.deltaTime);
        }
        if (Input.GetKey(KeyCode.Mouse0)) 
        { 
            Debug.DrawRay(transform.position, transform.forward * raylenght);

        }

     

    }

}
