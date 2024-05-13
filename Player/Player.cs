using System.Collections;
using System.Xml;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class Player : Entity
{
    #region States
    public PlayerStateMachine stateMachine { get; private set; }
    public PlayerIdleState idleState { get; private set; }
    public PlayerMoveState moveState { get; private set; }
    public PlayerJumpState jumpState { get; private set; }
    public PlayerAirState airState { get; private set; }
    public PlayerDashState dashState { get; private set; }
    public PlayerWallSlideState wallSlideState { get; private set; }
    public PlayerWallJumpState wallJumpState { get; private set; }
    public PlayerPrimaryAttackState primaryAttackState { get; private set; }
    public PlayerCounterAttackState counterAttack { get; private set; }
    public PlayerAimSwordState aimSword { get; private set; }
    public PlayerCatchSwordState catchSword { get; private set; }
    public PlayerDeadState deadState { get; private set; }
    public PlayerBlackholeState blackHole { get; private set; }
    #endregion

    [Header("Attack details")]
    public Vector3[] attackMovement;
    public float counterAttackDuration = .2f;

    [Header("Movement")]
    //[SerializeField] private float xInput;
    public float moveSpeed = 7;
    private float defaultMoveSpeed;
    
    [Header("Dash")]
    public float dashDuration;
    public float dashSpeed;
    private float defaultDashSpeed;
    public float dashCooldown;
    [SerializeField] private float dashUsageTimer;
    public float dashDir { get; private set; }

    [Header("Jumping")]
    public float jumpForce;
    private float defaultJumpForce;

    public SkillManager skill { get; private set; }
    public GameObject sword { get; private set; }

    public GameObject swordModel;

    public bool isBusy { get; private set; }
    public PlayerFX fx { get; private set; }

    public Afterimage_Controller aiController;

    protected override void Awake()
    {
        base.Awake();
        stateMachine = new PlayerStateMachine();
        idleState = new PlayerIdleState(this, stateMachine, "Idle");
        moveState = new PlayerMoveState(this, stateMachine, "Move");
        jumpState = new PlayerJumpState(this, stateMachine, "Jump");
        airState = new PlayerAirState(this, stateMachine, "Jump");
        dashState = new PlayerDashState(this, stateMachine, "Dash");
        wallSlideState = new PlayerWallSlideState(this, stateMachine, "WallSlide");
        wallJumpState = new PlayerWallJumpState(this, stateMachine, "WallJump");
        counterAttack = new PlayerCounterAttackState(this, stateMachine, "CounterAttack");
        primaryAttackState = new PlayerPrimaryAttackState(this, stateMachine, "Attack");
        aimSword = new PlayerAimSwordState(this, stateMachine, "AimSword");
        catchSword = new PlayerCatchSwordState(this, stateMachine, "CatchSword");
        blackHole = new PlayerBlackholeState(this, stateMachine, "Jump");
        deadState = new PlayerDeadState(this, stateMachine, "Death");
    }

    protected override void Start()
    {
        base.Start();
        fx = GetComponent<PlayerFX>();
        aiController = GetComponentInChildren<Afterimage_Controller>();
        skill = SkillManager.instance;
        stateMachine.Initialize(idleState);

        defaultMoveSpeed = moveSpeed;
        defaultJumpForce = jumpForce;
        defaultDashSpeed = dashSpeed;
    }

    protected override void Update()
    {
        if (GameManager.instance.IsPaused()) 
            return;


        base.Update();
        stateMachine.currentState.Update();

        CheckForDashInput();

        //Crystal skill called here so it be caled from any state
        //we will need to change this so we can create the gun
        if (Input.GetKeyDown(KeyCode.F) && skill.crystal.crystalUnlocked)
            skill.crystal.CanUseSkill();

        
        if (Input.GetKeyDown(KeyCode.Q))
        {
            Inventory.instance.UseFlask();
        }
            
    }

    public void AssignNewSword(GameObject _newSword)
    {
        sword = _newSword;
    }

    private void CheckForDashInput() 
    {
        if (IsWallDetected())
        {
            return;
        }

        if (Input.GetKeyUp(KeyCode.J) && SkillManager.instance.dash.CanUseSkill())
        {
            
            dashDir = Input.GetAxisRaw("Horizontal");

            if(skill.dash.dashUnlocked == false)
            {
                return;
            }

            if(dashDir == 0)
            {
                dashDir = facingDir;
            }

            stateMachine.ChangeState(dashState);
        }
    }

    public override void SlowEntityBy(float _slowPercentage, float _slowDuration)
    {
        moveSpeed = moveSpeed * (1 - _slowPercentage);
        jumpForce = jumpForce * (1 - _slowPercentage);
        dashSpeed = dashSpeed * (1 - _slowPercentage);
        anim.speed = anim.speed * (1 - _slowPercentage);

        Invoke("ReturnDefaultSpeed", _slowDuration);
    }

    protected override void ReturnDefaultSpeed()
    {
        base.ReturnDefaultSpeed();

        moveSpeed = defaultMoveSpeed;
        jumpForce = defaultJumpForce;
        dashSpeed = defaultDashSpeed;
    }

    public override void Die()
    {
        base.Die();

        stateMachine.ChangeState(deadState);
    }

    #region Animation
    public IEnumerator BusyFor(float seconds)
    {
        isBusy = true;
        yield return new WaitForSeconds(seconds);
        isBusy = false;
    }

    public void CatchTheSword()
    {
        stateMachine.ChangeState(catchSword);
        //swordModel.SetActive(true);
        Destroy(sword);
    }

    protected override void SetupZeroKnockbackPower()
    {
        knockbackPower = new Vector2(0, 0);
    }

    public void AnimationTrigger() => stateMachine.currentState.AnimationFinishTrigger();
    #endregion
}
