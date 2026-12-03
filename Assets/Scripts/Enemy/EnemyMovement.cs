using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.AI;
using static UnityEngine.GraphicsBuffer;



public class EnemyMovement : MonoBehaviour
{
    [Header("Player Components")]
    [SerializeField] LayerMask PlayerLayer;
    Transform PlayerTransform;

    [Header("Enemy")]
    [SerializeField] float EnemyMovementSpeed;

    [SerializeField] float EnemyTurnSpeedWhenChill;
    [SerializeField] float EnemyTurnSpeedWhenNotChill;

    float EnemyTurnSpeed;

    Vector3 DirectionToFacePlayer;

    [Header("Enemy Components")]
    Transform       EnemyTransform;
    NavMeshAgent    EnemyNavMeshAgent;

    [Header("Enemy Scripts")]
    EnemyState          EnemyState;
    EnemyMeleeAttack    EnemyMeleeAttack;



    bool ReachedLastLocationOfPlayer;

    void Awake()
    {
        EnemyTransform = GetComponent<Transform>();
        EnemyNavMeshAgent = GetComponent<NavMeshAgent>();

        EnemyState = GetComponent<EnemyState>();
        EnemyMeleeAttack = GetComponent<EnemyMeleeAttack>();

        EnemyNavMeshAgent.speed = EnemyMovementSpeed;

        if (NavMesh.SamplePosition(transform.position, out NavMeshHit hit, 2f, NavMesh.AllAreas)) //It searches for the nearest point on a NavMesh within 2 units of transform.position.
        {
            EnemyNavMeshAgent.Warp(hit.position);
            print("Enemy on NavMesh.");
        }
        else
        {
            print("Enemy not on NavMesh.");
        }

        /*
        SamplePosition() returns a bool indicating whether a nearby NavMesh point was found.
        The out NavMeshHit hit contains information about that point.
        hit.position is then used with Warp() to place the agent on the NavMesh.
        */
    }
    void Update()
    {
        UpdateRotationSpeed();
        ChooseEnemyBehaviour();
    }


    void UpdateRotationSpeed()
    {
        switch (EnemyState.EnemyCurrentState)
        {
            case EnemyState.EnemyStateType.Idle:
                EnemyTurnSpeed = EnemyTurnSpeedWhenChill;
                break;

            default:
                EnemyTurnSpeed = EnemyTurnSpeedWhenNotChill;
                break;
        }

        EnemyNavMeshAgent.angularSpeed = EnemyTurnSpeed;
    }
    void ChooseEnemyBehaviour()
    {
        switch (EnemyState.EnemyCurrentState)
        {
            case EnemyState.EnemyStateType.Idle:
                IdleBehaviour();
                break;

            case EnemyState.EnemyStateType.Alert:
                AlertBehaviour();
                break;

            case EnemyState.EnemyStateType.LostSight:
                LostSightBehaviour();
                break;

            case EnemyState.EnemyStateType.Sus:
                SusBehaviour();
                break;

            case EnemyState.EnemyStateType.OnHit:
                OnHitBehvaiour();
                break;
        }
    }


    void IdleBehaviour() 
    {
        print("Inside IdleBehaviour.");

        print("EnemyNavMeshAgent.isStopped = " + EnemyNavMeshAgent.isStopped);

        //for now, nothing.
    }
    void AlertBehaviour() 
    {
        print("Inside AlertBehaviour.");
        MoveTowards(EnemyState.LastSeenLocationOfPlayer);
    }
    void LostSightBehaviour()
    {
        if (!ReachedLastLocationOfPlayer)
        {
            MoveTowards(EnemyState.LastSeenLocationOfPlayer);

            if (!EnemyNavMeshAgent.pathPending && EnemyNavMeshAgent.remainingDistance <= EnemyMeleeAttack.MeleeRadius)
            {
                ReachedLastLocationOfPlayer = true;
            }

            return;
        }

        MoveForward();
    }
    void SusBehaviour()
    {
        print("Inside SusBehaviour.");
        EnemyNavMeshAgent.isStopped = true;

        Search();
    }
    void OnHitBehvaiour()  
    {
        print("Inside OnHitBehaviour.");

        Search();
    }


