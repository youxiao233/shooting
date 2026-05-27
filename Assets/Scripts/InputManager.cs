using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

[Serializable]
public enum InputActionId
{
    MoveLeft,
    MoveRight,
    AimUp,
    AimDown,
    Jump,
    Fire,
    Reload,
    Dash,
    Interact
}

[Serializable]
public struct KeyBinding
{
    public InputActionId action;
    public KeyCode key;
}

public class InputManager : MonoBehaviour
{
    [SerializeField]
    private KeyBinding[] defaultBindings =
    {
        new KeyBinding { action = InputActionId.MoveLeft, key = KeyCode.A },
        new KeyBinding { action = InputActionId.MoveRight, key = KeyCode.D },
        new KeyBinding { action = InputActionId.AimUp, key = KeyCode.W },
        new KeyBinding { action = InputActionId.AimDown, key = KeyCode.S },
        new KeyBinding { action = InputActionId.Jump, key = KeyCode.Space },
        new KeyBinding { action = InputActionId.Fire, key = KeyCode.Mouse0 },
        new KeyBinding { action = InputActionId.Reload, key = KeyCode.R },
        new KeyBinding { action = InputActionId.Dash, key = KeyCode.LeftShift },
        new KeyBinding { action = InputActionId.Interact, key = KeyCode.E },
    };

    private readonly Dictionary<InputActionId, KeyCode> bindings = new();

    public float MoveX { get; private set; }
    public Vector2 AimDirection { get; private set; }
    public bool JumpPressed { get; private set; }
    public bool FireHeld { get; private set; }
    public bool ReloadPressed { get; private set; }
    public bool DashPressed { get; private set; }
    public bool InteractPressed { get; private set; }

    private void Awake()
    {
        LoadBindings();
    }

    private void Update()
    {
        MoveX = 0f;
        Vector2 aimDirection = Vector2.zero;

        if (GetKey(InputActionId.MoveLeft))
        {
            MoveX -= 1f;
            aimDirection.x -= 1f;
        }

        if (GetKey(InputActionId.MoveRight))
        {
            MoveX += 1f;
            aimDirection.x += 1f;
        }

        if (GetKey(InputActionId.AimUp))
        {
            aimDirection.y += 1f;
        }

        if (GetKey(InputActionId.AimDown))
        {
            aimDirection.y -= 1f;
        }

        if (aimDirection.sqrMagnitude > 1f)
        {
            aimDirection = aimDirection.normalized;
        }

        AimDirection = aimDirection;

        JumpPressed = GetKeyDown(InputActionId.Jump);
       /* Debug.Log(JumpPressed);
        Debug.Log(GetBinding(InputActionId.Jump));
        Debug.Log(GetBinding(InputActionId.Fire));*/
        FireHeld = GetKey(InputActionId.Fire);
        ReloadPressed = GetKeyDown(InputActionId.Reload);
        DashPressed = GetKeyDown(InputActionId.Dash);
        InteractPressed = GetKeyDown(InputActionId.Interact);
    }

    public KeyCode GetBinding(InputActionId action)
    {
        return bindings.TryGetValue(action, out KeyCode key) ? key : KeyCode.None;
    }

    public bool GetKeyDown(InputActionId action)
    {
        return Input.GetKeyDown(GetBinding(action));
    }

    public bool GetKey(InputActionId action)
    {
        return Input.GetKey(GetBinding(action));
    }

    public void LoadBindings()
    {
        bindings.Clear();
        foreach (KeyBinding binding in defaultBindings)
        {
            Debug.Log(binding.action); Debug.Log(binding.key);
            bindings[binding.action] = binding.key;
            /*string saved = PlayerPrefs.GetString(GetPrefsKey(binding.action), binding.key.ToString());
            *//*PlayerPrefs.GetString(...) 是 Unity 提供的本地存储读取方法，用来从电脑本地保存的数据里读一个字符串。
                从 PlayerPrefs 里读取 "input_binding_Jump"。如果之前没有保存过这个值，就返回默认的 "Space"。*//*
            if (Enum.TryParse(saved , out KeyCode key)){
                bindings[binding.action] = key;
                *//*意思是：尝试把字符串 saved 转成 KeyCode 枚举值，如果成功，就把结果放进变量 key 里。*//*
            }
            else
            {
                bindings[binding.action] = binding.key;
            }*/
        }

        EnsureBinding(InputActionId.MoveLeft, KeyCode.A);
        EnsureBinding(InputActionId.MoveRight, KeyCode.D);
        EnsureBinding(InputActionId.AimUp, KeyCode.W);
        EnsureBinding(InputActionId.AimDown, KeyCode.S);
        EnsureBinding(InputActionId.Jump, KeyCode.Space);
        EnsureBinding(InputActionId.Fire, KeyCode.Mouse0);
        EnsureBinding(InputActionId.Reload, KeyCode.R);
        EnsureBinding(InputActionId.Dash, KeyCode.LeftShift);
        EnsureBinding(InputActionId.Interact, KeyCode.E);
    }

    public void ReBind(KeyCode key, InputActionId action)
    {
        bindings[action] = key;
        PlayerPrefs.SetString(GetPrefsKey(action), key.ToString());
        PlayerPrefs.Save();
    }

    private static string GetPrefsKey(InputActionId action)
    {
        return $"input_binding_{action}";
    }

    private void EnsureBinding(InputActionId action, KeyCode defaultKey)
    {
        if (bindings.ContainsKey(action))
        {
            return;
        }

        /*string saved = PlayerPrefs.GetString(GetPrefsKey(action), defaultKey.ToString());
        bindings[action] = Enum.TryParse(saved, out KeyCode key) ? key : defaultKey;*/
    }
}
