using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header("地图布局")]
    public MapLayoutSO mapLayout;

    public void UpdateMapLayoutData(object value)
    {
        var roommVector = (Vector2Int)value;
        var currentRoom = mapLayout.mapRoomDataList.Find(room => room.column == roommVector.x && room.line == roommVector.y);

        currentRoom.roomState = RoomState.Visited;

        // 更新相邻房间状态
        var sameColumnRooms = mapLayout.mapRoomDataList.FindAll(room => room.column == roommVector.x);
        foreach (var room in sameColumnRooms)
        {
            if(room.line != roommVector.y)
            {
                room.roomState = RoomState.Locked;
            }
        }
        foreach(var link in currentRoom.linkTo)
        {
            var linkedRoom = mapLayout.mapRoomDataList.Find(room => room.column == link.x && room.line == link.y);
            linkedRoom.roomState = RoomState.Attainable;
        }

    }
}
