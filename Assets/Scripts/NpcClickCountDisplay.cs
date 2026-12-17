using TMPro;
using UnityEngine;

[RequireComponent(typeof(TMP_Text))]
public sealed class NpcClickCountDisplay : MonoBehaviour
{
    private TMP_Text label;

    private void Awake()
    {
        label = GetComponent<TMP_Text>();
    }

    private void OnEnable()
    {
        NpcClickCounter.TotalClicksChanged += UpdateCount;
        label.text = $"Total NPC clicks: {NpcClickCounter.TotalClicks}";
    }

    private void OnDisable()
    {
        NpcClickCounter.TotalClicksChanged -= UpdateCount;
    }

    private void UpdateCount(NpcClickCounter clickedNpc, int totalClicks)
    {
        if (clickedNpc == null)
        {
            label.text = $"Total NPC clicks: {totalClicks}";
            return;
        }

        label.text =
            $"Total NPC clicks: {totalClicks} | {clickedNpc.name}: " +
            $"{clickedNpc.ClickCount}/{clickedNpc.ClicksToDestroy}";
    }
}
