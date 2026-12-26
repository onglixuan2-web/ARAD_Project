using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GhostController : MonoBehaviour
{
    public enum GhostPersonality { Chaser, Ambusher, Random, Clyde }

    [Header("Behaviour")]
    [SerializeField] private GhostPersonality personality = GhostPersonality.Chaser;
    [SerializeField] private Transform player;
    [SerializeField] private LayerMask wallLayer;
    [SerializeField] private bool requirePowerModeToCatch = true;
    [SerializeField] private bool permanentlyDefeatOnCatch = true;

    [Header("Ghost Room Exit")]
    [SerializeField] private Transform ghostHouseExit;
    [SerializeField] private float exitReleaseDelay = 0f;

    [Header("Personality Tuning (Local Maze Units)")]
    [SerializeField] private float ambushLeadDistance = 4f;
    [SerializeField] private Transform scatterCorner;
    [SerializeField] private float clydeRetreatDistance = 8f;

    [Header("Movement (Local Maze Units)")]
    [SerializeField] private float normalSpeed = 2.5f;
    [SerializeField] private float frightenedSpeed = 1.5f;
    [SerializeField] private float castRadius = 0.25f;
    [SerializeField] private float wallCheckDistance = 0.6f;
    [SerializeField] private float catchDistance = 0.65f;
    [SerializeField] private float respawnDelay = 3f;

    [Header("Visuals")]
    [SerializeField] private Renderer ghostRenderer;
    [SerializeField] private bool autoColorByPersonality = true;
    [SerializeField] private Color normalColor = Color.red;
    [SerializeField] private Color frightenedColor = Color.blue;

    private static readonly Vector3[] LocalDirections =
    {
        Vector3.forward, Vector3.back, Vector3.left, Vector3.right
    };

    private Vector3 startLocalPos;
    private Vector3 currentLocalDir = Vector3.forward;
    private Collider ghostCollider;
    private Collider lastNode;
    private bool isFrightened = false;
    private bool isRespawning = false;
    private bool isDefeated = false;
    private bool hasExitedHouse = false;
    private float releaseTimer = 0f;

    private void OnEnable()
    {
        GameManager.OnPowerModeChanged += HandlePowerModeChanged;
    }

    private void OnDisable()
    {
        GameManager.OnPowerModeChanged -= HandlePowerModeChanged;
    }

    private void Start()
    {
        startLocalPos = transform.localPosition;
        ghostCollider = GetComponent<Collider>();
        hasExitedHouse = (ghostHouseExit == null);

        if (ghostRenderer == null)
        {
            ghostRenderer = GetComponentInChildren<Renderer>();
        }

        if (player == null)
        {
            GameObject playerObj = GameObject.FindWithTag("Player");
            if (playerObj != null) player = playerObj.transform;
        }

        if (autoColorByPersonality)
        {
            normalColor = GetPersonalityColor();
        }

        // Sync if Power Mode was already active when this ghost initialized
        isFrightened = GameManager.Instance != null && GameManager.Instance.IsPowerModeActive;
        SetColor(isFrightened ? frightenedColor : normalColor);

        if (hasExitedHouse)
        {
            ChooseNextDirection(allowReverse: true);
        }
    }

    private void Update()
    {
        if (GameManager.Instance != null && !GameManager.Instance.IsGameActive) return;
        if (isRespawning || isDefeated || transform.parent == null) return;

        CheckPlayerProximity();
        if (isRespawning || isDefeated) return;

        float speed = isFrightened ? frightenedSpeed : normalSpeed;

        // Phase 1: Walk straight out of the ghost room to the exit waypoint
        if (!hasExitedHouse)
        {
            releaseTimer += Time.deltaTime;
            if (releaseTimer < exitReleaseDelay) return;

            Vector3 exitLocal = transform.parent.InverseTransformPoint(ghostHouseExit.position);
            exitLocal.y = transform.localPosition.y;

            Vector3 toExit = exitLocal - transform.localPosition;
            if (toExit.sqrMagnitude > 0.001f)
            {
                transform.localRotation = Quaternion.LookRotation(toExit.normalized);
            }

            transform.localPosition = Vector3.MoveTowards(
                transform.localPosition,
                exitLocal,
                speed * Time.deltaTime
            );

            if (Vector3.Distance(transform.localPosition, exitLocal) <= 0.05f)
            {
                transform.localPosition = exitLocal;
                hasExitedHouse = true;
                lastNode = null;
                ChooseNextDirection(allowReverse: true);
            }
            return;
        }

        // Phase 2: Standard maze navigation
        if (IsDirectionBlocked(currentLocalDir))
        {
            lastNode = null;
            ChooseNextDirection(allowReverse: true);
        }

        if (!IsDirectionBlocked(currentLocalDir))
        {
            transform.localPosition += currentLocalDir * (speed * Time.deltaTime);
        }

        if (currentLocalDir != Vector3.zero)
        {
            transform.localRotation = Quaternion.LookRotation(currentLocalDir);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (GameManager.Instance != null && !GameManager.Instance.IsGameActive) return;
        if (isRespawning || isDefeated) return;

        if (hasExitedHouse && other.CompareTag("MazeNode") && other != lastNode && transform.parent != null)
        {
            lastNode = other;

            Vector3 nodeLocal = transform.parent.InverseTransformPoint(other.transform.position);
            transform.localPosition = new Vector3(nodeLocal.x, transform.localPosition.y, nodeLocal.z);

            ChooseNextDirection(allowReverse: false);
        }
        else if (IsPlayerCollider(other))
        {
            HandlePlayerContact();
        }
    }

    // Fallback in case either collider does not have "Is Trigger" checked
    private void OnCollisionEnter(Collision collision)
    {
        if (GameManager.Instance != null && !GameManager.Instance.IsGameActive) return;
        if (isRespawning || isDefeated) return;

        if (IsPlayerCollider(collision.collider))
        {
            HandlePlayerContact();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other == lastNode)
        {
            lastNode = null;
        }
    }

    private void CheckPlayerProximity()
    {
        if (player == null) return;

        Vector3 playerLocal = transform.parent.InverseTransformPoint(player.position);
        Vector3 diff = playerLocal - transform.localPosition;
        diff.y = 0f;

        if (diff.sqrMagnitude <= catchDistance * catchDistance)
        {
            HandlePlayerContact();
        }
    }

    private bool IsPlayerCollider(Collider other)
    {
        if (other.CompareTag("Player")) return true;
        if (other.transform.parent != null && other.transform.parent.CompareTag("Player")) return true;
        return player != null && (other.transform == player || other.transform.IsChildOf(player));
    }

    private void HandlePlayerContact()
    {
        if (isDefeated) return;
        isDefeated = true;

        GameManager.Instance?.AddGhostEatenScore();
        Destroy(gameObject);
    }

    private void HandlePowerModeChanged(bool active)
    {
        if (GameManager.Instance != null && !GameManager.Instance.IsGameActive) return;
        if (isRespawning || isDefeated) return;

        isFrightened = active;
        SetColor(active ? frightenedColor : normalColor);

        if (hasExitedHouse && active && !IsDirectionBlocked(-currentLocalDir))
        {
            currentLocalDir = -currentLocalDir;
            lastNode = null;
        }
    }

    private void ChooseNextDirection(bool allowReverse)
    {
        List<Vector3> validDirs = new List<Vector3>();

        foreach (Vector3 dir in LocalDirections)
        {
            if (!allowReverse && dir == -currentLocalDir) continue;
            if (!IsDirectionBlocked(dir))
            {
                validDirs.Add(dir);
            }
        }

        if (validDirs.Count == 0 && !IsDirectionBlocked(-currentLocalDir))
        {
            currentLocalDir = -currentLocalDir;
            return;
        }

        if (validDirs.Count == 0) return;

        if (isFrightened || personality == GhostPersonality.Random || player == null)
        {
            currentLocalDir = validDirs[Random.Range(0, validDirs.Count)];
            return;
        }

        Vector3 targetLocalPos = GetTargetLocalPosition();

        Vector3 bestDir = validDirs[0];
        float shortestSqrDist = float.MaxValue;

        foreach (Vector3 dir in validDirs)
        {
            Vector3 candidate = transform.localPosition + dir;
            Vector3 diff = targetLocalPos - candidate;
            diff.y = 0f;

            if (diff.sqrMagnitude < shortestSqrDist)
            {
                shortestSqrDist = diff.sqrMagnitude;
                bestDir = dir;
            }
        }

        currentLocalDir = bestDir;
    }

    private Vector3 GetTargetLocalPosition()
    {
        Vector3 playerLocalPos = transform.parent.InverseTransformPoint(player.position);

        switch (personality)
        {
            case GhostPersonality.Ambusher:
                Vector3 playerLocalForward = transform.parent.InverseTransformDirection(player.forward);
                return playerLocalPos + playerLocalForward * ambushLeadDistance;

            case GhostPersonality.Clyde:
                Vector3 toPlayer = playerLocalPos - transform.localPosition;
                toPlayer.y = 0f;

                if (toPlayer.magnitude < clydeRetreatDistance)
                {
                    return scatterCorner != null
                        ? transform.parent.InverseTransformPoint(scatterCorner.position)
                        : startLocalPos;
                }
                return playerLocalPos;

            case GhostPersonality.Chaser:
            default:
                return playerLocalPos;
        }
    }

    private bool IsDirectionBlocked(Vector3 localDir)
    {
        if (transform.parent == null) return false;

        Vector3 worldDir = transform.parent.TransformDirection(localDir).normalized;
        float worldScale = transform.parent.lossyScale.x;

        return Physics.SphereCast(
            transform.position,
            castRadius * worldScale,
            worldDir,
            out _,
            wallCheckDistance * worldScale,
            wallLayer,
            QueryTriggerInteraction.Ignore
        );
    }

    private IEnumerator RespawnRoutine()
    {
        isRespawning = true;
        isFrightened = false;
        if (ghostRenderer != null) ghostRenderer.enabled = false;
        if (ghostCollider != null) ghostCollider.enabled = false;

        transform.localPosition = startLocalPos;
        lastNode = null;
        hasExitedHouse = (ghostHouseExit == null);
        releaseTimer = 0f;

        yield return new WaitForSeconds(respawnDelay);

        SetColor(normalColor);
        if (ghostRenderer != null) ghostRenderer.enabled = true;
        if (ghostCollider != null) ghostCollider.enabled = true;
        isRespawning = false;

        if (hasExitedHouse)
        {
            ChooseNextDirection(allowReverse: true);
        }
    }

    private Color GetPersonalityColor()
    {
        switch (personality)
        {
            case GhostPersonality.Chaser: return Color.red;                   // Blinky
            case GhostPersonality.Random: return Color.cyan;                  // Inky
            case GhostPersonality.Ambusher: return new Color(1f, 0.45f, 0.75f); // Pinky
            case GhostPersonality.Clyde: return Color.yellow;                // Clyde
            default: return Color.white;
        }
    }

    private void SetColor(Color color)
    {
        if (ghostRenderer != null)
        {
            ghostRenderer.material.color = color;
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (transform.parent == null) return;

        float parentWorldScale = transform.parent.lossyScale.x;

        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(
            transform.position + transform.parent.TransformDirection(currentLocalDir).normalized * (wallCheckDistance * parentWorldScale),
            castRadius * parentWorldScale
        );

        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, catchDistance * parentWorldScale);

        if (ghostHouseExit != null)
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawLine(transform.position, ghostHouseExit.position);
        }

        if (personality == GhostPersonality.Clyde)
        {
            Gizmos.color = new Color(1f, 0.5f, 0f);
            Gizmos.DrawWireSphere(transform.position, clydeRetreatDistance * parentWorldScale);
        }
    }
}