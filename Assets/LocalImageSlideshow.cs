using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class LocalImageSlideshow : MonoBehaviour
{
    [Header("UI")]
    public Image targetImage;
    public Button StartSlideShowButton;

    [Header("Sprites (Assign in Inspector)")]
    public Sprite[] sprites;

    [Header("Settings")]
    public float interval = 2f;

    private int currentIndex = 0;
    private float timer = 0f;
    private bool isReady = false;

    private void Start()
    {
        if (StartSlideShowButton != null)
            StartSlideShowButton.onClick.AddListener(StartSlideshow);
    }

    public void StartSlideshow()
    {
        if (sprites == null || sprites.Length == 0)
        {
            Debug.LogWarning("⚠ No sprites assigned for slideshow.");
            return;
        }

        currentIndex = 0;
        timer = 0f;
        isReady = true;

        // Display first image immediately
        if (targetImage != null)
        {
            targetImage.sprite = sprites[0];
            Debug.Log($"🖼️ Displaying first sprite: {sprites[0].name}");
        }

        Debug.Log($"▶ Slideshow started with {sprites.Length} sprites.");
    }

    private void Update()
    {
        if (!isReady || sprites == null || sprites.Length == 0)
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
        currentIndex = (currentIndex + 1) % sprites.Length;

        if (targetImage != null)
        {
            targetImage.sprite = sprites[currentIndex];
            Debug.Log($"➡ Switched to sprite index {currentIndex}: {sprites[currentIndex].name}");
        }
    }

    public void ClearSlideshow()
    {
        Debug.Log("🧹 Clearing slideshow...");

        if (targetImage != null)
        {
            targetImage.sprite = null;
            Debug.Log("🧼 UI Image cleared.");
        }

        currentIndex = 0;
        timer = 0f;
        isReady = false;

        Debug.Log("✔ Slideshow cleared.");
    }

    private void OnDestroy()
    {
        ClearSlideshow();
        Debug.Log("💥 Slideshow destroyed.");
    }
}
