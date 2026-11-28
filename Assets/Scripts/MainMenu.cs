using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Mirror;

public class MainMenu : MonoBehaviour
{

    [SerializeField] NetworkManager networkManager;
    
    void Start()
    {
        if(!Application.isBatchMode)
        {
            Debug.Log($"--- Client Build --- ");
            networkManager.StartClient();
        }
        else
        {
            Debug.Log($"--- Server build --- ");
        }
    }
    
    public void JoinLocal()
    {
        networkManager.networkAddress = "localhost";
        networkManager.StartClient();
    }

}
