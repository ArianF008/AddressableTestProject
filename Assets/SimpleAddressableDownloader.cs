using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

public class SimpleAddressableDownloader : MonoBehaviour
{
    [Header("Labels to Download")]
    public string[] labels;

    [Header("UI")]
    public Slider progressSlider;
    public Text progressText;
    public Button clearCacheButton;
    public Button StartDownloadingContentButton;

    [Header("Settings")]
    public float retryDelay = 5f;
    public int maxRetries = 3;

    [Header("Slideshow")]
    public RemoteImageSlideshow slideshow;

    void Start()
    {
        if (progressSlider != null) progressSlider.value = 0f;
        if (clearCacheButton != null) clearCacheButton.onClick.AddListener(ClearAddressablesCache);
        if (StartDownloadingContentButton != null) StartDownloadingContentButton.onClick.AddListener(StartDownloadingContent);
    }

    private void ClearAddressablesCache()
    {
        if (slideshow != null)
            slideshow.ClearAll();

        Caching.ClearCache();
        Addressables.CleanBundleCache();
        Addressables.ClearDependencyCacheAsync("*", true);

        Debug.Log("🗑️ Addressables cache cleared!");

        if (progressSlider != null) progressSlider.value = 0f;
        if (progressText != null) progressText.text = "Cache cleared";
    }

    private void StartDownloadingContent()
    {
        StartCoroutine(DownloadCoroutine());
    }

    private IEnumerator DownloadCoroutine()
    {
        if (labels == null || labels.Length == 0)
        {
            Debug.LogError("❌ No labels assigned!");
            yield break;
        }

        foreach (string label in labels)
        {
            int attempts = 0;
            bool success = false;

            while (!success && attempts < maxRetries)
            {
                attempts++;

                var sizeHandle = Addressables.GetDownloadSizeAsync(label);
                yield return sizeHandle;

                if (sizeHandle.Status != AsyncOperationStatus.Succeeded)
                {
                    Debug.LogError($"❌ Failed to get download size for {label}");
                    yield return new WaitForSeconds(retryDelay);
                    continue;
                }

                long size = sizeHandle.Result;
                float sizeMB = size / 1024f / 1024f;

                if (size == 0)
                {
                    Debug.Log($"✔ {label} is already cached.");
                    if (progressSlider != null) progressSlider.value = 1f;
                    if (progressText != null) progressText.text = $"{label}: 100% (cached)";
                    success = true;
                    Addressables.Release(sizeHandle);
                    yield return null;
                    continue;
                }

                var downloadHandle = Addressables.DownloadDependenciesAsync(label);

                while (!downloadHandle.IsDone)
                {
                    var status = downloadHandle.GetDownloadStatus();
                    float p = (status.TotalBytes > 0) ? (float)status.DownloadedBytes / status.TotalBytes : 0f;
                    float downloadedMB = status.DownloadedBytes / (1024f * 1024f);
                    float totalMB = status.TotalBytes / (1024f * 1024f);

                    if (progressSlider != null) progressSlider.value = p;
                    if (progressText != null) progressText.text = $"{label}: {p * 100:0.0}% ({downloadedMB:0.00}/{totalMB:0.00} MB)";

                    yield return null;
                }

                if (downloadHandle.Status == AsyncOperationStatus.Succeeded)
                {
                    var finalStatus = downloadHandle.GetDownloadStatus();
                    float finalMB = finalStatus.TotalBytes / (1024f * 1024f);

                    Debug.Log($"✅ Finished downloading: {label} ({finalMB:0.00} MB)");
                    success = true;

                    if (progressSlider != null) progressSlider.value = 1f;
                    if (progressText != null)
                        progressText.text = $"{label}: 100% ({finalMB:0.00}/{finalMB:0.00} MB)";
                }
                else
                {
                    Debug.LogError($"❌ Download failed for {label}, retrying...");
                    yield return new WaitForSeconds(retryDelay);
                }

                Addressables.Release(downloadHandle);
                Addressables.Release(sizeHandle);
            }

            if (!success)
                Debug.LogError($"❌ FAILED completely: {label}");
        }

        Debug.Log("🎉 All labels processed!");

        // Optional: start slideshow
        //if (slideshow != null)
        //    slideshow.StartSlideshow();
    }
}
