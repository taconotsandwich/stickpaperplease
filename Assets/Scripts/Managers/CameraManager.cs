using UnityEngine;

public class CameraManager : MonoBehaviour
{
    public static CameraManager Instance { get; private set; }
    
    private Camera mainCamera;
    private float screenWidth;
    private float screenHeight;
    private float worldWidth;
    private float worldHeight;
    
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
        }
    }
    
    private void Start()
    {
        mainCamera = Camera.main;
        if (mainCamera == null)
        {
            Debug.LogError("No main camera found!");
            return;
        }
        
        CalculateScreenBounds();
    }
    
    private void CalculateScreenBounds()
    {
        // Get screen dimensions
        screenWidth = Screen.width;
        screenHeight = Screen.height;
        
        // Convert screen size to world size
        float cameraHeight = mainCamera.orthographicSize * 2f;
        float cameraWidth = cameraHeight * mainCamera.aspect;
        
        worldWidth = cameraWidth;
        worldHeight = cameraHeight;
    }
    
    /// <summary>
    /// Get the left boundary of the screen in world coordinates
    /// </summary>
    public float GetLeftBound()
    {
        return mainCamera.transform.position.x - worldWidth / 2f;
    }
    
    /// <summary>
    /// Get the right boundary of the screen in world coordinates
    /// </summary>
    public float GetRightBound()
    {
        return mainCamera.transform.position.x + worldWidth / 2f;
    }
    
    /// <summary>
    /// Get the bottom boundary of the screen in world coordinates
    /// </summary>
    public float GetBottomBound()
    {
        return mainCamera.transform.position.y - worldHeight / 2f;
    }
    
    /// <summary>
    /// Get the top boundary of the screen in world coordinates
    /// </summary>
    public float GetTopBound()
    {
        return mainCamera.transform.position.y + worldHeight / 2f;
    }
    
    /// <summary>
    /// Clamp a position to stay within screen bounds
    /// </summary>
    public Vector3 ClampToScreenBounds(Vector3 position, float padding = 0.5f)
    {
        position.x = Mathf.Clamp(position.x, GetLeftBound() + padding, GetRightBound() - padding);
        position.y = Mathf.Clamp(position.y, GetBottomBound() + padding, GetTopBound() - padding);
        return position;
    }
    
    /// <summary>
    /// Check if a position is out of screen bounds
    /// </summary>
    public bool IsOutOfBounds(Vector3 position, float padding = 0.5f)
    {
        return position.x < GetLeftBound() - padding || 
               position.x > GetRightBound() + padding ||
               position.y < GetBottomBound() - padding || 
               position.y > GetTopBound() + padding;
    }
}
