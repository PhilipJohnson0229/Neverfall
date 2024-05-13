using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerGroundedState : PlayerState
{
    public PlayerGroundedState(Player _player, PlayerStateMachine _playerStateMachine, string _animBoolName) : base(_player, _playerStateMachine, _animBoolName)
    {
    }

    public override void Enter()
    {
        base.Enter();
    }

    public override void Exit()
    {
        base.Exit();
    }

    public override void Update()
    {
        base.Update();

        if (Input.GetKeyDown(KeyCode.R) && player.skill.blackhole.blackholeUnlocked)
        {
            if (player.skill.blackhole.cooldownTimer > 0)
            {
                player.fX.CreatePopUpText("Cooldown!");
                return;
            }


            stateMachine.ChangeState(player.blackHole);
        }

        if (!player.IsGroundDetected()) 
        {
            stateMachine.ChangeState(player.airState);
        }

        if (Input.GetMouseButtonDown(0) && HasNoSword() && player.skill.sword.swordUnlocked)
        {
            stateMachine.ChangeState(player.aimSword);
        }

        if (Input.GetKeyDown(KeyCode.I) /*&& player.skill.parry.parryUnlocked*/) 
        {
            stateMachine.ChangeState(player.counterAttack);
        }
            
        if (Input.GetKeyUp(KeyCode.Space) && player.IsGroundDetected())
        {
            stateMachine.ChangeState(player.jumpState);
        }

        if (Input.GetKeyUp(KeyCode.K))
        {
            stateMachine.ChangeState(player.primaryAttackState);
        }


    }

    private bool HasNoSword()
    {
       
        if (!player.sword)
        {
            return true;
        }

        player.sword.GetComponent<Sword_Skill_Controller>().ReturnSword();
      
        return false;
    }
}
