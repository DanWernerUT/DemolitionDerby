using FishNet.Object;
using UnityEngine;

public class PlayerController : NetworkBehaviour
{
    private float speed = 20.0f;
    private float turnSpeed = 45.0f;
    private float horizontalInput;
    private float forwardInput;

    public override void OnStartClient() {
        if (!base.IsOwner) return;
        GameObject mainCam = GameObject.FindWithTag("MainCamera");
        FollowPlayer followScript = mainCam.GetComponent<FollowPlayer>();
        followScript.player = this.gameObject;
    }
    void Update() {
        if (!base.IsOwner) return;
        horizontalInput = Input.GetAxis("Horizontal");
        forwardInput = Input.GetAxis("Vertical");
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