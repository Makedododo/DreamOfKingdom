using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SerializeVector3 : MonoBehaviour
{
    public float x, y, z;
    public SerializeVector3(Vector3 vector3)
    {
        x = vector3.x;
        y = vector3.y;
        z = vector3.z;
    }
    public Vector3 ToVector3()
    {
        return new Vector3(x, y, z);
    }

    public Vector2Int Vector2Int()
    {
        return new Vector2Int((int)x, (int)y);
    }
}
