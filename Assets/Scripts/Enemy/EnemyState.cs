using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;
using static UnityEditor.PlayerSettings;

public class EnemyState : MonoBehaviour
{
    public enum EnemyStateType { Idle, Alert, LostSight, Sus, OnHit }   

    public EnemyStateType EnemyCurrentState { get; private set; }

    public struct AlertSignal
    {
        public Vector3 Position;
        public float Confidence;
        public float TimeStamp;
    }


    [Header("Enemy")]
    [SerializeField] float EyeHeight;

    [SerializeField] float IdleEnemyVisionRange;
    [SerializeField] float AlertEnemyVisionRange;

    [SerializeField] float AlertRadius;

    [SerializeField] float IdleEnemyAngleOfVision;
    [SerializeField] float AlertEnemyAngleOfVision;

    float EnemyVisionRange;
    float EnemyAngleOfVision;


    [SerializeField] float LostSightToSusTime;
    [SerializeField] float SusToIdleTime;
    [SerializeField] float OnHitToSusTime;

    float TimeSinceLostSight = 0;


    public bool HasLOS { get; private set; }


    [Header("Enemy Components")]
    [SerializeField] LayerMask EnemyVisionBlockerMask;
    [SerializeField] LayerMask EnemyLayer;

    Transform EnemyTransform;
    Renderer EnemyRenderer;

    [Header("Enemy Scripts")]
    EnemyMovement EnemyMovement;


    [Header("Player")]
    public Vector3 LastSeenLocationOfPlayer { get; private set; }
    public bool HasTargetLocation => LastSeenLocationOfPlayer != Vector3.zero;


    private Vector3 PreviousLocationOfPlayer;
    public bool HasPreviousLocationOfPlayer;


    public Vector3 LastSeenPlayerMovementDirection { get; private set; }
    
    
    

    [Header("Player Components")]
    [SerializeField]
    LayerMask PlayerLayer;
    Transform PlayerTransform;



    void Awake()
    {
        EnemyTransform  = GetComponent              <Transform>     ();
        EnemyRenderer   = GetComponentInChildren    <Renderer>      ();

        EnemyMovement   = GetComponent              <EnemyMovement> ();
    }
    void Start()
    {
        SetIdle();
    }


    public void SetIdle()
    {
        print("State = Idle.");

        EnemyVisionRange                = IdleEnemyVisionRange;
        EnemyAngleOfVision              = IdleEnemyAngleOfVision;
        EnemyRenderer.material.color    = Color.green;

        TimeSinceLostSight = 0f;

        PlayerTransform                 = null;
        LastSeenLocationOfPlayer        = Vector3.zero;        
        LastSeenPlayerMovementDirection = Vector3.zero;
        PreviousLocationOfPlayer        = Vector3.zero;
        HasPreviousLocationOfPlayer     = false;

        //new
        EnemyMovement.ResetEnemyNavMeshAgentToStop();

        EnemyCurrentState = EnemyStateType.Idle;
    }
    public void SetAlert()
    {
        print("State = Alert.");

        EnemyVisionRange                = AlertEnemyVisionRange;
        EnemyAngleOfVision              = AlertEnemyAngleOfVision;
        EnemyRenderer.material.color    = Color.red;

        TimeSinceLostSight = 0f;

        EnemyCurrentState = EnemyStateType.Alert;
        AlertEnemiesInVicinity(LastSeenLocationOfPlayer);
    }
    public void SetLostSight()
    {
        print("State = LostSight.");
        EnemyRenderer.material.color = Color.orange;

        TimeSinceLostSight = 0f;

        //new
        EnemyMovement.ResetLostSightState(); 

        EnemyCurrentState = EnemyStateType.LostSight;
    }
    public void SetSus()
    {
        print("State = Sus.");
        EnemyRenderer.material.color = Color.yellow;

        TimeSinceLostSight = 0f;

        //new
        EnemyMovement.ResetEnemyNavMeshAgentToStop();

        EnemyCurrentState = EnemyStateType.Sus;
    }
    public void OnHit()
    {
        if (EnemyCurrentState == EnemyStateType.Alert) return;

        SetOnHit();
    }
    public void SetOnHit()
    {
        print("State = OnHit.");
        EnemyRenderer.material.color = Color.black;

        TimeSinceLostSight = 0f;

        //new
        EnemyMovement.ResetEnemyNavMeshAgentToStop();

        EnemyCurrentState = EnemyStateType.OnHit;
    }



    void Update()
    {
        DrawEnemyVisionRangeVector();

        UpdatePerception();
        UpdateStateMachine();
        UpdateMemory();
    }


    void DrawEnemyVisionRangeVector()
    {
        Vector3 frontVector;

        frontVector = EnemyTransform.forward * EnemyVisionRange;
        Debug.DrawRay(EnemyTransform.position + Vector3.up * 4.5f, frontVector, Color.red);

        /*
        if (EnemyCurrentState == EnemyStateType.Idle)
        {
            frontVector = EnemyTransform.forward * IdleEnemyVisionRange;
            Debug.DrawRay(EnemyTransform.position, frontVector, Color.green);
        }
        else
        {
            frontVector = EnemyTransform.forward * AlertEnemyVisionRange;
            Debug.DrawRay(EnemyTransform.position, frontVector, Color.red);
        }
        */
    }

    


