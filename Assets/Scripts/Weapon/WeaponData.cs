using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(menuName = "Game/Weapon Data")]
public class WeaponData : ScriptableObject 
{
    //名称，射程，散步，射速，子弹类型，弹速，伤害
    public string weaponName;
    public float damage;
    public float fireRate;
    public float bulletSpeed;
    public float range;
    public int bulletType;
    public GameObject projectilePrefab;
}
