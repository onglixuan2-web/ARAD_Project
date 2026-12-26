using UnityEngine;

public class ExitGate : MonoBehaviour
{
    [SerializeField] private Collider gateCollider;
    [SerializeField] private GameObject playerObject;

    [Header("Visual Feedback (Optional)")]
    [SerializeField] private Renderer gateRenderer;
    [SerializeField] private Color lockedColor = new Color(1f, 0.2f, 0.2f, 0.5f);
    [SerializeField] private Color unlockedColor = new Color(0.2f, 1f, 0.3f, 0.25f);
    [SerializeField] private bool hideVisualWhenUnlocked = false;

    private bool isUnlocked = false;

    private void OnEnable()
    {
        GameManager.OnAllErrorsTroubleshot += UnlockForPlayer;
    }

    private void OnDisable()
    {
        GameManager.OnAllErrorsTroubleshot -= UnlockForPlayer;
    }

    private void Start()
    {
        if (gateCollider == null)
        {
            gateCollider = GetComponent<Collider>();
        }

        if (playerObject == null)
        {
            playerObject = GameObject.FindWithTag("Player");
        }

        if (gateRenderer != null)
        {
            gateRenderer.material.color = lockedColor;
        }
    }

    private void UnlockForPlayer()
    {
        if (isUnlocked || gateCollider == null) return;
        isUnlocked = true;

        // Let the player pass while keeping the collider solid on the Wall layer for ghosts
        if (playerObject != null)
        {
            foreach (Collider col in playerObject.GetComponentsInChildren<Collider>())
            {
                Physics.IgnoreCollision(gateCollider, col, true);
            }
        }

        if (gateRenderer != null)
        {
            if (hideVisualWhenUnlocked)
            {
                gateRenderer.enabled = false;
            }
            else
            {
                gateRenderer.material.color = unlockedColor;
            }
        }
    }
}