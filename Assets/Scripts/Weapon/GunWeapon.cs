using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEngine;

public class GunWeapon : WeaponBase
{
    // Start is called before the first frame update
    private float nextFireTime;
    
    public Transform firePoint;
    
    public override void Fire(Vector2 direction)
    {
        if (Time.time < nextFireTime)
        {
            return;
        }
        nextFireTime = Time.time + data.fireRate;
        GameObject bullet = Instantiate(
            data.projectilePrefab,
            firePoint.position,
            Quaternion.identity
        );
        Projectile projectile = bullet.GetComponent<Projectile>();
        projectile.Init(direction, data.damage, data.bulletSpeed);
    }
}
