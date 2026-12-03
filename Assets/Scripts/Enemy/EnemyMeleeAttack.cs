using System.Collections.Generic;
using UnityEngine;
using static EnemyState;

public class EnemyMeleeAttack : MonoBehaviour
{
    [Header("Player")]
    [SerializeField] LayerMask PlayerHitboxLayer;


    [Header("Enemy")]
    [SerializeField] public float MeleeRadius;      //MeleeRadius is the Radius in which the Enemy can Attack the Player.
    [SerializeField] float MeleeDamage;             //MeleeDamage is the Damage which the Enemy does to the Player.
                                                
    float MeleeAttackTimer;                         //MeleeAttackTimer & MeleeAttackCooldown is useful in making sure the Melee Attack is done by an Enemy in regular intervals of time. 
    [SerializeField] float MeleeAttackCooldown;


    [Header("Enemy Scripts")]
    EnemyState EnemyState;


    [Header("Enemy Components")]
    Transform EnemyTransform;

    

    void Awake()
    {
        EnemyState      = GetComponent  <EnemyState>    ();
        EnemyTransform  = GetComponent  <Transform>     ();
    }
    void Update()
    {
        if (EnemyState.EnemyCurrentState == EnemyState.EnemyStateType.Alert)
        {
            InitiateMeleeAttackTimer();
        }
    }



    //MeleeAttackTime()  sets up a Timer to make Enemy attack a player in regular intervals.
    void InitiateMeleeAttackTimer()
    {
        if (MeleeAttackTimer > 0f)
        {
            MeleeAttackTimer -= Time.deltaTime;
            return;
        }

        MeleeAttack();
        MeleeAttackTimer = MeleeAttackCooldown;
    }


    //MeleeAttack() damages a Player in MeleeRadius every 'AttackCooldown' seconds.
    void MeleeAttack()
    {
        Collider[] PlayerColliderInMeleeRadius = Physics.OverlapSphere
                                                         (
                                                            EnemyTransform.position,
                                                            MeleeRadius,
                                                            PlayerHitboxLayer
                                                         );

        HashSet<PlayerHealth> PlayerDamagedThisSwing = new HashSet<PlayerHealth>();

        foreach(Collider PlayerCollider in PlayerColliderInMeleeRadius)
        {
            PlayerHealth PlayerHealth = PlayerCollider.GetComponentInParent<PlayerHealth>();

            if(PlayerHealth && PlayerDamagedThisSwing.Add(PlayerHealth))
            {
                PlayerHealth.TakeDamage(MeleeDamage);
            }
        }
    }
}
