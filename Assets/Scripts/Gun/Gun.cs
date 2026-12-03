using UnityEngine;
using UnityEngine.Events;

public class Gun : MonoBehaviour
{
    public UnityEvent OnGunShoot;

    [field: SerializeField] public bool Automatic { get; private set; }
    [field: SerializeField] public float FireCoolDown { get; private set; }

    private float CurrentCooldown;


    void Start()
    {
        CurrentCooldown = FireCoolDown;
    }

    void Update()
    {
        if (Automatic)
        {
            if (Input.GetMouseButton(0))
            {
                if (CurrentCooldown <= 0f)
                {
                    OnGunShoot?.Invoke();
                    CurrentCooldown = FireCoolDown;
                }
            }
        }
        else
        {
            if (Input.GetMouseButtonDown(0))
            {
                if (CurrentCooldown <= 0f)
                {
                    OnGunShoot?.Invoke();
                    CurrentCooldown = FireCoolDown;
                }
            }
        }

        CurrentCooldown -= Time.deltaTime;

    }
}
