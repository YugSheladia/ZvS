using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [Header("Enemy")]
    [field : SerializeField]    public  float   MaxHealth  { get; private set; } = 100f;
                                public  float   Health     { get; private set; }


    [Header("Enemy Scripts")]
    EnemyState EnemyState;


    void Awake()
    {   
        EnemyState = GetComponent<EnemyState>();

        Health = MaxHealth;
    }


    public void TakeDamage(float Damage)
    {
        Health -= Damage;
        print("Health = " + Health);

        if (Health > 0)
        {
            EnemyState?.OnHit();
        }
        else
        {
            Destroy(gameObject);
            print("Enemy Died.");
        }
    }
}
