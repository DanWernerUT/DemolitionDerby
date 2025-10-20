using UnityEngine;

public class FollowPlayer : MonoBehaviour {
    public GameObject player;
    public Vector3 offset = new Vector3(0, 10, -20);

    void Start() {
        
    }

    // Update is called once per frame
    void LateUpdate() {
        if ((Input.GetKey(KeyCode.S)) || (Input.GetKey(KeyCode.DownArrow))) {
            transform.position = (player.transform.position + player.transform.rotation * new Vector3(0, 10, 20));
            transform.LookAt(player.transform.position + new Vector3(0, 1, 0) * 2f);
        } else {
            transform.position = player.transform.position + player.transform.rotation * offset;
            transform.LookAt(player.transform.position + new Vector3(0, 1, 0) * 2f);
        }
    }
}
