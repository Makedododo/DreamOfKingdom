using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

// A behaviour that is attached to a playable
public class Room: MonoBehaviour
{
    public int column;

    public int line;

    private SpriteRenderer spriteRenderer;

    public RoomDataSO roomData;

    public RoomState roomState;

    [Header("广播")]
    public ObjectEventSO loadRoomEvent;

    private void Awake()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }

    private void Start()
    {
        SetupRoom(0,0,roomData);

    }

    private void OnMouseDown()
    {
        Debug.Log("点击了房间：" + roomData.roomType);
        loadRoomEvent.RaiseEvent(roomData, this);
    }

    public void SetupRoom(int column, int line, RoomDataSO roomDada)
    {
        this.column = column;
        this.line = line;
        this.roomData = roomDada;

        spriteRenderer.sprite = roomDada.roomIcon;
    }


}
