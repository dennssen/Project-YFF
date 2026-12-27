using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectiveTracker : MonoBehaviour
{
    public float radius = 15f;

    [SerializeField] private GameObject parent;
    [SerializeField] private ObjectiveManager manager;
    private float distance = 0f;
    public float maxDistance;
    [SerializeField] private GameObject tracker;
    [SerializeField] private GameObject threshold;

    private Vector3 maxVector = Vector3.one * 4;
    private Vector3 minVector = Vector3.zero;

    // Update is called once per frame
    void Update()
    {
        distance = ((Vector2)parent.transform.position - manager.objectivePosition).magnitude;

        if (distance > maxDistance)
        {
            distance = maxDistance;
        }

        Vector2 position = (Vector2)parent.transform.position + (UtilityClass.GetForward(parent.transform.position, manager.objectivePosition) * radius);

        threshold.transform.position = position;
        tracker.transform.position = position;

        Vector3 scale = UtilityClass.ClampVector((Vector3.one * ((maxDistance - distance) / maxDistance)) * 4, minVector, maxVector);

        tracker.transform.localScale = (Vector3.one * ((maxDistance - distance) / maxDistance)) * 4;
    }
}
