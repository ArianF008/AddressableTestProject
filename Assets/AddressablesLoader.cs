using System;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.UI;

public class AddressablesLoaderUI : MonoBehaviour
{
    [Header("Load By Key")]
    public string keyToLoad;

    [Header("Load By Asset Reference")]
    public AssetReference prefabReference;

    [Header("Spawn Settings")]
    public Vector3 spawnPosition = Vector3.zero;
    public Transform parent;

    public Button call;

    private void Start()
    {
        if (!String.IsNullOrEmpty(keyToLoad))
            call.onClick.AddListener(SpawnByKey);
        else
            call.onClick.AddListener(SpawnByReference);
    }

    // =============================
    //       PUBLIC UI METHODS
    // =============================

    /// <summary>
    /// Called from UI button to load by key.
    /// </summary>
    public void SpawnByKey()
    {
        LoadAndSpawn(keyToLoad, spawnPosition, parent, instance =>
        {
            Debug.Log("✔ Spawned by key: " + keyToLoad);
        });
    }

    /// <summary>
    /// Called from UI button to load by AssetReference.
    /// </summary>
    public void SpawnByReference()
    {
        LoadAndSpawn(prefabReference, spawnPosition, parent, instance =>
        {
            Debug.Log("✔ Spawned by reference: " + prefabReference.RuntimeKey);
        });
    }

    // =============================
    //       INTERNAL LOADER
    // =============================

    private async void LoadAndSpawn(string key, Vector3 pos, Transform parent, Action<GameObject> onDone = null)
    {
        try
        {
            var handle = Addressables.LoadAssetAsync<GameObject>(key);
            await handle.Task;

            if (handle.Status == AsyncOperationStatus.Succeeded)
            {
                GameObject obj = Instantiate(handle.Result, pos, Quaternion.identity, parent);
                onDone?.Invoke(obj);
            }
            else
            {
                Debug.LogError($"❌ Failed to load: {key}");
            }
        }
        catch (Exception ex)
        {
            Debug.LogError("❌ Exception loading prefab: " + ex);
        }
    }

    private async void LoadAndSpawn(AssetReference reference, Vector3 pos, Transform parent, Action<GameObject> onDone = null)
    {
        try
        {
            var handle = reference.LoadAssetAsync<GameObject>();
            await handle.Task;

            if (handle.Status == AsyncOperationStatus.Succeeded)
            {
                GameObject obj = Instantiate(handle.Result, pos, Quaternion.identity, parent);
                onDone?.Invoke(obj);
            }
            else
            {
                Debug.LogError($"❌ Failed to load: {reference.RuntimeKey}");
            }
        }
        catch (Exception ex)
        {
            Debug.LogError("❌ Exception loading prefab: " + ex);
        }
    }
}
