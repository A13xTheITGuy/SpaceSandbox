using UnityEngine;

public class CelestialBody : MonoBehaviour
{
    [SerializeField] private string displayName;
    [SerializeField] private float radius = 1f;
    [SerializeField] private float massRelativeToEarth;
    [SerializeField] private float radiusKm;
    [SerializeField] private string parentName;
    [SerializeField] private bool isSun;

    public string DisplayName => string.IsNullOrEmpty(displayName) ? name : displayName;
    public float Radius => radius;
    public float MassRelativeToEarth => massRelativeToEarth;
    public float RadiusKm => radiusKm;
    public string ParentName => parentName;
    public bool IsSun => isSun;

    public void Setup(string bodyName, float worldRadius, float bodyMassRelativeToEarth, float bodyRadiusKm, string orbitalParentName, bool bodyIsSun)
    {
        displayName = bodyName;
        radius = worldRadius;
        massRelativeToEarth = bodyMassRelativeToEarth;
        radiusKm = bodyRadiusKm;
        parentName = orbitalParentName;
        isSun = bodyIsSun;
    }
}
