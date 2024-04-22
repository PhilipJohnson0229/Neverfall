using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerAimSwordState : PlayerState
{
    public PlayerAimSwordState(Player _player, PlayerStateMachine _stateMachine, string _animBoolName) : base(_player, _stateMachine, _animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();

        player.skill.sword.DotsActive(true);

        Debug.Log("Trying to aim sword");
    }

    public override void Exit()
    {
        base.Exit();

        player.StartCoroutine("BusyFor", .2f);

        Debug.Log("Throwing sword now!");
    }

    public override void Update()
    {
        base.Update();

        player.SetZeroVelocity();

        if (Input.GetMouseButtonUp(0))
        {
            stateMachine.ChangeState(player.idleState);
        }

        Vector3 screenPos = Input.mousePosition;
        screenPos.z = -Camera.main.transform.position.z;
        Vector3 mousePosition = Camera.main.ScreenToWorldPoint(screenPos);

        Debug.Log(mousePosition);
      
        if (player.transform.position.x > mousePosition.x && player.facingDir == 1)
            player.Flip();
        else if (player.transform.position.x < mousePosition.x && player.facingDir == -1)
            player.Flip();
    }
}
