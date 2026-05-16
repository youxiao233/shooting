using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeaponManager : MonoBehaviour
{
    public WeaponBase currentWeapon;

    public void Fire(Vector2 direction)
    {
        if (currentWeapon == null) return;

        currentWeapon.Fire(direction);
    }
}