    void MoveTowards(Vector3 Target)
    {
        print("Inside MoveTowards2.");
        //EnemyNavMeshAgent.isStopped = false;

        //new
        ResetEnemyNavMeshAgentToStart();

        EnemyNavMeshAgent.SetDestination(Target);

        if (!EnemyNavMeshAgent.pathPending && EnemyNavMeshAgent.remainingDistance <= EnemyMeleeAttack.MeleeRadius)
        {
            //EnemyNavMeshAgent.isStopped = true;

            ResetEnemyNavMeshAgentToStop();
        }
    }
    void MoveForward()
    {
        print("Inside MoveForward");

        if (EnemyState.LastSeenPlayerMovementDirection.sqrMagnitude < 0.001f)
        {
            //EnemyNavMeshAgent.isStopped = true;

            ResetEnemyNavMeshAgentToStop();
            return;
        }

        float lookAhead = 5f;

        Vector3 desired = EnemyTransform.position + EnemyState.LastSeenPlayerMovementDirection * lookAhead;

        desired.y = EnemyTransform.position.y;

        if (NavMesh.SamplePosition(desired, out NavMeshHit hit, 5f, NavMesh.AllAreas))
        {
            //EnemyNavMeshAgent.isStopped = false;

            ResetEnemyNavMeshAgentToStart();
            EnemyNavMeshAgent.SetDestination(hit.position);
        }
    }
    void Search()
    {
        EnemyTransform.Rotate(Vector2.up * EnemyTurnSpeed * Time.deltaTime);
    }


    public void ResetLostSightState()
    {
        ReachedLastLocationOfPlayer = false;
    }


    public void ResetEnemyNavMeshAgentToStop()
    {
        EnemyNavMeshAgent.isStopped         = true;
        EnemyNavMeshAgent.updatePosition    = false;
        EnemyNavMeshAgent.updateRotation    = false;
    }
    public void ResetEnemyNavMeshAgentToStart()
    {
        EnemyNavMeshAgent.isStopped         = false;
        EnemyNavMeshAgent.updatePosition    = true;
        EnemyNavMeshAgent.updateRotation    = true;
    }


    /*
     enum RotationDirection { Clockwise = 1, AntiClockwise = -1 }

     RotationDirection EnemyRotationDirection = RotationDirection.Clockwise; 

    //Rotate the enemy alog a certain arc.
    void RotateEnemyToSearchVisionArc()
    {
        int RotationSign = (int)EnemyRotationDirection;                         //Converting EnemyRotationDirection enum into +1 / -1. 
        EnemyCurrentAngle += RotationSign * RotationSpeed * Time.deltaTime;     //Adding 'RotationSign * RotationSpeed * Time.deltaTime' to EnemyCurrentAngle every frame of the game.

        if (EnemyCurrentAngle >= MaxAngleEnemyCanRotate)                        //If enemy exceeds MaxAngleEnemyCanRotate, it's EnemyRotationDirection is changed to Anti - Clockwise.
        {
            EnemyCurrentAngle = MaxAngleEnemyCanRotate;
            EnemyRotationDirection = RotationDirection.AntiClockwise;
        }

        else if (EnemyCurrentAngle <= -MaxAngleEnemyCanRotate)                  //If enemy exceeds -MaxAngleEnemyCanRotate, it's EnemyRotationDirection is changed to Clockwise.
        {
            EnemyCurrentAngle = -MaxAngleEnemyCanRotate;
            EnemyRotationDirection = RotationDirection.Clockwise;
        }

        EnemyTransform.rotation = EnemyBaseRotation * Quaternion.Euler(0f, EnemyCurrentAngle, 0f);          //EnemyCurrentAngle is applied to EnemyTransform.rotation.
    }

    */

    /*
        void MoveForward()
        {
            EnemyTransform.position += EnemyTransform.forward * EnemyMovementSpeed * Time.deltaTime;
        }

        void MoveTowards(Vector3 Target)
        {
            Vector3 DirectionTowardsTarget = Target - EnemyTransform.position;
            DirectionTowardsTarget.y = 0f;

            if (DirectionTowardsTarget.sqrMagnitude < 0.1f) return;

            Quaternion TargetRotation = Quaternion.LookRotation(DirectionTowardsTarget);

            EnemyTransform.rotation = Quaternion.Slerp
                                                 (
                                                    EnemyTransform.rotation,
                                                    TargetRotation,
                                                    EnemyTurnSpeed * Time.deltaTime
                                                 );

            if (Vector3.Distance(EnemyTransform.position, Target) < 2f)
            {
                return;
            }

            EnemyTransform.position += EnemyTransform.forward * EnemyMovementSpeed * Time.deltaTime;
        }

        bool TurnEnemyTowardsLastKnownPlayerMovementDirection()
        {
            Vector3 Direction = EnemyState.LastSeenPlayerMovementDirection;

            if (Direction.sqrMagnitude < 0.0001f)
                return true;

            Quaternion targetRotation = Quaternion.LookRotation(Direction);

            EnemyTransform.rotation = Quaternion.Slerp(
                                                        EnemyTransform.rotation,
                                                        targetRotation,
                                                        EnemyTurnSpeed * Time.deltaTime
                                                      );

            return Quaternion.Angle(EnemyTransform.rotation, targetRotation) < 0.5f;
        }
        */

    }