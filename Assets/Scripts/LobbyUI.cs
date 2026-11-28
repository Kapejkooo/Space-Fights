using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Mirror;

public class LobbyUI : MonoBehaviour
{

    public static LobbyUI instance;

    [SerializeField] InputField joinMatchInupt;
    [SerializeField] GameObject buttons;
    [SerializeField] Canvas lobbyCanvas;

    private void Awake()
    {
        instance = this;
    }

    public void HostGame()
    {
        buttons.SetActive(false);

        Player.localPlayer.HostGame();
    }

    public void HostSuccess(bool success)
    {
        if(success)
        {
            lobbyCanvas.enabled = true;
        }
        else
        {
            buttons.SetActive(true);
        }
    }

    public void JoinGame()
    {
        buttons.SetActive(false);
        Player.localPlayer.JoinGame(joinMatchInupt.text);
    }

    public void JoinSuccess(bool success)
    {
        if (success)
        {
            lobbyCanvas.enabled = true;
        }
        else
        {
            buttons.SetActive(true);
        }
    }
}
