using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.VirtualTexturing;

public class FinishRoom : MonoBehaviour
{
    public ObjectEventSO loadMapEvent;
    private void OnMouseDown()
    {
        Debug.Log("点击了房间：返回地图");
        //返回地图
        loadMapEvent.RaiseEvent(null, this);

    }
}
