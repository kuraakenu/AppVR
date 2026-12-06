
using UnityEngine;
using System.Collections.Generic;

public class GazeTeleport : MonoBehaviour
{
    public Transform player;
    public Camera vrCamera;

    public float dwellTime = 2f;
    public float maxDistance = 100f;
    public float eyeHeight = 1.6f;

    public Color idleColor = Color.cyan;
    public Color chargingColor = Color.yellow;
    public Color readyColor = Color.green;

    public AudioSource teleportSound;

    public TeleportNode[] allPoints;
    public TeleportNode[] startingPoints;

    private TeleportNode currentTarget;
    private TeleportNode occupiedPoint;
    private Renderer markerRenderer;
    private float timer;

    private HashSet<TeleportNode> allowedPoints =
        new HashSet<TeleportNode>();

    void Start()
    {
        // Deteksi otomatis seluruh TeleportNode
        allPoints = FindObjectsByType<TeleportNode>(
            FindObjectsInactive.Include,
            FindObjectsSortMode.None
        );

        ShowPoints(startingPoints);
    }

    void Update()
    {
        if (Physics.Raycast(
            vrCamera.transform.position,
            vrCamera.transform.forward,
            out RaycastHit hit,
            maxDistance))
        {
            TeleportNode target =
                hit.collider.GetComponentInParent<TeleportNode>();

            // Hanya tujuan yang diizinkan
            if (target != null &&
                allowedPoints.Contains(target) &&
                target != occupiedPoint)
            {
                if (currentTarget != target)
                {
                    ResetTarget();

                    currentTarget = target;
                    markerRenderer =
                        hit.collider.GetComponent<Renderer>();
                }

                timer += Time.deltaTime;

                float progress =
                    Mathf.Clamp01(timer / dwellTime);

                Color color = progress < 0.5f
                    ? Color.Lerp(idleColor, chargingColor,
                        progress * 2f)
                    : Color.Lerp(chargingColor, readyColor,
                        (progress - 0.5f) * 2f);

                SetMarkerColor(color);

                if (timer >= dwellTime)
                {
                    Teleport(target);
                }

                return;
            }
        }

        ResetTarget();
    }

    void Teleport(TeleportNode target)
    {
        Transform landing =
            target.transform.Find("LandingPoint");

        Vector3 destination =
            (landing != null
                ? landing.position
                : target.transform.position)
            + Vector3.up * eyeHeight;

        player.position +=
            destination - vrCamera.transform.position;

        ResetTarget();

        occupiedPoint = target;

        ShowPoints(target.connectedPoints);

        if (teleportSound != null)
            teleportSound.Play();

        Debug.Log("Teleported to: " + target.name);
    }

    void ShowPoints(TeleportNode[] visiblePoints)
    {
        allowedPoints.Clear();

        if (visiblePoints != null)
        {
            foreach (TeleportNode point in visiblePoints)
            {
                if (point != null && point != occupiedPoint)
                {
                    allowedPoints.Add(point);
                }
            }
        }

        foreach (TeleportNode point in allPoints)
        {
            if (point != null)
            {
                point.gameObject.SetActive(
                    allowedPoints.Contains(point)
                );
            }
        }

        Debug.Log("Available destinations: " +
            allowedPoints.Count);
    }

    void SetMarkerColor(Color color)
    {
        if (markerRenderer != null)
            markerRenderer.material.color = color;
    }

    void ResetTarget()
    {
        SetMarkerColor(idleColor);

        currentTarget = null;
        markerRenderer = null;
        timer = 0f;
    }
}
