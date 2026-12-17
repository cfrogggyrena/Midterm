using System.Diagnostics;
using System.Collections.Generic;
using System.Collections;
using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement;

public class MenuManager : MonoBehaviour
{
    // public TMP_Text totalScoreText;
    // public TMP_Text bestRunText;
    // public TMP_Text gamesPlayedText;
    public TMP_Text npcClickCountText;
    public TMP_Text npcWatchCountText;

    private void OnEnable()
    {
        NpcClickCounter.TotalClicksChanged += UpdateNpcClickCount;
        PatrolWatchStats.CountChanged += UpdateNpcWatchCount;
        UpdateNpcClickCount(NpcClickCounter.TotalClicks);
        UpdateNpcWatchCount(PatrolWatchStats.TotalWatches);
    }

    private void OnDisable()
    {
        NpcClickCounter.TotalClicksChanged -= UpdateNpcClickCount;
        PatrolWatchStats.CountChanged -= UpdateNpcWatchCount;
    }

    public void goToGame()
    {

        FindAnyObjectByType<LoadingManager>().LoadScene("GameScene");

    }

    public void goToSettings()
    {

        FindAnyObjectByType<LoadingManager>().LoadScene("SettingScene");

    }





    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // totalScoreText.text = "Total Score: " +
        //     PlayerPrefs.GetInt("TotalScore", 0);

        // bestRunText.text = "Best Run: " +
        //     PlayerPrefs.GetInt("BestRun", 0);

        // gamesPlayedText.text = "Games Played: " +
        //     PlayerPrefs.GetInt("GamesPlayed", 0);

        UpdateNpcClickCount(NpcClickCounter.TotalClicks);
        UpdateNpcWatchCount(PatrolWatchStats.TotalWatches);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void UpdateNpcClickCount(int totalClicks)
    {
        if (npcClickCountText != null)
        {
            npcClickCountText.text =
                $"NPC clicks: {totalClicks}\n" +
                $"NPC encounters: {PatrolWatchStats.TotalWatches}";
        }
    }

    private void UpdateNpcClickCount(NpcClickCounter clickedNpc, int totalClicks)
    {
        UpdateNpcClickCount(totalClicks);
    }

    private void UpdateNpcWatchCount(int totalWatches)
    {
        if (npcWatchCountText != null)
        {
            npcWatchCountText.text = $"NPC encounters: {totalWatches}";
        }
        else
        {
            UpdateNpcClickCount(NpcClickCounter.TotalClicks);
        }
    }
}
