using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public class TapPromptUI : MonoBehaviour
{
    [Header("Optional UI to Reveal After Spawn")]
    [SerializeField] private GameObject confirmPlacementButton;

    [Header("Pulse Effect")]
    [SerializeField] private float pulseSpeed = 2.5f;
    [SerializeField] private float minAlpha = 0.55f;

    private CanvasGroup canvasGroup;
    private bool levelHasSpawned = false;

    private void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        canvasGroup.blocksRaycasts = false;
        canvasGroup.interactable = false;

        if (confirmPlacementButton != null)
        {
            confirmPlacementButton.SetActive(false);
        }
    }

    private void Update()
    {
        if (levelHasSpawned) return;

        // Subtle fade pulse to draw attention to the prompt
        float t = (Mathf.Sin(Time.time * pulseSpeed) + 1f) * 0.5f;
        canvasGroup.alpha = Mathf.Lerp(minAlpha, 1f, t);

        // Hide as soon as the level prefab (containing the tagged Player) spawns
        if (GameObject.FindWithTag("Player") != null)
        {
            HidePrompt();
        }
    }

    public void HidePrompt()
    {
        levelHasSpawned = true;

        if (confirmPlacementButton != null)
        {
            confirmPlacementButton.SetActive(true);
        }

        gameObject.SetActive(false);
    }
}