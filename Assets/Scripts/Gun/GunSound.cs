using UnityEngine;

public class GunSound : MonoBehaviour
{
    private AudioSource AudioSource;
    private Transform   GunTransform;

    [field: SerializeField] public LayerMask Enemy_PhysicsCollider_Layer;
    [field: SerializeField] public AudioClip GunshotSound;

    [field: SerializeField] public float GunshotSoundRadius { get; private set; }


    void Awake()
    {
        AudioSource = GetComponent<AudioSource>();

        GunTransform = GetComponent<Transform>();
    }


    public void PlayGunshotSound()
    {
        AudioSource.PlayOneShot(GunshotSound);
    }
    public void TransmitSound()
    {
        Collider[] EnemyCollidersInGunshotRadius = Physics.OverlapSphere
                                                           (
                                                                GunTransform.position,
                                                                GunshotSoundRadius,
                                                                Enemy_PhysicsCollider_Layer
                                                           );

        if (EnemyCollidersInGunshotRadius.Length == 0) return;

        foreach (Collider EnemyCollider in EnemyCollidersInGunshotRadius)
        {
            EnemyState EnemyState = EnemyCollider.GetComponentInParent<EnemyState>();

            if (EnemyState) 
            { 
                EnemyState.RecieveSound(); 
            }
        }
    }
}
