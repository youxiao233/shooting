using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public abstract class WeaponBase : MonoBehaviour
{
    public WeaponData data;

    public abstract void Fire(Vector2 direction);
}
