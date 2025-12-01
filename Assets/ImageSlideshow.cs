using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.UI;

public class RemoteImageSlideshow : MonoBehaviour
{
    public Image targetImage;
    public string[] imageKeys;
    public float interval = 2f;

    private int currentIndex = 0;
    private float timer = 0f;

    private Sprite[] loadedImages;
    private List<AsyncOperationHandle<Sprite>> handles = new List<AsyncOperationHandle<Sprite>>();
    public Button StartSlideShowButton;

    private bool isReady = false;

    private void Start()
    {
        StartSlideShowButton.onClick.AddListener(StartSlideshow);
    }

    public void StartSlideshow()
    {
        Debug.Log("▶ Starting slideshow...");
        loadedImages = new Sprite[imageKeys.Length];
        StartCoroutine(LoadAllImages());
    }

    private IEnumerator LoadAllImages()
    {
        Debug.Log($"📥 Starting to load {imageKeys.Length} images...");

        for (int i = 0; i < imageKeys.Length; i++)
        {
            string key = imageKeys[i];
            Debug.Log($"🔍 Loading sprite: {key}");

            var handle = Addressables.LoadAssetAsync<Sprite>(key);
            handles.Add(handle);

            yield return handle;

            if (handle.Status == AsyncOperationStatus.Succeeded)
            {
                Debug.Log($"✔ Loaded sprite successfully: {key}");
                loadedImages[i] = handle.Result;
            }
            else
            {
                Debug.LogError($"❌ Failed to load sprite: {key}");
            }
        }

        Debug.Log("📥 Finished loading all images.");

        if (loadedImages.Length > 0 && loadedImages[0] != null)
        {
            targetImage.sprite = loadedImages[0];
            Debug.Log($"🖼️ Displaying first image: {imageKeys[0]}");
        }
        else
        {
            Debug.LogWarning("⚠ No images loaded to display.");
        }

        isReady = true;
        Debug.Log("🎉 Slideshow READY!");
    }

    private void Update()
    {
        if (!isReady)
            return;

        if (loadedImages == null || loadedImages.Length == 0)
            return;

        timer += Time.deltaTime;

        if (timer >= interval)
        {
            timer = 0f;
            NextImage();
        }
    }

    private void NextImage()
    {
        currentIndex = (currentIndex + 1) % loadedImages.Length;

        Debug.Log($"➡ Changing to image index {currentIndex}: {imageKeys[currentIndex]}");

        if (targetImage != null)
        {
            targetImage.sprite = loadedImages[currentIndex];
        }
    }

    // 🔥 CALL THIS BEFORE clearing Addressables cache
    public void ClearAll()
    {
        Debug.Log("🧹 Clearing slideshow...");

        if (targetImage != null)
        {
            targetImage.sprite = null;
            Debug.Log("🧼 UI Image cleared.");
        }

        Debug.Log($"🧹 Releasing {handles.Count} loaded assets...");

        foreach (var handle in handles)
        {
            Debug.Log($"🔻 Releasing handle for asset: {handle.DebugName}");
            Addressables.Release(handle);
        }

        handles.Clear();
        loadedImages = null;
        currentIndex = 0;
        timer = 0f;

        Debug.Log("✔ Slideshow cleared and all Addressables released.");
    }

    private void OnDestroy()
    {
        Debug.Log("💥 Slideshow destroyed. Releasing assets.");
        ClearAll();
    }
}
