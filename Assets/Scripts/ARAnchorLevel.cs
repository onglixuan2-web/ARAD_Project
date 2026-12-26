using UnityEngine;
using UnityEngine.XR.ARFoundation;

public class ARAnchorLevel : MonoBehaviour
{
    [SerializeField] private ARPlaceLevel placeLevel;
    [SerializeField] private ARPlaneManager planeManager;
    [SerializeField] private GameObject confirmButton;

    public void ConfirmPlacement()
    {
        if (placeLevel == null || placeLevel.spawnedLevel == null)
        {
            Debug.LogWarning("No spawned Pac-Man level found to anchor.");
            return;
        }

        GameObject level = placeLevel.spawnedLevel;

        // Attach an ARAnchor directly to the spawned level if it doesn't have one yet
        if (level.GetComponent<ARAnchor>() == null)
        {
            level.AddComponent<ARAnchor>();
        }

        // Stop plane detection once anchored to improve stability and performance
        if (planeManager != null)
        {
            planeManager.enabled = false;
        }

        // Hide the Confirm Placement button after anchoring
        if (confirmButton != null)
        {
            confirmButton.SetActive(false);
        }

        GameManager.Instance?.StartGame();
    }
}
