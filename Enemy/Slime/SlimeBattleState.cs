using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SlimeBattleState : EnemyState
{
    private Enemy_Slime enemy;
    private Transform player;
    private int moveDir;

    public SlimeBattleState(EnemyStateMachine stateMachine, Enemy enemyBase, string animBoolName, Enemy_Slime _enemy) : base(stateMachine, enemyBase, animBoolName)
    {
        this.enemy = _enemy;
    }

    public override void Enter()
    {
        base.Enter();

        player = PlayerManager.instance.player.transform;

        if (player.GetComponent<PlayerStats>().isDead)
            stateMachine.ChangeState(enemy.moveState);


    }

    public override void Update()
    {
        base.Update();

        if (enemy.IsPlayerDetected())
        {
            Debug.Log("ready to hurt the player");
            stateTimer = enemy.battleTime;

            if ((enemy.transform.position.x - player.position.x) < enemy.attackDistance)
            {
                Debug.Log("ready to hurt the player for real");
                if (CanAttack())
                {
                    stateMachine.ChangeState(enemy.attackState);
                }

            }
        }
        else
        {
            if ((stateTimer < 0 || Vector3.Distance(player.transform.position, enemy.transform.position) > 7)/* && !enemy.IsPlayerDetected()*/)
            {
                stateMachine.ChangeState(enemy.idleState);
                //enemy.SetVelocity(enemy.moveSpeed * moveDir, rb.velocity.y);
                Debug.Log("done trying to hurt the player");
            }

        }

        if (player.position.x > enemy.transform.position.x)
        {
            moveDir = 1;
        }
        else if (player.position.x < enemy.transform.position.x)
        {
            moveDir = -1;
        }
    }

    public override void Exit()
    {
        base.Exit();
    }

    private bool CanAttack()
    {
        if (Time.time >= enemy.lastTimeAttacked + enemy.attackCooldown)
        {
            enemy.attackCooldown = Random.Range(enemy.minAttackCooldown, enemy.maxAttackCooldown);
            enemy.lastTimeAttacked = Time.time;
            return true;
        }

        return false;
    }
}
