using System.Globalization;
using UnityEngine;

public class PanouInformatii : MonoBehaviour
{
    private const double EarthMassKg = 5.9722e24;
    private const double SecondsPerDay = 86400d;

    private CelestialSelector selector;
    private SolarSystemInit solarSystem;
    private CelestialBehaviour celestialBehaviour;
    private CelestialBody selectedBody;

    void Awake()
    {
        selector = GetComponent<CelestialSelector>();
        solarSystem = FindAnyObjectByType<SolarSystemInit>();
        celestialBehaviour = FindAnyObjectByType<CelestialBehaviour>();
    }

    void OnEnable()
    {
        if (selector != null)
        {
            selector.SelectionChanged += OnSelectionChanged;
            OnSelectionChanged(selector.Selected);
        }
    }

    void OnDisable()
    {
        if (selector != null)
            selector.SelectionChanged -= OnSelectionChanged;
    }

    void OnSelectionChanged(CelestialBody body)
    {
        selectedBody = body;
    }

    void OnGUI()
    {
        if (selectedBody == null)
            return;

        Rigidbody bodyRigidbody = selectedBody.GetComponent<Rigidbody>();
        double massEarth = selectedBody.MassRelativeToEarth;
        if (massEarth <= 0d && bodyRigidbody != null)
            massEarth = bodyRigidbody.mass;

        double radiusKm = selectedBody.RadiusKm;
        if (radiusKm <= 0d && solarSystem != null)
            radiusKm = selectedBody.Radius * solarSystem.KmPerRadiusUnit;

        double kmPerUnit = solarSystem != null ? solarSystem.KmPerDistUnit : 1d;
        double simulatedDaysPerSecond = celestialBehaviour != null
            ? celestialBehaviour.SimulatedDaysPerSecond
            : 1d;

        double speedKmPerSecond = 0d;
        double distanceFromSunKm = 0d;
        double orbitalPeriodDays = 0d;
        bool hasSpeed = bodyRigidbody != null && simulatedDaysPerSecond > 0d;
        bool hasDistance = solarSystem != null && solarSystem.SunObject != null;
        bool hasOrbitalPeriod = false;

        if (hasSpeed)
            speedKmPerSecond = bodyRigidbody.linearVelocity.magnitude * kmPerUnit / (simulatedDaysPerSecond * SecondsPerDay);

        if (hasDistance)
        {
            distanceFromSunKm = Vector3.Distance(selectedBody.transform.position, solarSystem.SunObject.transform.position) * kmPerUnit;

            GameObject parentObject = selectedBody.IsSun
                ? null
                : (!string.IsNullOrEmpty(selectedBody.ParentName)
                    ? solarSystem.GetBody(selectedBody.ParentName)
                    : solarSystem.SunObject);
            Rigidbody parentRigidbody = parentObject != null ? parentObject.GetComponent<Rigidbody>() : null;

            if (parentObject != null && bodyRigidbody != null)
            {
                float separation = Vector3.Distance(selectedBody.transform.position, parentObject.transform.position);
                Vector3 parentVelocity = parentRigidbody != null ? parentRigidbody.linearVelocity : Vector3.zero;
                float relativeSpeed = (bodyRigidbody.linearVelocity - parentVelocity).magnitude;
                if (separation > 0f && relativeSpeed > 0f && simulatedDaysPerSecond > 0d)
                {
                    orbitalPeriodDays = 2d * System.Math.PI * separation / relativeSpeed * simulatedDaysPerSecond;
                    hasOrbitalPeriod = true;
                }
            }
        }

        GUILayout.BeginArea(new Rect(Screen.width - 330f, 20f, 310f, 210f), GUI.skin.box);
        GUILayout.Label("Informații: " + selectedBody.DisplayName);
        GUILayout.Label("Masă: " + (massEarth > 0d
            ? (massEarth * EarthMassKg).ToString("0.###E+0", CultureInfo.InvariantCulture) + " kg"
            : "indisponibilă"));
        GUILayout.Label("Rază: " + (radiusKm > 0d ? radiusKm.ToString("N0", CultureInfo.InvariantCulture) + " km" : "indisponibilă"));
        GUILayout.Label("Viteză: " + (hasSpeed ? speedKmPerSecond.ToString("N2", CultureInfo.InvariantCulture) + " km/s" : "indisponibilă"));
        GUILayout.Label("Distanță față de Soare: " + (hasDistance ? distanceFromSunKm.ToString("N0", CultureInfo.InvariantCulture) + " km" : "indisponibilă"));
        GUILayout.Label("Perioadă orbitală (estimativă): " + (hasOrbitalPeriod ? orbitalPeriodDays.ToString("N2", CultureInfo.InvariantCulture) + " zile" : "indisponibilă"));
        GUILayout.EndArea();
    }
}
