using UnityEditor.ShaderGraph.Internal;
using UnityEngine;
using UnityEngine.UIElements;

public class PlayerController : MonoBehaviour {
    private float speed = 20.0f;
    private float turnSpeed = 45.0f;
    private float horizontalInput;
    private float forwardInput;
    private Rigidbody rb;

    public string inputID;
    //float forwardInput = Input.GetAxis("Vertical" + inputID);
    //float desiredVelocity = maxVelocity * forwardInput 
    //rb.AddForce( transform.forward*desiredVelocity - rb.linearVelocity, ForceMode.VelocityChange 

    //float turnInput = Input.GetAxis("Horizontal" + inputID);
    //rb.AddTorque(transform.up * targetAngularVelocity, ForceMode.VelocityChange);
    //rb.angularDamping = 0.f;

    void Start()
    {

    }
    void Update() {
        horizontalInput = Input.GetAxis("Horizontal" + inputID);
        forwardInput = Input.GetAxis("Vertical" + inputID);
        transform.Translate(Vector3.forward * Time.deltaTime * speed * forwardInput);
        if (forwardInput > 0 && horizontalInput != 0) {
            transform.Rotate(Vector3.up, turnSpeed * horizontalInput * Time.deltaTime);
        }
        if (forwardInput < 0 && horizontalInput != 0) {
            transform.Rotate(Vector3.up, turnSpeed * -1 * horizontalInput * Time.deltaTime);
        }
        if (Input.GetKeyDown(KeyCode.R))
        {
            Vector3 pos = transform.position;
            pos.y = 0;
            transform.position = pos;
            Vector3 currentRot = transform.eulerAngles;
            transform.rotation = Quaternion.Euler(0, currentRot.y, 0);
        }

    }
}