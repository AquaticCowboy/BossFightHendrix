using UnityEngine;
using System.Collections;
using UnityEngine.AI;


[System.Serializable]
public struct BossAnimation
{
    public string name;
    public int hash;
    public AnimationClip clip;
    public float animationSpeed;

}
public enum BossState
{
    Chase, Charge, Melee, Jump, Barrage, Recover
}

public class BossControlScript : MonoBehaviour
{
    [Header("References")]
    [SerializeField] NavMeshAgent _agent;
    int chaseHash = Animator.StringToHash("Chasing");
    [SerializeField] BossState currentState;
    [SerializeField] float barrageTime = 0;
    [SerializeField] float chargeTime = 0;
    [SerializeField] Transform _player;
    [SerializeField] Transform arenaCenter;
    [SerializeField] Animator _anim;
    [SerializeField] CharacterController cc;


    [Header("Movement")]
    [SerializeField] float moveSpeed = 4;
    [SerializeField] float turnSpeed = 0.1f;
    float moveTargetInterval = 0.1f;
    float moveTargetTime;
    [SerializeField] BossAnimation moveAnimation;

    [Header("Melee")]
    [SerializeField] float meleeRange = 5;
    [SerializeField] float meleeAngle = .45f;
    [SerializeField] int meleeDamage = 10;
    [SerializeField] float meleeRecover = 0.3f;
    [SerializeField] BossAnimation meleeAnimation;

    [Header("Charge")]
    [SerializeField] int maxChargeRange = 5;
    [SerializeField] int minChargeRange = 3;
    [SerializeField] float chargeSpeed = 4f;
    [SerializeField] float chargeAngle = 0f;
    [SerializeField] float windUpTime = 1f;
    [SerializeField] float chargeDurationTime = 1f;
    [SerializeField] float chargeRecoveryTime = 1f;
    [SerializeField] BossAnimation windUpAnimation;
    [SerializeField] BossAnimation chargeAnimation;

    [Header("Jump and Fireball Barrage")]
    float jumpTime;
    [SerializeField] float jumpInterval = 69f;
    [SerializeField] float jumpHieght = 5f;
    [SerializeField] int barrageNumber = 1;
    [SerializeField] float barrageDelay = 3f;
    [SerializeField] int fireballAmount = 5;
    [SerializeField] float spreadAngle = 180f;
    [SerializeField] float barrageRecoveryTime = 1f;
    [SerializeField] BossAnimation summonAnimation;

    [Header("Booleans")]
    public bool inAction = false;

    private void Awake()
    {
        //Get Outside Refernces
        {
            _player = GameObject.FindGameObjectWithTag("Player").transform;
            _anim = GetComponentInChildren<Animator>();
            _agent = GetComponent<NavMeshAgent>();
            cc = GetComponent<CharacterController>();
        }

        //Set Agent Properties
        _agent.speed = moveSpeed;
        _agent.updateRotation = false;

        //set animation hashs
        {
            moveAnimation.hash = Animator.StringToHash(moveAnimation.name);
            meleeAnimation.hash = Animator.StringToHash(meleeAnimation.name);
            windUpAnimation.hash = Animator.StringToHash(windUpAnimation.name);
            chargeAnimation.hash = Animator.StringToHash(chargeAnimation.name);
            summonAnimation.hash = Animator.StringToHash(summonAnimation.name);
        }

        //Set Script Defaults
        jumpTime = jumpInterval;
        moveTargetTime = 0;
        EnableChase();
    }

    private void Update()
    {
        if (currentState == BossState.Chase)
        {
            _anim.SetFloat(moveAnimation.hash, 1f);
            FacePlayer();
            Move();

        }
        else if (!inAction){ _anim.SetFloat(moveAnimation.hash, 0f); _agent.ResetPath(); }
        
        float distanceToPlayer = Vector3.Distance(transform.position, _player.position);
        float dot = Vector3.Dot(transform.forward, (_player.position - transform.position).normalized);

        if (distanceToPlayer <= meleeRange && !inAction && dot >= meleeAngle)
        { 
                StartCoroutine(CloseMelee());
        }
        else if (distanceToPlayer >= minChargeRange && distanceToPlayer <= maxChargeRange && !inAction && dot >= chargeAngle)
        {
                StartCoroutine(ChargeAttack());
        }
    }

    private void Move()
    {
        moveTargetTime += Time.deltaTime;
        if (moveTargetTime >= moveTargetInterval) _agent.SetDestination(_player.transform.position);
    }

    IEnumerator CloseMelee()
    {
        //Set States
        ToggleInAction();
        currentState = BossState.Melee;
        _anim.SetBool(chaseHash, false);
        
        //Start Attack
        _anim.SetTrigger(meleeAnimation.hash);
        //Wait For Attack To End
        yield return new WaitForSeconds(meleeAnimation.clip.length + meleeRecover);


        //Reset States
        EnableChase();
        ToggleInAction();
    }

    IEnumerator ChargeAttack()
    {
        //Set States
        ToggleInAction();
        currentState = BossState.Charge;
        _agent.enabled = false;
        _anim.SetBool(chaseHash, false);

        //Set Charge Detination and Face Destination
        Vector3 chargeDestination = _player.position;
        transform.LookAt(chargeDestination);

        _anim.SetTrigger(windUpAnimation.hash);
        yield return new WaitForSeconds(windUpTime);

        float chargeRunTime = 0;
        while (chargeRunTime < chargeDurationTime)
        {
            chargeRunTime += Time.deltaTime;
            Vector3 moveDistance = transform.forward * chargeSpeed;
            moveDistance.y = transform.position.y;
            cc.Move(moveDistance * Time.deltaTime);
            yield return null;
        }

        _anim.SetTrigger(chargeAnimation.hash);
        yield return new WaitForSeconds(chargeAnimation.clip.length + chargeRecoveryTime);

        //Reset States
        _agent.enabled = true;
        EnableChase();
        ToggleInAction();
    }

    

    IEnumerator JumpAndFire()
    {
        yield return null;
    }

    void SpawnFireball()
    {

    }

    void FacePlayer()
    {
        Vector3 direction = _player.position - transform.position;
        Quaternion targetAngle = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, targetAngle, turnSpeed * Time.deltaTime);
    }

    public void ToggleInAction()
    {
        inAction = !inAction;
    }

    public void EnableChase()
    {
        currentState = BossState.Chase;
        _anim.SetBool(chaseHash, true);
    }
}
