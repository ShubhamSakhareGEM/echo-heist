using UnityEngine;

public class SecurityNetwork : MonoBehaviour
{
    public static SecurityNetwork Instance { get; private set; }

    public bool HasSharedPlayerLocation { get; private set; }

    public Vector2 SharedPlayerLocation { get; private set; }

    public GuardAI LastReportingGuard { get; private set; }

    [SerializeField]
    private float broadcastInterval = 0.25f;

    private float lastBroadcastTime = -999f;

    private void Awake()
    {
        if (Instance != null &&
            Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    public void ReportPlayerSeen(
        Vector2 playerPosition,
        GuardAI reportingGuard)
    {
        SharedPlayerLocation =
            playerPosition;

        LastReportingGuard =
            reportingGuard;

        HasSharedPlayerLocation = true;

        // Do not notify every single frame.
        if (Time.time <
            lastBroadcastTime + broadcastInterval)
        {
            return;
        }

        lastBroadcastTime =
            Time.time;

        GuardAI[] guards =
            FindObjectsByType<GuardAI>(
                FindObjectsSortMode.None
            );

        foreach (GuardAI guard in guards)
        {
            if (guard == null)
                continue;

            // The reporting guard already knows
            // where the player is.
            if (guard == reportingGuard)
                continue;

            guard.ReceiveSharedAlert(
                playerPosition
            );
        }

        Debug.Log(
            "SECURITY NETWORK: " +
            reportingGuard.name +
            " reported player at " +
            playerPosition
        );
    }
}