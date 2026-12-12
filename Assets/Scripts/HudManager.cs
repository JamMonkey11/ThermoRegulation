using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;

public class HudManager : MonoBehaviour
{
    public static HudManager instance {get; private set;}

    [SerializeField] private TMP_Text healthText, heatText, pointText, goldText, timerText, interactTimerText;
    [SerializeField] private GameObject interactPrompt, pausePanel, overheatText;
    private bool paused;

    void Awake()
    {
        if(instance == null) instance = this;
    }

    public void SetHealth(float currentHealth, float maxHealth)
    {
        healthText.SetText("<mspace=0.4em>{0}/{1}</mspace>", Mathf.Ceil(currentHealth), maxHealth);
    }
    public void SetHeat(float trueHeat, float intHeat)
    {
        heatText.SetText("{0}", intHeat);
    }
    public void SetTimer(float time)
    {
        float seconds = time % 60;
        int minutes = Mathf.FloorToInt(time / 60);
        if(minutes > 0)
        {
            timerText.SetText("<mspace=0.4em>{0}:{1:00.00}</mspace>", minutes, seconds);
        }else
        {
            timerText.SetText("<mspace=0.4em>{0:0.00}</mspace>", seconds);
        }
    }
    public void SetXp(float currentXp, float targetXp)
    {
        pointText.SetText("{0}/{1}xp", Mathf.Floor(currentXp), targetXp);
    }
    public void SetGold(float currentGold)
    {
        goldText.SetText("{0}g", currentGold);
    }
    public void PauseGame(InputAction.CallbackContext context)
    {
        if(context.started)
        {
            paused = !paused;
            if(paused)
            {
                pausePanel.SetActive(true);
                Time.timeScale = 0f;
            }else
            {
                pausePanel.SetActive(false);
                Time.timeScale = 1f;
            }
        }
    }
    public void ShowOverheat(bool toggle)
    {
        overheatText.SetActive(toggle);
    }
    public void ShowInteract(bool toggle, string interactText, float remainingtime, float totalTime)
    {
        interactPrompt.GetComponent<TMP_Text>().SetText("[E] " + interactText);
        interactTimerText.SetText("({0:0.0}/{1})", remainingtime, totalTime);

        interactPrompt.SetActive(toggle);
    }
}
