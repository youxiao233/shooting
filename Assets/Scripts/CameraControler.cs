using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraManager : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0, 0, -1);
    // Start is called before the first frame update

    // Update is called once per frame
    void LateUpdate()
    {
        if (target == null) return;
        transform.position = target.position + offset;
    }
}
