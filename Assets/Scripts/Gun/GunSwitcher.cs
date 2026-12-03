using UnityEngine;

public class GunSwitcher : MonoBehaviour
{
    public GameObject[] Guns;

    private int CurrentGunIndex = 0;


    void Start()
    {
        SwitchGun(0);
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
            SwitchGun(0);

        else if (Input.GetKeyDown(KeyCode.Alpha2))
            SwitchGun(1);

        else if (Input.GetKeyDown(KeyCode.Alpha3))
            SwitchGun(2);
    }

    void SwitchGun (int Index)
    {
        if (Index < 0 || Index >= Guns.Length)
        {
            return;
        }

        for (int c1 = 0; c1 < Guns.Length; c1++)
        {
            Guns[c1].SetActive(false);
        }

        Guns[Index].SetActive(true);
        CurrentGunIndex = Index;
    }
}
