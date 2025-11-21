using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.SceneManagement;
using System.Threading.Tasks;

public class SceneLoadManager : MonoBehaviour
{
    private AssetReference currentScence;

    public AssetReference map;
    public async void OnLoadRoomEvent(object data)
    {
        if(data is RoomDataSO)
        {
            var currentData = (RoomDataSO)data;
            Debug.Log("加载房间场景：" + currentData.roomType);
            currentScence = currentData.sceneToLoad;
        }
        else
        {
            Debug.Log("不是 RoomDataSO 类型");
        }
        await UnloadSceneTask();

        await LoadSceneTask();
    }

    private async Awaitable LoadSceneTask()
    {
        var s = currentScence.LoadSceneAsync(LoadSceneMode.Additive);
        await s.Task;

        if(s.Status == UnityEngine.ResourceManagement.AsyncOperations.AsyncOperationStatus.Succeeded)
        {
            SceneManager.SetActiveScene(s.Result.Scene);
        }
    }

    private async Awaitable UnloadSceneTask()
    {
        await SceneManager.UnloadSceneAsync(SceneManager.GetActiveScene());
    }
}
