using UnityEngine;

public class PlayerHealth : MonoBehaviour
{
    [Header("Player")]
    [SerializeField] float MaxHealth = 100;
    float Health;


    [Header("Enemy Scripts")]
    EnemyState EnemyState;

    //Start
    void Start()
    {
        Health = MaxHealth;    
    }

    public void TakeDamage(float Damage)
    {
        Health -= Damage;
        print("Health = " + Health);

        if(Health <= 0)
        {
            Destroy(gameObject);
            print("Player died!");

            EnemyState.SetIdle();
        }
    }
}
