using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "MapLayoutSO", menuName = "Map/MapLayoutSO")]
public class MapLayoutSO : ScriptableObject
{
    public List<MapRoomData> mapRoomDataList = new();

    public List<LinePosition> linePositionList = new();
}

[System.Serializable]
public class MapRoomData
{
    public float posX, posY;

    public int column, line;

    public RoomDataSO roomData;

    public RoomState roomState;
}

[System.Serializable]
public class LinePosition
{
    public SerializeVector3 startPos, endPos;
}