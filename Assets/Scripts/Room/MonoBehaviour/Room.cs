using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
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
    public List<Vector2Int> linkTo = new();

    [Header("广播")]
    public ObjectEventSO loadRoomEvent;

    private void Awake()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }

    private void OnMouseDown()
    {
        //Debug.Log("点击了房间：" + roomData.roomType);
        if (roomState == RoomState.Attainable)
        {
            loadRoomEvent.RaiseEvent(this, this);
        }
    }

    public void SetupRoom(int column, int line, RoomDataSO roomDada)
    {
        this.column = column;
        this.line = line;
        this.roomData = roomDada;

        spriteRenderer.sprite = roomDada.roomIcon;

        spriteRenderer.color = roomState switch
        {
            RoomState.Locked => Color.gray,
            RoomState.Attainable => Color.white,
            //浅绿色
            RoomState.Visited => Color.green.WithAlpha(0.5f),
            _ => Color.white,
        };
    }


}
