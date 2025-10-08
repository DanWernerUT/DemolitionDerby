using UnityEngine;

public class FollowPlayer : MonoBehaviour {
    public GameObject player;
    public Vector3 offset = new Vector3(0, 10, -20);
    private float forwardInput;
    public string inputID;

    void Start() {
        
    }

    // Update is called once per frame
    void LateUpdate() {
        forwardInput = Input.GetAxis("Vertical" + inputID);
        if ((Input.GetKey(KeyCode.S) && inputID == "1") || (Input.GetKey(KeyCode.DownArrow) && inputID == "2")) {
            transform.position = (player.transform.position + player.transform.rotation * new Vector3(0, 10, 20));
            transform.LookAt(player.transform.position + new Vector3(0, 1, 0) * 2f);
        } else {
            transform.position = player.transform.position + player.transform.rotation * offset;
            transform.LookAt(player.transform.position + new Vector3(0, 1, 0) * 2f);
        }
    }
}
