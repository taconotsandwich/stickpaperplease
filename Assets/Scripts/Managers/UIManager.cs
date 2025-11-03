using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class UIManager : MonoBehaviour
{
    [SerializeField] private Slider playerHealthSlider;
    [SerializeField] private Slider bossHealthSlider;
    [SerializeField] private TextMeshProUGUI playerHealthText;
    [SerializeField] private TextMeshProUGUI bossHealthText;
    
    private JetFighter player;
    private BossMonster boss;
    
    private int maxPlayerHealth;
    private int maxBossHealth;
    
    private void Start()
    {
        player = FindObjectOfType<JetFighter>();
        boss = FindObjectOfType<BossMonster>();
        
        if (player != null)
        {
            maxPlayerHealth = player.GetHealth();
            if (playerHealthSlider != null)
            {
                playerHealthSlider.maxValue = maxPlayerHealth;
                playerHealthSlider.value = maxPlayerHealth;
            }
        }
        
        if (boss != null)
        {
            maxBossHealth = boss.GetHealth();
            if (bossHealthSlider != null)
            {
                bossHealthSlider.maxValue = maxBossHealth;
                bossHealthSlider.value = maxBossHealth;
            }
        }
    }
    
    private void Update()
    {
        if (player != null && playerHealthSlider != null)
        {
            playerHealthSlider.value = player.GetHealth();
            if (playerHealthText != null)
            {
                playerHealthText.text = $"Player: {player.GetHealth()}/{maxPlayerHealth}";
            }
        }
        
        if (boss != null && bossHealthSlider != null)
        {
            bossHealthSlider.value = boss.GetHealth();
            if (bossHealthText != null)
            {
                bossHealthText.text = $"Boss: {boss.GetHealth()}/{maxBossHealth}";
            }
        }
    }
}