    void UpdatePerception()
    {
        HasLOS = TryGetPlayerInLOS(out Transform player);

        if (!HasLOS) { return; }


        PlayerTransform = player;

        Vector3 CurrentPosition = player.position;

        if (!HasPreviousLocationOfPlayer)
        {
            PreviousLocationOfPlayer = CurrentPosition;
            LastSeenLocationOfPlayer = CurrentPosition;
            HasPreviousLocationOfPlayer = true;
            return;
        }

        Vector3 Delta = CurrentPosition - PreviousLocationOfPlayer;

        if (Delta.sqrMagnitude > 0.0001f)
        {
            LastSeenPlayerMovementDirection = new Vector3(Delta.x, 0, Delta.z).normalized;
        }

        LastSeenLocationOfPlayer = CurrentPosition;
        PreviousLocationOfPlayer = CurrentPosition;

    }
    bool TryGetPlayerInLOS(out Transform player)
    {
        player = null;

        Collider[] PlayerColliderInEnemyVisionRadius = Physics.OverlapSphere
                                                               (
                                                                    EnemyTransform.position + Vector3.up * 2.5f,
                                                                    EnemyVisionRange,
                                                                    PlayerLayer
                                                               );

        if (PlayerColliderInEnemyVisionRadius.Length == 0) return false;

        Vector3 EyePosition = EnemyTransform.position + Vector3.up * EyeHeight;

        foreach (Collider PlayerCollider in PlayerColliderInEnemyVisionRadius)
        {
            Transform Candidate = PlayerCollider.transform;

            Vector3 DirectionFromEnemyToPlayer = (Candidate.position - EnemyTransform.position).normalized;
            float Angle_EnemyForwardAndPlayer = Vector3.Angle(EnemyTransform.forward, DirectionFromEnemyToPlayer);

            if (Angle_EnemyForwardAndPlayer > EnemyAngleOfVision) continue;

            Vector3 DirectionFromEnemyEyeToPlayer = (Candidate.position - EyePosition).normalized;
            float DistanceFromEnemyEyeToPlayer = Vector3.Distance(EyePosition, Candidate.position);

            if (Physics.Raycast(EyePosition, DirectionFromEnemyEyeToPlayer, out RaycastHit RayHit, DistanceFromEnemyEyeToPlayer, EnemyVisionBlockerMask))
            {
                if (RayHit.collider.CompareTag("Player"))
                {
                    player = Candidate;
                    return true;
                }
            }
        }

        return false;
    }
    void UpdateStateMachine()
    {
        switch (EnemyCurrentState)
        {
            case EnemyStateType.Idle:
                if (HasLOS) SetAlert();

                break;


            case EnemyStateType.Alert:
                if (!HasLOS) SetLostSight();

                break;


            case EnemyStateType.LostSight:
                if (HasLOS) SetAlert();

                else if (TimeSinceLostSight > LostSightToSusTime) SetSus();

                break;


            case EnemyStateType.Sus:
                if (HasLOS) SetAlert();

                else if (TimeSinceLostSight > SusToIdleTime) SetIdle();

                break;


            case EnemyStateType.OnHit:
                if (HasLOS) SetAlert();

                else if (TimeSinceLostSight > OnHitToSusTime) SetSus();

                break;
        }
    }
    void UpdateMemory()
    {
        if (!HasLOS) TimeSinceLostSight += Time.deltaTime;
    }



    void AlertEnemiesInVicinity(Vector3 PlayerPosition)
    {
        Collider[] EnemyCollidersInAlertRadius = Physics.OverlapSphere
                                                         (
                                                            EnemyTransform.position + Vector3.up * EyeHeight,
                                                            AlertRadius,
                                                            EnemyLayer
                                                         );

        AlertSignal Signal = new AlertSignal
        {
            Position = PlayerPosition,
            Confidence = 1f,
            TimeStamp = Time.time                                                         //Time.time is a timer which starts at 0, & it starts when the scene plays. It's unit is seconds.
        };                                                                                  //TimeStamp is a variable to obtain the exact moment when something happened.

        foreach (Collider EnemyCollider in EnemyCollidersInAlertRadius)
        {
            if (EnemyCollider.gameObject == gameObject) continue;

            EnemyState EnemyState = EnemyCollider.GetComponent<EnemyState>();
            if (EnemyState == null) continue;

            EnemyState.ReceiveAlert(Signal);
        }
    }
    public void ReceiveAlert(AlertSignal Signal)
    {
        if (Time.time - Signal.TimeStamp > 2f) return;          //If CurrentTime - Time when Alert was sent is larger than 2 seconds, then the alert has been too old.

        LastSeenLocationOfPlayer = Signal.Position;

        switch (EnemyCurrentState)
        {
            case EnemyStateType.Idle:
                SetSus();
                break;

            case EnemyStateType.LostSight:
                SetAlert();
                break;

            case EnemyStateType.Sus:
                //Reinfore Suspicion.
                break;

        }
    }
    public void RecieveSound()
    {
        if (EnemyCurrentState == EnemyStateType.Alert) return;

        SetSus();

        print("SetSus called.");
    }


    /*
    void UpdatePerception()
    {
        HasLOS = TryGetPlayerInLOS(out Transform player);

        if (HasLOS)
        {
            PlayerTransform = player;
            LastSeenLocationOfPlayer = player.position;
        }
    }
    */
}
