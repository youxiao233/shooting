using UnityEngine;
using static InputManager;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController2D : CharacterBase
{
    private InputManager input;
    private WeaponManager weaponManager;

    private new void Awake()//实例化时自动调用
    {
        rb = GetComponent<Rigidbody2D>();//取RB组件的信息
        input = GetComponent<InputManager>();
        weaponManager = GetComponent<WeaponManager>();

        rb.freezeRotation = true;//锁定旋转
        initialScale = transform.localScale;//初始化缩放
        facingRight = initialScale.x >= 0f;//朝向 
    }

    private void Update()
    {
        horizontalInput = input.MoveX;

        if (input.JumpPressed)
        {
            jumpRequested = true;
        }
        if (input.FireHeld)
        {
            Vector2 direction = Camera.main.ScreenToWorldPoint(Input.mousePosition) - transform.position;
            weaponManager.Fire(direction);
        }
    }


}
