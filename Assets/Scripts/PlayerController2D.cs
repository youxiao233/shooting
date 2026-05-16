using UnityEngine;
using static InputManager;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController2D : CharacterBase
{
    private InputManager input; 

    private void Awake()//实例化时自动调用
    {
        rb = GetComponent<Rigidbody2D>();//取RB组件的信息
        input = GetComponent<InputManager>();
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
    }


}
