using UnityEngine;

public class GunDamage : MonoBehaviour
{
    [field: SerializeField] public float Damage         { get; private set; }
    [field: SerializeField] public float BulletRange    { get; private set; }

    private Transform PlayerCamera;

    public LayerMask BulletHitMask;

    void Start()
    {
        PlayerCamera = Camera.main.transform;
    }

    public void Shoot()
    {
        print("Shoot");

        Ray GunRay = new Ray (PlayerCamera.position, PlayerCamera.forward);

        if (Physics.Raycast(GunRay, out RaycastHit HitInfo, BulletRange, BulletHitMask))
        {
            if (HitInfo.collider.CompareTag("Hitbox"))
            {
                EnemyHealth EnemyHealth = HitInfo.collider.GetComponentInParent<EnemyHealth>();

                if (EnemyHealth) { EnemyHealth.TakeDamage(Damage); }

            }
        }
    }
}
