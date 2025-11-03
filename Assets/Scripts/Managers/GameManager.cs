using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    
    [SerializeField] private GameObject uiCanvas;
    [Header("End Screen Sprites")]
    [SerializeField] private Sprite winSprite;
    [SerializeField] private Sprite loseSprite;
    
    private GameObject endOverlay;
    private bool isGameOver = false;
    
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
    
    private void Update()
    {
        if (isGameOver)
        {
            // Allow restart on any key only (consistent with start menu)
            if (Input.anyKeyDown)
            {
                RestartGame();
            }
        }
    }
    
    public void GameOver(bool playerWon)
    {
        // Pause will be applied after showing overlay; mark game over for restart input
        Time.timeScale = 0f; // Pause the game
        isGameOver = true;
        if (playerWon)
        {
            Debug.Log("YOU WIN! Boss defeated!");
        }
        else
        {
            Debug.Log("GAME OVER! You were defeated.");
        }

        ShowEndOverlay(playerWon);
    }

    private void ShowEndOverlay(bool playerWon)
    {
        // Clear previous overlay if any
        if (endOverlay != null)
        {
            Destroy(endOverlay);
            endOverlay = null;
        }

        Sprite spriteToShow = playerWon ? winSprite : loseSprite;
        if (spriteToShow == null)
        {
            return; // nothing to display
        }

        endOverlay = new GameObject("EndScreenOverlay");
        var sr = endOverlay.AddComponent<SpriteRenderer>();
        sr.sprite = spriteToShow;
        sr.sortingOrder = 20000; // above everything, including start menu

        var cam = Camera.main;
        Vector3 camPos = cam != null ? cam.transform.position : Vector3.zero;
        endOverlay.transform.position = new Vector3(camPos.x, camPos.y, 0f);

        // Scale to fully cover camera view
        Vector2 spriteSize = spriteToShow.bounds.size;
        float camHeight = cam != null && cam.orthographic ? cam.orthographicSize * 2f : 10f;
        float camWidth = camHeight * (cam != null ? cam.aspect : (16f / 9f));
        float scaleX = camWidth / Mathf.Max(0.0001f, spriteSize.x);
        float scaleY = camHeight / Mathf.Max(0.0001f, spriteSize.y);
        float scale = Mathf.Max(scaleX, scaleY); // cover entire screen
        endOverlay.transform.localScale = new Vector3(scale, scale, 1f);
    }

    private void RestartGame()
    {
        // Unpause and reload the active scene
        Time.timeScale = 1f;
        isGameOver = false;
        if (endOverlay != null)
        {
            Destroy(endOverlay);
            endOverlay = null;
        }
        Scene current = SceneManager.GetActiveScene();
        SceneManager.LoadScene(current.name);
    }
}
