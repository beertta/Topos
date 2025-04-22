using UnityEngine;
using UnityEngine.XR.ARFoundation;
using UnityEngine.XR.ARSubsystems;
using System.Collections.Generic;

public class QRHoleTracker : MonoBehaviour
{
    public ARTrackedImageManager trackedImageManager;
    public GameObject holePrefab;

    private Dictionary<string, GameObject> spawnedHoles = new Dictionary<string, GameObject>();

    void OnEnable()
    {
        trackedImageManager.trackedImagesChanged += OnTrackedImagesChanged;
    }

    void OnDisable()
    {
        trackedImageManager.trackedImagesChanged -= OnTrackedImagesChanged;
    }

    void OnTrackedImagesChanged(ARTrackedImagesChangedEventArgs args)
    {
        foreach (var added in args.added)
        {
            GameObject hole = Instantiate(holePrefab, added.transform);
            spawnedHoles[added.referenceImage.name] = hole;
        }

        foreach (var updated in args.updated)
        {
            GameObject hole;
            if (spawnedHoles.TryGetValue(updated.referenceImage.name, out hole))
            {
                hole.SetActive(updated.trackingState == TrackingState.Tracking);
            }
        }

        foreach (var removed in args.removed)
        {
            if (spawnedHoles.TryGetValue(removed.referenceImage.name, out GameObject hole))
            {
                Destroy(hole);
                spawnedHoles.Remove(removed.referenceImage.name);
            }
        }
    }

    public List<GameObject> GetActiveHoles()
    {
        return new List<GameObject>(spawnedHoles.Values);
    }
}
