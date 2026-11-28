using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Mirror;
using System.Security.Cryptography;
using System.Text;

[System.Serializable]
public class Match
{
    public string matchID;
    public List<GameObject> players = new List<GameObject>();

    public Match(string matchID, GameObject player)
    {
        this.matchID = matchID;
        players.Add(player);
    }

    public Match() { }
}

public class MatchMaker : NetworkBehaviour
{
    public static MatchMaker instance;

    public readonly SyncList<Match> matches = new SyncList<Match>();
    public readonly SyncList<string> matchIDs = new SyncList<string>();

    private void Start()
    {
        instance = this;
    }

    public bool HostGame(string _matchID, GameObject _player)
    {
        if (!matchIDs.Contains(_matchID))
        {
            matchIDs.Add(_matchID);
            matches.Add(new Match(_matchID, _player));
            Debug.Log($"Match generated");
            return true;
        }
        else
        {
            Debug.Log($"This macth Id already exits");
            return false;
        }
    }
    
    public bool JoinGame(string _matchID, GameObject _player)
    {
        if (matchIDs.Contains(_matchID))
        {
            for(int i = 0; i < matches.Count; i++)
            {
                if(matches[i].matchID ==  _matchID)
                {
                    matches[i].players.Add(_player);
                    break;
                }
            }
            
            Debug.Log($"Match joined");
            return true;
        }
        else
        {
            Debug.Log($"This macth Id does not exits");
            return false;
        }
    }

    public static string GetRandomMatchID()
    {
        string id = string.Empty;
        for(int i = 0; i < 5; i++)
        {
            int random = UnityEngine.Random.Range(0, 36);
            if(random < 26)
            {
                id += (char)(random + 65);
            }
            else
            {
                id += (random - 26).ToString();
            }
        }
        Debug.Log($"Random Match Id: {id}");
        return id;
    }
}

public static class MatchExtansions
{
    public static Guid ToGuid(this string id)
    {
        MD5CryptoServiceProvider provider = new MD5CryptoServiceProvider();
        byte[] inputBytes = Encoding.Default.GetBytes(id);
        byte[] hashBytes = provider.ComputeHash(inputBytes);

        return new Guid(hashBytes);
    }
}