using FishNet.Managing;
using UnityEngine;
public class ServerOrClient : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        NetworkManager _networkManager = FindObjectOfType<NetworkManager>();
        if (SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null)
        {
            Debug.Log("Trying to start Server");
            _networkManager.ServerManager.StartConnection();
            Debug.Log("Started Server");
        }
        else
        {
            Debug.Log("Trying to start Client");

            _networkManager.ClientManager.StartConnection();
            Debug.Log("Client Started");
        }
    }
}

