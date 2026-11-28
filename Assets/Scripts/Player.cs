using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Mirror;

public class Player : NetworkBehaviour
{
    public static Player localPlayer;
    [SyncVar] public string matchID;

    NetworkMatch networkMatch;

    // Start is called before the first frame update
    void Start()
    {
        if(isLocalPlayer)
        {
            localPlayer = this;
        }
        networkMatch = GetComponent<NetworkMatch>();
    }

    public void HostGame()
    {
        string matchID = MatchMaker.GetRandomMatchID();
        CmdHostGame(matchID);
    }

    [Command]
    void CmdHostGame(string _matchID)
    {
        matchID = _matchID;
        if(MatchMaker.instance.HostGame(_matchID, gameObject))
        {
            Debug.Log("<color=green>Game hosted successed</color>");
            networkMatch.matchId = _matchID.ToGuid();
            TargetHostGame(true, _matchID);
        }
        else
        {
            Debug.Log("<color=red>Game hosted failed</color>");
            TargetHostGame(false, _matchID);
        }
    }

    [TargetRpc]
    void TargetHostGame(bool success, string _matchID)
    {
        Debug.Log($"MatchID: {matchID} == {_matchID}");
        LobbyUI.instance.HostSuccess(success);
    }
    
    public void JoinGame(string _inputMatchID)
    {
        CmdJoinGame(_inputMatchID);
    }

    [Command]
    void CmdJoinGame(string _matchID)
    {
        matchID = _matchID;
        if(MatchMaker.instance.JoinGame(_matchID, gameObject))
        {
            Debug.Log("<color=green>Game joined successed</color>");
            networkMatch.matchId = _matchID.ToGuid();
            TargetJoinGame(true, _matchID);
        }
        else
        {
            Debug.Log("<color=red>Game joined failed</color>");
            TargetJoinGame(false, _matchID);
        }
    }

    [TargetRpc]
    void TargetJoinGame(bool success, string _matchID)
    {
        Debug.Log($"MatchID: {matchID} == {_matchID}");
        LobbyUI.instance.JoinSuccess(success);
    }
}
