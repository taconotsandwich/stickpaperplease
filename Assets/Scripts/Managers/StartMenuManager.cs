using UnityEngine;

public class StartMenuManager : MonoBehaviour
{
    [Header("Start Menu Sprite")]
    [SerializeField] private Sprite startMenuSprite;
    [Tooltip("If true, any key/click/touch starts the game.")]
    [SerializeField] private bool anyInputStarts = true;
    [Tooltip("Optional dedicated key to start if anyInputStarts is false.")]
    [SerializeField] private KeyCode startKey = KeyCode.Space;
    [Tooltip("Disable player/boss scripts while menu is showing to prevent actions.")]
    [SerializeField] private bool disableActorsWhileMenu = true;

    private GameObject startMenuGO;
    private bool isShowing;
    private MonoBehaviour[] disabledBehaviours;

    private void Start()
    {
        if (startMenuSprite != null)
        {
            ShowStartMenu();
        }
    }

    private void Update()
    {
        if (!isShowing) return;

        bool trigger = false;
        if (anyInputStarts)
        {
            // "Any key" only – exclude mouse/touch per user request
            trigger = Input.anyKeyDown;
        }
        else
        {
            trigger = Input.GetKeyDown(startKey);
        }

        if (trigger)
        {
            StartGame();
        }
    }

    private void ShowStartMenu()
    {
        isShowing = true;
        Time.timeScale = 0f;

        // Create overlay sprite
        startMenuGO = new GameObject("StartMenuOverlay");
        var sr = startMenuGO.AddComponent<SpriteRenderer>();
        sr.sprite = startMenuSprite;
        sr.sortingOrder = 10000; // ensure on top of everything

        // Position at camera center
        var cam = Camera.main;
        if (cam == null)
        {
            Debug.LogWarning("StartMenuManager: No Main Camera found. Overlay may not be visible.");
        }
        Vector3 camPos = cam != null ? cam.transform.position : Vector3.zero;
        startMenuGO.transform.position = new Vector3(camPos.x, camPos.y, 0f);

        // Scale to fit screen
        if (startMenuSprite != null)
        {
            Vector2 spriteSize = startMenuSprite.bounds.size; // in world units
            float camHeight = cam != null && cam.orthographic ? cam.orthographicSize * 2f : 10f;
            float camWidth = camHeight * (cam != null ? cam.aspect : (16f / 9f));

            float scaleX = camWidth / Mathf.Max(0.0001f, spriteSize.x);
            float scaleY = camHeight / Mathf.Max(0.0001f, spriteSize.y);
            float scale = Mathf.Max(scaleX, scaleY); // cover entire screen
            startMenuGO.transform.localScale = new Vector3(scale, scale, 1f);
        }

        if (disableActorsWhileMenu)
        {
            // Disable key gameplay behaviours so no input/actions occur during menu
            var player = FindObjectOfType<JetFighter>();
            var boss = FindObjectOfType<BossMonster>();

            var list = new System.Collections.Generic.List<MonoBehaviour>();
            if (player != null && player.enabled)
            {
                player.enabled = false;
                list.Add(player);
            }
            if (boss != null && boss.enabled)
            {
                boss.enabled = false;
                list.Add(boss);
            }
            disabledBehaviours = list.ToArray();
        }
    }

    public void StartGame()
    {
        if (!isShowing) return;
        isShowing = false;

        if (startMenuGO != null)
        {
            Destroy(startMenuGO);
        }

        if (disableActorsWhileMenu && disabledBehaviours != null)
        {
            foreach (var b in disabledBehaviours)
            {
                if (b != null) b.enabled = true;
            }
            disabledBehaviours = null;
        }

        Time.timeScale = 1f;
        Debug.Log("Game started.");
    }
}
