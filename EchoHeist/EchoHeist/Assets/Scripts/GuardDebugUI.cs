using TMPro;
using UnityEngine;

public class GuardDebugUI : MonoBehaviour
{
    [SerializeField] private TMP_Text debugText;

    // This guard is used only for the text debug display.
    [SerializeField] private GuardAI guardAI;

    // This vision component is used only for the text debug display.
    [SerializeField] private GuardVision guardVision;

    // Shared marker updated directly by GuardAI.
    [SerializeField] private GameObject lastKnownMarker;

    private bool debugVisible = true;

    private void Start()
    {
        UpdateVisibility();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            debugVisible = !debugVisible;
            UpdateVisibility();
        }

        if (!debugVisible)
            return;

        UpdateDebugText();
    }

    private void UpdateDebugText()
    {
        if (guardAI == null ||
            guardVision == null ||
            debugText == null)
        {
            return;
        }

        string visible =
            guardVision.CanSeePlayer
                ? "YES"
                : "NO";

        string lastSeen =
            guardAI.HasSeenPlayer
                ? guardAI.LastKnownPlayerPosition.ToString("F1")
                : "None";

        string pathStatus =
            guardAI.HasActivePath
                ? "ACTIVE"
                : "DIRECT";

        debugText.text =
            "AI DEBUG\n" +
            "State: " + guardAI.CurrentStateName + "\n" +
            "Player Visible: " + visible + "\n" +
            "Last Seen: " + lastSeen + "\n" +
            "Navigation: " + pathStatus + "\n" +
            "Path Nodes Left: " +
            guardAI.RemainingPathNodes;
    }

    private void UpdateVisibility()
    {
        if (debugText != null)
        {
            debugText.gameObject.SetActive(
                debugVisible
            );
        }

        // We intentionally do NOT change the marker here.
        //
        // GuardAI controls the shared LastKnownMarker so
        // Guard 1 and Guard 2 can both update it.
    }
}