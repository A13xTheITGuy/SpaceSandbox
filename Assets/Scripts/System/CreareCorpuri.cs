using System.Globalization;
using UnityEngine;

public class CreareCorpuri : MonoBehaviour
{
    private enum TipCorp
    {
        Planeta,
        Asteroid,
        Stea
    }

    private CelestialBehaviour gravitySimulation;
    private SolarSystemInit solarSystem;
    private CelestialSelector selector;
    private TipCorp selectedType;
    private string massInput = "0.01";
    private string positionX = "1600";
    private string positionY = "0";
    private string positionZ = "0";
    private string velocityX = "0";
    private string velocityY = "0";
    private string velocityZ = "0";
    private string errorMessage;
    private int bodyCount;

    void Awake()
    {
        gravitySimulation = GetComponent<CelestialBehaviour>();
        solarSystem = FindAnyObjectByType<SolarSystemInit>();
        selector = FindAnyObjectByType<CelestialSelector>();

        if (solarSystem != null && solarSystem.GetBody("Pamant") != null)
            positionX = (solarSystem.GetBody("Pamant").transform.position.x + 100f).ToString("0.##", CultureInfo.InvariantCulture);
    }

    public static bool IsPointerOverPanel(Vector2 screenPosition)
    {
        Vector2 guiPosition = new Vector2(screenPosition.x, Screen.height - screenPosition.y);
        return new Rect(10f, Screen.height - 310f, 410f, 300f).Contains(guiPosition);
    }

    void OnGUI()
    {
        GUILayout.BeginArea(new Rect(10f, Screen.height - 310f, 410f, 300f), GUI.skin.box);
        GUILayout.Label("Creare corp nou");

        int newType = GUILayout.SelectionGrid((int)selectedType, new[] { "Planetă", "Asteroid", "Stea" }, 3);
        if (newType != (int)selectedType)
        {
            selectedType = (TipCorp)newType;
            massInput = DefaultMass(selectedType);
            errorMessage = null;
        }

        GUILayout.BeginHorizontal();
        GUILayout.Label("Masă (mase terestre):", GUILayout.Width(170f));
        massInput = GUILayout.TextField(massInput);
        GUILayout.EndHorizontal();

        GUILayout.Label("Poziție (unități de simulare)");
        GUILayout.BeginHorizontal();
        positionX = CoordinateField("X", positionX);
        positionY = CoordinateField("Y", positionY);
        positionZ = CoordinateField("Z", positionZ);
        GUILayout.EndHorizontal();

        GUILayout.Label("Viteză inițială (km/s)");
        GUILayout.BeginHorizontal();
        velocityX = CoordinateField("X", velocityX);
        velocityY = CoordinateField("Y", velocityY);
        velocityZ = CoordinateField("Z", velocityZ);
        GUILayout.EndHorizontal();

        if (GUILayout.Button("Creează corp"))
            CreateBody();

        if (!string.IsNullOrEmpty(errorMessage))
            GUILayout.Label(errorMessage);

        GUILayout.EndArea();
    }

    string CoordinateField(string axis, string value)
    {
        GUILayout.Label(axis, GUILayout.Width(15f));
        return GUILayout.TextField(value, GUILayout.Width(90f));
    }

    void CreateBody()
    {
        if (!TryRead(massInput, out float mass) || mass <= 0f ||
            !TryRead(positionX, out float x) || !TryRead(positionY, out float y) || !TryRead(positionZ, out float z) ||
            !TryRead(velocityX, out float vx) || !TryRead(velocityY, out float vy) || !TryRead(velocityZ, out float vz))
        {
            errorMessage = "Introdu valori numerice valide și o masă mai mare decât zero.";
            return;
        }

        if (gravitySimulation == null || solarSystem == null)
        {
            errorMessage = "Sistemul de gravitație sau scara solară nu este configurată.";
            return;
        }

        float radiusKm = CalculateRadiusKm(selectedType, mass);
        float radiusUnits = radiusKm / solarSystem.KmPerRadiusUnit;
        if (radiusUnits <= 0f || float.IsNaN(radiusUnits) || float.IsInfinity(radiusUnits))
        {
            errorMessage = "Raza calculată nu este validă; verifică masa și scara razelor în SolarSystemInit.";
            return;
        }

        string bodyName = selectedType + " " + (++bodyCount);
        GameObject bodyObject = GameObject.CreatePrimitive(PrimitiveType.Sphere);
        bodyObject.name = bodyName;
        bodyObject.transform.position = new Vector3(x, y, z);
        bodyObject.transform.localScale = Vector3.one * radiusUnits * 2f;

        Rigidbody bodyRigidbody = bodyObject.AddComponent<Rigidbody>();
        bodyRigidbody.mass = mass;
        bodyRigidbody.useGravity = false;
        bodyRigidbody.linearVelocity = new Vector3(vx, vy, vz) * (86400f * gravitySimulation.SimulatedDaysPerSecond / solarSystem.KmPerDistUnit);

        CelestialBody celestialBody = bodyObject.AddComponent<CelestialBody>();
        celestialBody.Setup(bodyName, radiusUnits, mass, radiusKm, null, false);
        SetBodyColor(bodyObject, selectedType);

        gravitySimulation.RegisterBody(bodyObject);
        if (selector != null)
            selector.Select(celestialBody);

        errorMessage = null;
    }

    static bool TryRead(string value, out float result)
    {
        return float.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out result) &&
               !float.IsNaN(result) && !float.IsInfinity(result);
    }

    static string DefaultMass(TipCorp type)
    {
        switch (type)
        {
            case TipCorp.Asteroid: return "0.000001";
            case TipCorp.Stea: return "333000";
            default: return "0.01";
        }
    }

    static float CalculateRadiusKm(TipCorp type, float massEarth)
    {
        switch (type)
        {
            case TipCorp.Asteroid:
                return 100f * Mathf.Pow(massEarth / 0.000001f, 1f / 3f);
            case TipCorp.Stea:
                return 696340f * Mathf.Pow(massEarth / 333000f, 1f / 3f);
            default:
                return 6378f * Mathf.Pow(massEarth, 1f / 3f);
        }
    }

    static void SetBodyColor(GameObject bodyObject, TipCorp type)
    {
        Renderer bodyRenderer = bodyObject.GetComponent<Renderer>();
        if (bodyRenderer == null)
            return;

        switch (type)
        {
            case TipCorp.Asteroid:
                bodyRenderer.material.color = new Color(0.55f, 0.45f, 0.35f);
                break;
            case TipCorp.Stea:
                bodyRenderer.material.color = new Color(1f, 0.75f, 0.25f);
                break;
            default:
                bodyRenderer.material.color = new Color(0.25f, 0.55f, 1f);
                break;
        }
    }
}
