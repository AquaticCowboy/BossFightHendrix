using UnityEngine;
using System.Collections;
using UnityEngine.AI;

public enum BossState
{
    Chase, Charge, Melee, Jump, Barrage, Recover
}

public class BossControlScript : MonoBehaviour
{
    [Header("References")]
    [SerializeField] NavMeshAgent _agent;
    [SerializeField] BossState currentState = BossState.Chase;
    [SerializeField] float barrageTime = 0;
    [SerializeField] float chargeTime = 0;
    [SerializeField] GameObject _player;
    [SerializeField] Transform arenaCenter;
    [SerializeField] Animator _anim;
    

    [Header("Movement")]
    [SerializeField] float moveSpeed = 4;
    [SerializeField] float turnSpeed = 0.1f;
    float moveTargetInterval = 0.1f;
    float moveTargetTime;
    static readonly int speedHash = Animator.StringToHash("Speed");

    [Header("Melee")]
    [SerializeField] int attackRange = 5;
    [SerializeField] int meleeDamage = 10;
    [SerializeField] float meleeRecover = 0.3f;
    static readonly int meleeHash = Animator.StringToHash("Melee");

    [Header("Charge")]
    [SerializeField] int chargeRange = 5;
    [SerializeField] float windUpTime = 1f;
    [SerializeField] float chargeDurationTime = 1f;
    [SerializeField] float chargeRecoveryTime = 1f;
    static readonly int windUpHash = Animator.StringToHash("WindUp");
    static readonly int chargeHash = Animator.StringToHash("Charge");

    [Header("Jump and Fireball Barrage")]
    float jumpTime;
    [SerializeField] float jumpInterval = 69f;
    [SerializeField] float jumpHieght = 5f;
    [SerializeField] int barrageNumber = 1;
    [SerializeField] float barrageDelay = 3f;
    [SerializeField] int fireballAmount = 5;
    [SerializeField] float spreadAngle = 180f;
    [SerializeField] float barrageRecoveryTime = 1f;
    static readonly int summonHash = Animator.StringToHash("Summon");

    private void Awake()
    {
        _player = GameObject.FindGameObjectWithTag("Player");
        _anim = GetComponentInChildren<Animator>();
        _agent = GetComponent<NavMeshAgent>();

        _agent.speed = moveSpeed;
        _agent.updateRotation = false;

        jumpTime = jumpInterval;
        moveTargetTime = 0;
    }

    private void Update()
    {
        if (currentState == BossState.Chase)
        {
            _anim.SetFloat("Speed", 1f);
            FacePlayer();
            Move();
        }
        else _anim.SetFloat("Speed", 0f);
    }

    private void Move()
    {
        moveTargetTime += Time.deltaTime;
        if (moveTargetTime >= moveTargetInterval) _agent.SetDestination(_player.transform.position);
    }

    IEnumerator CloseMelee()
    {
        yield return null;
    }

    IEnumerator ChargeAttack()
    {
        yield return null;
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
        Vector3 direction = _player.transform.position - transform.position;
        Quaternion targetAngle = Quaternion.LookRotation(direction);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, targetAngle, turnSpeed * Time.deltaTime);
    }
}
