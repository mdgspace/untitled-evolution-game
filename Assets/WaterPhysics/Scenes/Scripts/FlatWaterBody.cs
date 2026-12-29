using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class FlatWaterBody : WaterBody
{
    private BoxCollider waterBox;

    private void Awake()
    {
        waterBox = GetComponent<BoxCollider>();
    }

    public override float GetSurfaceHeight(Vector3 worldPoint)
    {
        return waterBox.bounds.max.y;
    }
}
