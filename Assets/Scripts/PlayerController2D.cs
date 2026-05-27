using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController2D : CharacterBase
{
    private InputManager input;
    private WeaponManager weaponManager;

    private new void Awake()//ʵ����ʱ�Զ�����
    {
        rb = GetComponent<Rigidbody2D>();//ȡRB�������Ϣ
        input = GetComponent<InputManager>();
        weaponManager = GetComponent<WeaponManager>();

        rb.freezeRotation = true;//������ת
        initialScale = transform.localScale;//��ʼ������
        facingRight = initialScale.x >= 0f;//���� 
    }

    private void Update()
    {
        horizontalInput = input.MoveX;

        if (input.JumpPressed)
        {
            jumpRequested = true;
            Debug.Log("jump");
        }
        if (input.FireHeld)
        {
            Debug.Log("fire");
            Vector2 direction = input.AimDirection;

            if (direction == Vector2.zero)
            {
                direction = facingRight ? Vector2.right : Vector2.left;
            }

            weaponManager.Fire(direction);
        }

    }
}
