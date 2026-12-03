using UnityEngine;
using UnityEngine.AI;

public class RickshawController : MonoBehaviour
{
    [Header("Rickshaw Settings")]
    [SerializeField] float MoveSpeed;
    [SerializeField] float TurnSpeed;

    [Header("Rickshaw Components")]
    private NavMeshAgent NavMeshAgent;

    [Header("Other Components")]
    private Transform PlayerTransform;

    [Header("bools")]
    private bool IsBeingRidden      = false;
    private bool HasReachedPlayer   = false;


    void Awake() 
    {
        NavMeshAgent = GetComponent<NavMeshAgent>();

        if (NavMeshAgent == null)
        {
            print("Rickshaw NavMeshAgent is missing in Awake!");
            return;
        }
        print("NavMeshAgent found successfully in Awake!");
    }
    void Start()
    {
        NavMeshAgent = GetComponent<NavMeshAgent>();

        if (NavMeshAgent == null)
        {
            print("Rickshaw NavMeshAgent is missing in Start! This shouldn't happen.");
            return;
        }

        print("NavMeshAgent configured in Start!");

        NavMeshAgent.speed          = MoveSpeed;
        NavMeshAgent.angularSpeed   = TurnSpeed;
    }
    void Update()
    {
        if (IsBeingRidden)
        {
            HandleRickshawMovement();
        }

        else if (PlayerTransform != null && !HasReachedPlayer)
        {
            if (Vector3.Distance(transform.position, PlayerTransform.position) < 10f)
            {
                HasReachedPlayer        = true;
                NavMeshAgent.isStopped  = true;
            }
        }
    }


    public void MoveRickshawToPlayer (Transform Player_Transform)
    {
        if(NavMeshAgent == null)
        {
            print("Rickshaw NavMeshAgent is missing inside MoveRickshawToPlayer.");
            return;
        }

        PlayerTransform = Player_Transform;

        HasReachedPlayer        = false;
        NavMeshAgent.isStopped  = false;

        NavMeshAgent.SetDestination(PlayerTransform.position);
    }

    public void StartRiding (Transform Player_Transform)
    {
        IsBeingRidden = true;
        PlayerTransform = Player_Transform;

        NavMeshAgent.enabled = false;

        Player_Transform.SetParent(transform);
        Player_Transform.localPosition = new Vector3(0, 1, 1);
    }

    public void StopRiding()
    {
        IsBeingRidden = false;

        if (PlayerTransform != null)
        {
            PlayerTransform.SetParent(null);
        }

        PlayerTransform = null;

        Destroy(gameObject, 20f);
    }

    void HandleRickshawMovement()
    {
        float Horizontal    = Input.GetAxis("Horizontal");
        float Vertical      = Input.GetAxis("Vertical");

        transform.Translate (Vector3.forward    * Vertical      * MoveSpeed * Time.deltaTime);
        transform.Rotate    (Vector3.up         * Horizontal    * TurnSpeed * Time.deltaTime);
    }

    public bool CanBeEntered()
    {
        return HasReachedPlayer && !IsBeingRidden;
    }
}
