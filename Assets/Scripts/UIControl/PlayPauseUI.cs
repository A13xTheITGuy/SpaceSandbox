using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayPauseUI : MonoBehaviour
{
    [SerializeField] private Button playPauseButton;
    [SerializeField] private TMP_Text label;

    private static PlayPauseUI buttonHandler;
    private VitezaSimularii simulationSpeed;
    private bool displayedPaused;

    void Awake()
    {
        if (playPauseButton == null)
            playPauseButton = GameObject.FindGameObjectWithTag("PlayPauseButton")?.GetComponent<Button>();
        if (label == null && playPauseButton != null)
            label = playPauseButton.GetComponentInChildren<TMP_Text>();

        Canvas canvas = FindObjectOfType<Canvas>();
        GameObject host = canvas != null ? canvas.gameObject :
            (playPauseButton != null ? playPauseButton.gameObject : gameObject);
        simulationSpeed = VitezaSimularii.EnsureInstance(host);
    }

    void OnEnable()
    {
        RegisterButtonHandler();
        Apply();
    }

    void OnDisable()
    {
        if (buttonHandler != this)
            return;

        if (playPauseButton != null)
            playPauseButton.onClick.RemoveListener(Toggle);
        buttonHandler = null;

        PlayPauseUI[] controls = FindObjectsOfType<PlayPauseUI>();
        foreach (PlayPauseUI control in controls)
        {
            if (control != this && control.isActiveAndEnabled)
            {
                control.RegisterButtonHandler();
                break;
            }
        }
    }

    void RegisterButtonHandler()
    {
        if (buttonHandler != null || playPauseButton == null)
            return;

        buttonHandler = this;
        playPauseButton.onClick.AddListener(Toggle);
    }

    void Toggle()
    {
        simulationSpeed.TogglePause();
        Apply();
    }

    void Apply()
    {
        displayedPaused = simulationSpeed != null && simulationSpeed.IsPaused;
        if (label != null)
            label.text = displayedPaused ? "Play" : "Pause";
    }

    void Update()
    {
        if (simulationSpeed != null && displayedPaused != simulationSpeed.IsPaused)
            Apply();
    }
}
