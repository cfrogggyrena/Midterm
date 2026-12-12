using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using TMPro;
using System;
using System.Threading;

public class LoadingManager : MonoBehaviour
{
    //var for canvas loading
    public Canvas loadingCanvas;
    public TMP_Text loadingText;

    //private var for the instance
    private static LoadingManager instance;

    //startup flag
    private bool startupComplete = false;


    private void Start()
    {
        //only run once when HomeScene is loaded
        if (!startupComplete)
        {
            startupComplete = true;

            loadingCanvas.enabled = true;

            StartCoroutine(HideStartupLoading());
        }
    }


    void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;

        DontDestroyOnLoad(gameObject);

        loadingCanvas.enabled = false; //invisble
    }

    public void LoadScene(string sceneName)
    {
        StartCoroutine(LoadSceneAsync(sceneName)); //call coroutine
    }

    //coroutine to show loading panel for 10s
    private IEnumerator HideStartupLoading()
    {
        yield return null; // Let Unity render one frame

        const float duration = 10f;
        float elapsed = 0f;
        loadingText.text = "0%";

        while (elapsed < duration)
        {
            int progress = Mathf.RoundToInt(Mathf.Clamp01(elapsed / duration) * 100f);
            loadingText.text = $"{progress}%";
            yield return null;
            elapsed += Time.deltaTime;
        }

        loadingText.text = "100%";
        yield return null;
        loadingCanvas.enabled = false;
    }

    //coroutine to load next scene
    IEnumerator LoadSceneAsync(string sceneName)
    {
        loadingCanvas.enabled = true;
        loadingText.text = "0%";

        yield return new WaitForSeconds(1f); // let Unity render the loading UI, or else it will pop-up and leave immediately lol

        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);

        while (!operation.isDone)
        {
            int progress = Mathf.RoundToInt(Mathf.Clamp01(operation.progress / 0.9f) * 100f);
            loadingText.text = $"{progress}%";
            yield return null;
        }

        loadingText.text = "100%";
        loadingCanvas.enabled = false;
    }

    void Update()
    {

    }
}