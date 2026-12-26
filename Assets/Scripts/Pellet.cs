using UnityEngine;

public class Pellet : MonoBehaviour
{
    [SerializeField] private bool isPowerPellet = false;
    [SerializeField] private int normalPoints = 10;
    [SerializeField] private int powerPoints = 50;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.AddScore(isPowerPellet ? powerPoints : normalPoints);

            if (isPowerPellet)
            {
                GameManager.Instance.ActivatePowerMode();
            }
        }

        gameObject.SetActive(false);
    }
}