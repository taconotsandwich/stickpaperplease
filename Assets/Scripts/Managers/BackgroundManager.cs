using UnityEngine;

public class BackgroundManager : MonoBehaviour
{
    [SerializeField] private Sprite backgroundSprite;
    
    private SpriteRenderer backgroundSpriteRenderer;
    
    private void Start()
    {
        // Create background sprite if one is assigned
        if (backgroundSprite != null)
        {
            Debug.Log("Creating background sprite...");
            CreateBackgroundSprite();
        }
        else
        {
            Debug.LogWarning("BackgroundManager: No sprite assigned!");
        }
    }
    
    private void CreateBackgroundSprite()
    {
        // Create a background GameObject with sprite
        GameObject bgObject = new GameObject("Background");
        backgroundSpriteRenderer = bgObject.AddComponent<SpriteRenderer>();
        backgroundSpriteRenderer.sprite = backgroundSprite;
        backgroundSpriteRenderer.sortingOrder = -100; // Behind everything

        // Position and scale to fit camera view exactly
        Camera mainCamera = Camera.main;
        if (mainCamera != null)
        {
            // Center the background on the camera
            Vector3 camPos = mainCamera.transform.position;
            bgObject.transform.position = new Vector3(camPos.x, camPos.y, 0f);

            // Compute camera world size
            float cameraHeight = mainCamera.orthographicSize * 2f;
            float cameraWidth = cameraHeight * mainCamera.aspect;

            // Compute sprite world size (when scale = 1)
            Vector2 spriteWorldSize = backgroundSprite.bounds.size;
            if (spriteWorldSize.x <= 0f || spriteWorldSize.y <= 0f)
            {
                Debug.LogWarning("BackgroundManager: Sprite bounds size is zero. Check sprite import settings (Pixels Per Unit, Sprite Mode).");
                spriteWorldSize = Vector2.one; // prevent division by zero
            }

            // Scale factors needed to fit camera view
            float scaleX = cameraWidth / spriteWorldSize.x;
            float scaleY = cameraHeight / spriteWorldSize.y;

            bgObject.transform.localScale = new Vector3(scaleX, scaleY, 1f);

            Debug.Log($"Background: cam {cameraWidth:F2}x{cameraHeight:F2}, sprite {spriteWorldSize.x:F2}x{spriteWorldSize.y:F2}, scale {scaleX:F2}x{scaleY:F2}, pos {bgObject.transform.position}");
        }
        else
        {
            Debug.LogError("BackgroundManager: No Main Camera found (tagged 'MainCamera').");
        }

        // Parent under manager for organization only (keep world position)
        bgObject.transform.SetParent(transform, true);
    }
    
    /// <summary>
    /// Change the background sprite
    /// </summary>
    public void SetBackgroundSprite(Sprite sprite)
    {
        backgroundSprite = sprite;
        if (backgroundSpriteRenderer != null)
        {
            backgroundSpriteRenderer.sprite = sprite;
        }
    }
}
