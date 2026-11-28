using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Mirror;

public class UnitControl : NetworkBehaviour
{
    [SyncVar] Vector3 moveTarget;


    public Unit unit;
    [SerializeField] SpriteRenderer spriteObject;


    public SpriteRenderer markedCircle;

    void Start() //Activated at start when Player clicks something at PlayerControler.cs ;Sets moveTarget to current position of Unit (In case unit is spawned it will stay in the spawned position)
    {
        moveTarget = transform.position;
    }

    private void Update() //Update
    {
        if (!unit) { return; }
        if(!(Mathf.Abs(transform.position.x - moveTarget.x) < 0.01f && Mathf.Abs(transform.position.y - moveTarget.y) < 0.01f))
            GoToTarget();
    }

    public void SetUp(Unit _unit)
    {
        unit = _unit;
        spriteObject.sprite = unit.sprite;
    }

    void GoToTarget() //Unit move to moveTarget
    {
        transform.position += (moveTarget - transform.position).normalized * unit.moveSpeed * Time.deltaTime;
    }

    [Command]
    public void CmdSetTargetPosition(Vector3 _takePosition) //Server sets a value for a moveTarget
    {
        moveTarget = _takePosition;
    }

    private void OnTriggerStay2D(Collider2D _collisionUnit) //If Unit stays in other unit, find a free spot
    {
        if (hasAuthority)
        {
            Vector3 mt = new Vector3(moveTarget.x + Random.Range(-0.4f, 0.4f), moveTarget.y + Random.Range(-0.4f, 0.4f), 0);
            if (_collisionUnit.bounds.Contains(mt)) { return; }
            CmdSetTargetPosition(mt);
        }
    }
}
