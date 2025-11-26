using System;
using System.Collections.Generic;
using UnityEngine;

public class MapGenerator : MonoBehaviour
{
    [Header("地图配置")]
    public MapConfigSO mapConfig;

    [Header("房间预制体")]
    public Room roomPrefab;

    [Header("地图布局")]
    public MapLayoutSO mapLayout;

    public LineRenderer linePrefab;

    private float screenHeight;

    private float screenWidth;

    private float columnWidth;

    private Vector3 generatePoint;

    public float border;

    private List<Room> rooms = new();

    private List<LineRenderer> lines = new();

    public List<RoomDataSO> roomDataList = new();

    private Dictionary<RoomType, RoomDataSO> roomDataDict = new();

    private void Awake()
    {
        screenHeight = Camera.main.orthographicSize * 2;
        screenWidth = screenHeight * Camera.main.aspect;

        columnWidth = screenWidth / mapConfig.roomBlueprints.Count;

        foreach(var roomData in roomDataList)
        {
            roomDataDict.Add(roomData.roomType, roomData);

        }
    }

    //private void Start()
    //{
    //    CreateMap();
    //}

    private void OnEnable()
    {
        if(mapLayout.mapRoomDataList.Count > 0)
        {
            LoadMap();
        }
        else
        {
            CreateMap();
        }
    }

    public void CreateMap()
    {
        //创建前一列的房间
        List<Room> previousColumnRooms = new();


        for (int column =0; column < mapConfig.roomBlueprints.Count; column++)
        {
            var blueprint = mapConfig.roomBlueprints[column];

            var amount = UnityEngine.Random.Range(blueprint.min,blueprint.max);

            var startHeight = screenHeight / 2 - screenHeight / (amount + 1);

            generatePoint = new Vector3(-screenWidth / 2 + border + columnWidth * column, startHeight, z:0);

            var newPosition = generatePoint;

            //创建当前列的房间
            List<Room> currentColumnRooms = new();

            var roomGapY = screenHeight / (amount + 1);

            //循环当前列的房间数量
            for (int i=0; i< amount; i++)
            {
                //最后一列特殊处理
                if (column == mapConfig.roomBlueprints.Count - 1)
                {
                    newPosition.x = screenWidth / 2 - border * 2;

                }
                else if (column != 0)
                {
                    newPosition.x = generatePoint.x + UnityEngine.Random.Range( -border/2, border/2);
                }
                newPosition.y = startHeight - roomGapY * i;
                //创建房间
                var room = Instantiate(roomPrefab,newPosition,Quaternion.identity, transform);
                RoomType newType = GetRandomRoomType(mapConfig.roomBlueprints[column].roomType);

                //设置只有第一列房间可以进入其他房间锁
                if(column == 0)
                {
                    room.roomState = RoomState.Attainable;
                }else                 {
                    room.roomState = RoomState.Locked;
                }

                room.SetupRoom(column, i, GetRoomData(newType));
                rooms.Add(room);
                currentColumnRooms.Add(room);

            }

            //判断当前列是否为第一列，如果不是则连接前一列的房间
            if(previousColumnRooms.Count > 0)
            {
                //创建两个列表的房间连接
                CreateConnections(previousColumnRooms, currentColumnRooms);
            }

            previousColumnRooms = currentColumnRooms;

        }

        SaveMap();
    }

    //创建房间连接
    private void CreateConnections (List<Room> column1, List<Room> column2)
    {
        HashSet<Room> connectedColumn2Rooms = new();

        foreach(var room in column1)
        {
            var targetRoom = ConnectToRandonRoom(room, column2, false);
            connectedColumn2Rooms.Add(targetRoom);
        }

        //检查确保Column2的每个房间至少有一个连接
        foreach (var room in column2)
        {
            if(!connectedColumn2Rooms.Contains(room))
            {
                ConnectToRandonRoom(room, column1, true);
            }
        }
    }

    private Room ConnectToRandonRoom(Room room, List<Room> column2, bool check)
    {
        Room targetRoom;

        targetRoom = column2[UnityEngine.Random.Range(0, column2.Count)];
        if(check)
        {
            targetRoom.linkTo.Add(new(room.column, room.line));

        }
        else
        {
            room.linkTo.Add(new(targetRoom.column, targetRoom.line));

        }

            //创建房间之间的连接线
            var line = Instantiate(linePrefab, transform);
        line.SetPosition(0, room.transform.position);
        line.SetPosition(1, targetRoom.transform.position);

        lines.Add(line);
        return targetRoom;

    }

    // 重新生成地图
    [ContextMenu("ReGenerateRoom")]
    public void ReGenerateRoom()
    {
        foreach (var room in rooms)
        {
            Destroy(room.gameObject);
        }

        foreach (var line in lines)
        {
            Destroy(line.gameObject);
        }

        rooms.Clear();
        lines.Clear();

        CreateMap();
    }

    private RoomDataSO GetRoomData(RoomType roomType)
    {
        return roomDataDict[roomType];
    }

    private RoomType GetRandomRoomType(RoomType flags)
    {
        string[] options = flags.ToString().Split(',');

        string randomOption = options[UnityEngine.Random.Range(0, options.Length)];

        RoomType roomType = (RoomType)Enum.Parse(typeof(RoomType), randomOption);

        return roomType;

    }

    private void SaveMap()
    {
        mapLayout.mapRoomDataList = new();

        for(int i = 0; i < rooms.Count; i++)
        {
            var room = new MapRoomData()
            {
                posX = rooms[i].transform.position.x,
                posY = rooms[i].transform.position.y,
                column = rooms[i].column,
                line = rooms[i].line,
                roomData = rooms[i].roomData,
                roomState = rooms[i].roomState,
                linkTo = rooms[i].linkTo
            };
            mapLayout.mapRoomDataList.Add(room);
        }

        mapLayout.linePositionList = new();
        for (int i = 0; i < lines.Count; i++)
        {
            var line = new LinePosition()
            {
                startPos = new SerializeVector3(lines[i].GetPosition(0)),
                endPos = new SerializeVector3(lines[i].GetPosition(1))
            };
            mapLayout.linePositionList.Add(line);
        }

    }

    private void LoadMap()
    {
        foreach (var roomData in mapLayout.mapRoomDataList)
        {
            var position = new Vector3(roomData.posX, roomData.posY, 0);
            var room = Instantiate(roomPrefab, position, Quaternion.identity, transform);
            room.roomState = roomData.roomState;
            room.SetupRoom(roomData.column, roomData.line, roomData.roomData);
            room.linkTo = roomData.linkTo;
            rooms.Add(room);
        }
        foreach (var lineData in mapLayout.linePositionList)
        {
            var line = Instantiate(linePrefab, transform);
            line.SetPosition(0, lineData.startPos.ToVector3());
            line.SetPosition(1, lineData.endPos.ToVector3());
            lines.Add(line);
        }
    }
}
