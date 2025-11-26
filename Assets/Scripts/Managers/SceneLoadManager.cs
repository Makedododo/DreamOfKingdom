using System.Collections;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.SceneManagement;
using Cysharp.Threading.Tasks;                  // UniTask
using UnityEngine.ResourceManagement.AsyncOperations;

public class SceneLoadManager : MonoBehaviour
{
    private AssetReference currentScence;
    public AssetReference map;

    private Vector2Int currentRoomVector;

    [Header("广播")]
    public ObjectEventSO afterRoomLoadedEvent;

    public async void OnLoadRoomEvent(object data)
    {
        if (data is Room)
        {
            Room currentRoom = data as Room;
            
            var currentData = currentRoom.roomData;
            currentRoomVector = new Vector2Int(currentRoom.column, currentRoom.line);

            Debug.Log("加载房间场景：" + currentData.roomType);
            currentScence = currentData.sceneToLoad;
        }
        else
        {
            Debug.Log("不是 RoomDataSO 类型");
            return;
        }

        await UnloadSceneTask();
        await LoadSceneTask();

        afterRoomLoadedEvent.RaiseEvent(currentRoomVector, this);
    }

    private async UniTask LoadSceneTask()   // ← 改成 UniTask
    {
        var handle = currentScence.LoadSceneAsync(LoadSceneMode.Additive);
        await handle.Task;                  // Addressables 本身返回的就是 UniTask

        if (handle.Status == UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationStatus.Succeeded)
        {
            SceneManager.SetActiveScene(handle.Result.Scene);
        }
        else
        {
            Debug.LogError("场景加载失败: " + handle.OperationException);
        }
    }

    private async UniTask UnloadSceneTask()
    {
        var activeScene = SceneManager.GetActiveScene();
        if (activeScene.isLoaded)
        {
            await SceneManager.UnloadSceneAsync(activeScene).ToUniTask();
        }
    }

    public async void LoadMap()
    {
        await UnloadSceneTask();

        currentScence = map;

        await LoadSceneTask();
    }
}