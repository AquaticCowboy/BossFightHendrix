using UnityEngine;
using System.Collections;
using UnityEngine.AI;

enum BossState
{
    Chase, Charge, Melee, Jump, Barrage, Recover
}

public class BossControlScript : MonoBehaviour
{
    [Header("References")]
    [SerializeField] NavMeshAgent _agent;
    [SerializeField] BossState currentState;
    [SerializeField] float barrageTime = 0;
    [SerializeField] float chargeTime = 0;
    [SerializeField] Transform _player;
    [SerializeField] Transform arenaCenter;
    [SerializeField] Animator _anim;

    [Header("Movement")]
    [SerializeField] float moveSpeed = 4;
    [SerializeField] float turnSpeed = 0.1f;

    [Header("Melee")]
    [SerializeField] int attackRange = 5;
}
