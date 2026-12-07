using UnityEngine;

public class VitezaSimularii : MonoBehaviour
{
    private static readonly float[] SpeedMultipliers = { 0.5f, 1f, 10f, 100f };
    private static readonly string[] SpeedLabels = { "0.5×", "1×", "10×", "100×" };

    public static VitezaSimularii Instance { get; private set; }

    public bool IsPaused { get; private set; }

    private int currentSpeedIndex = 1;

    public static VitezaSimularii EnsureInstance(GameObject host)
    {
        if (Instance != null)
            return Instance;

        return host.AddComponent<VitezaSimularii>();
    }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }

        Instance = this;
        ApplyTimeScale();
    }

    void OnDestroy()
    {
        if (Instance != this)
            return;

        Instance = null;
        Time.timeScale = 1f;
    }

    public void TogglePause()
    {
        IsPaused = !IsPaused;
        ApplyTimeScale();
    }

    void SetSpeed(int index)
    {
        currentSpeedIndex = index;
        ApplyTimeScale();
    }

    void ApplyTimeScale()
    {
        Time.timeScale = IsPaused ? 0f : SpeedMultipliers[currentSpeedIndex];
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
            TogglePause();

        if (Input.GetKeyDown(KeyCode.Alpha1))
            SetSpeed(0);
        else if (Input.GetKeyDown(KeyCode.Alpha2))
            SetSpeed(1);
        else if (Input.GetKeyDown(KeyCode.Alpha3))
            SetSpeed(2);
        else if (Input.GetKeyDown(KeyCode.Alpha4))
            SetSpeed(3);
    }

    void OnGUI()
    {
        GUILayout.BeginArea(new Rect(10f, 10f, 380f, 72f), GUI.skin.box);
        GUILayout.Label("Viteza simulării: " + SpeedLabels[currentSpeedIndex]);
        GUILayout.BeginHorizontal();

        bool previousGUIState = GUI.enabled;
        for (int i = 0; i < SpeedLabels.Length; i++)
        {
            GUI.enabled = previousGUIState && i != currentSpeedIndex;
            if (GUILayout.Button(SpeedLabels[i], GUILayout.Width(82f)))
                SetSpeed(i);
        }

        GUI.enabled = previousGUIState;
        GUILayout.EndHorizontal();
        GUILayout.EndArea();
    }
}
