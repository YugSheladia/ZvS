using UnityEngine;
using UnityEngine.AI;

public class RickshawManager : MonoBehaviour
{
    [Header("Rickshaw Settings")]
    [SerializeField] float RickshawSpawnRadius;
    [SerializeField] float RickshawInteractionDistance;

    [SerializeField] GameObject RickshawPrefab;
    [SerializeField] LayerMask  RickshawPhysicsLayer;

    RickshawController currentRickshaw; 

    [Header("Player Components")]
    Transform           PlayerTransform;
    CharacterController PlayerCharacterController;

    [Header("bools")]
    bool IsRidingRickshaw = false;

    void Awake()
    {
        PlayerTransform             = transform;
        PlayerCharacterController   = GetComponent<CharacterController>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R) && !IsRidingRickshaw)
        {
            CallRickshaw();
        }

        if (Input.GetKeyDown(KeyCode.F))
        {
            print("F pressed.");

            if (!IsRidingRickshaw)
            {
                print("Called TryEnterRickshaw()");

                TryEnterRickshaw();
            }
            else
            {
                print("Called ExitRickshaw()");

                ExitRickshaw();
            }
        }
    }

    void CallRickshaw()
    {
        if (currentRickshaw != null)
        {
            print("Rickshaw already called!");
            return;
        }

        Vector2 RandomPointWithin_RickshawSpawnRadius = Random.insideUnitCircle * RickshawSpawnRadius;
        Vector3 SpawnPosition = PlayerTransform.position + new Vector3(RandomPointWithin_RickshawSpawnRadius.x, 0, RandomPointWithin_RickshawSpawnRadius.y);

        NavMeshHit hit;
        if (NavMesh.SamplePosition(SpawnPosition, out hit, RickshawSpawnRadius, NavMesh.AllAreas))
        {
            GameObject RickshawObj = Instantiate(RickshawPrefab, hit.position, Quaternion.identity);

            currentRickshaw = RickshawObj.GetComponent<RickshawController>();
            currentRickshaw.MoveRickshawToPlayer(PlayerTransform); 
            print("Rickshaw called.");
        }
        else
        {
            print("Could not find valid NavMesh position for rickshaw.");
        }
    }

    void TryEnterRickshaw()
    {
        Ray ray = Camera.main.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2, 0));
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, RickshawInteractionDistance, RickshawPhysicsLayer))
        {
            RickshawController rickshawToEnter = hit.collider.GetComponentInParent<RickshawController>();
            
            if (rickshawToEnter != null && rickshawToEnter.CanBeEntered())
            {
                print("Called EnterRickshaw()");

                EnterRickshaw(rickshawToEnter);
            }
        }

    }

    void EnterRickshaw(RickshawController rickshaw)
    {
        IsRidingRickshaw = true;
        currentRickshaw = rickshaw; 

        if (PlayerCharacterController != null)
        {
            print("PlayerController != NULL.");
            PlayerCharacterController.enabled = false;
        }
        else
        {
            print("PlayerController = NULL.");
        }

        rickshaw.StartRiding(PlayerTransform); // Use parameter instead of class field
        print("Entered Rickshaw");
    }

    void ExitRickshaw()
    {
        if (currentRickshaw != null) 
        {
            IsRidingRickshaw = false;

            if (PlayerCharacterController != null)
            {
                PlayerCharacterController.enabled = true;
            }

            currentRickshaw.StopRiding(); 
            currentRickshaw = null; 

            print("Exited Rickshaw");
        }
    }

    public bool IsRiding()
    {
        return IsRidingRickshaw;
    }
}