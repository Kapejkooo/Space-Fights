using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Mirror;
public class PlayerControler : NetworkBehaviour
{
    LineRenderer lr;
    private Vector3[] points = new Vector3[4];
    private Vector3 clickPosition;

    private float cameraMoveSpeed;

    [SerializeField] Camera mainCamera;

    [SerializeField] GameObject[] unitsList = new GameObject[100];

    [SerializeField] UnitControl[] markedUnits = new UnitControl[100];

    [SerializeField] Unit[] unitTyp;

    [SerializeField] GameObject unitPrefab;


    private void Awake()
    {
        lr = GetComponent<LineRenderer>();
        cameraMoveSpeed = 1;
    }

    // Update is called once per frame
    void Update()
    {
        if (!hasAuthority) { return; } // If Script doesn't belog to owner - don't allow any action

        if (Input.GetKeyDown(KeyCode.Q))
        {
            Debug.Log("Spawn");
            CmdSpawnUnit();
        }

        #region Camera movement
        if (Input.GetKey(KeyCode.UpArrow)) //Move camera up
        {
            mainCamera.transform.position += Vector3.up * cameraMoveSpeed * 0.1f;
        }
        if (Input.GetKey(KeyCode.DownArrow)) // Move camera down
        {
            mainCamera.transform.position += Vector3.down * cameraMoveSpeed * 0.1f;
        }
        #endregion

        #region Tag Field
        if (Input.GetMouseButtonDown(0)) //Take a start point for line renderer
        {
            ClearMarkedUnits();
            clickPosition = mainCamera.ScreenToWorldPoint(Input.mousePosition);
        }

        if (Input.GetMouseButton(0)) // Set a tag field
        {
            SetPoints();
            lr.SetPositions(points);
        }

        if (Input.GetMouseButtonUp(0)) 
        {
            MarkUnits(points[0], points[2]);
            ResetPositions(); // Reset a tag field
        }

        if (Input.GetMouseButtonDown(1)) //Send a marked target to marked units
        {
            Vector3 pos = mainCamera.ScreenToWorldPoint(Input.mousePosition);
            pos.z = 0;
            MoveMarkedUnits(pos);
        }
        #endregion
         
    }

    void SetPoints() // Set pionts table for line renderer
    {
        Vector3 currentMausePosition = mainCamera.ScreenToWorldPoint(Input.mousePosition);

        points[0] = new Vector3(clickPosition.x, clickPosition.y, 0);
        points[1] = new Vector3(clickPosition.x, currentMausePosition.y, 0);
        points[2] = new Vector3(currentMausePosition.x, currentMausePosition.y, 0);
        points[3] = new Vector3(currentMausePosition.x, clickPosition.y, 0);
    }

    void ResetPositions() // Reset points and line renderer positions
    {
        for(int i = 0; i < 4; i++)
        {
            lr.SetPosition(i, Vector3.zero);
            points[i] = Vector3.zero;
        }
    }

    void AddUnitToList(GameObject _unit) // Add units to the genral units list for a player;
    {
        for (int i = 0; i < unitsList.Length; i++) // Add unit to the first open slot
        {
            if(unitsList[i] == null)
            {
                unitsList[i] = _unit;
                return;
            }
        }
    }


    void MarkUnits(Vector3 startPoint, Vector3 finishPoint) // Add units from tag field to the marked lists
    {
        int j = 0;
        for (int i = 0; i < unitsList.Length; i++) // Add unit to the first open slot
        {
            if (unitsList[i] != null)
            {
                Vector3 pos = unitsList[i].transform.position;
                if (((pos.x > startPoint.x && pos.x < finishPoint.x) || (pos.x < startPoint.x && pos.x > finishPoint.x)) &&
                    ((pos.y > startPoint.y && pos.y < finishPoint.y) || (pos.y < startPoint.y && pos.y > finishPoint.y))) // Check if unit is in the tag field
                {
                    markedUnits[j] = unitsList[i].GetComponent<UnitControl>();
                    markedUnits[j].markedCircle.enabled = true;
                    j++;
                }
            }
        }
    }
    void ClearMarkedUnits() // Remove all elements from marked units
    {
        for (int i = 0; i < unitsList.Length; i++)
        {
            if (markedUnits[i] != null)
            {
                markedUnits[i].markedCircle.enabled = false;
                markedUnits[i] = null;
            }
        }
    }

    #region //Move units to target are
    void MoveMarkedUnits(Vector3 targetPosition)
    {
        List<Vector3> targetPositionList = GetPositionListAround(targetPosition, new float[] { 1, 2, 3, 4, 5, 6, 7}, new int[] { 5, 10, 20, 30, 40, 50, 60});
        int targetPositionListIndex = 0;

        for(int i = 0; i < markedUnits.Length; i++)
        {
            if (markedUnits[i] == null) { return; }

            markedUnits[i].CmdSetTargetPosition(targetPositionList[targetPositionListIndex]);
            targetPositionListIndex = (targetPositionListIndex + 1) % targetPositionList.Count;
        }
    }
    private List<Vector3> GetPositionListAround(Vector3 startPosition, float[] ringDistanceArray, int[] ringPositionCountArray) //Add circles in move area
    {
        List<Vector3> positionList = new List<Vector3>();
        positionList.Add(startPosition);
        for(int i = 0; i < ringDistanceArray.Length; i++)
        {
            positionList.AddRange(GetPositionListAround(startPosition, ringDistanceArray[i], ringPositionCountArray[i]));
        }
        return positionList;
    }

    private List<Vector3> GetPositionListAround(Vector3 startPosition, float distance, int positionCount) //Add targetpoints on circle
    {
        List<Vector3> positionList = new List<Vector3>();

        for (int i = 0; i < positionCount; i++)
        {
            float angle = i * (360f / positionCount);
            Vector3 dir = ApplyRotationToVector(new Vector3(1, 0), angle);
            Vector3 position = startPosition + dir * distance + new Vector3(Random.Range(-0.25f, 0.25f), Random.Range(-0.25f, 0.25f), 0);
            positionList.Add(position);
        }
        return positionList;
    }

    private Vector3 ApplyRotationToVector(Vector3 vec, float angle)
    {
        return Quaternion.Euler(0, 0, angle) * vec;
    }
    #endregion

    [Command]
    void CmdSpawnUnit() // Spawn units on the server
    {
        GameObject _unit = Instantiate(unitPrefab, transform.position, transform.rotation);
        NetworkServer.Spawn(_unit, connectionToClient);
        SingnUnit(connectionToClient.identity.gameObject.GetComponent<PlayerControler>(), _unit);
    }

    [ClientRpc]
    void SingnUnit(PlayerControler pc, GameObject _unit) // Sign units to the player on all clinets
    {
        pc.AddUnitToList(_unit);
        _unit.GetComponent<UnitControl>().SetUp(unitTyp[0]);
    }
}
