using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoadingScreen : MonoBehaviour
{
    public static LoadingScreen Instance;

    [SerializeField] private GameObject loadingPanel;
    [SerializeField] private Slider progressBar;
    private bool isLoading = false;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else {
            Destroy(gameObject);
        }
    }

    public void LoadScene(string sceneName, System.Action onComplete = null)
    {
        if (isLoading) return;
        isLoading = true;

        StopAllCoroutines();

        loadingPanel.SetActive(false);
        loadingPanel.SetActive(true);

        StartCoroutine(LoadSceneAsync(sceneName,onComplete));
        isLoading = false;
    }

    private IEnumerator LoadSceneAsync(string sceneName,Action onComplete) {

        loadingPanel.SetActive(true);
        progressBar.value = 0f;

        float startTime = Time.time;
        float minDisplayTime = 0.8f;
        float targetProgress = 0f;

        AsyncOperation operation = SceneManager.LoadSceneAsync(sceneName);
        operation.allowSceneActivation = false;

        while (targetProgress < 0.9f)
        {
            targetProgress += Time.deltaTime * 1.5f;  // ËÙ¶È¿ØÖÆ
            if (targetProgress > 0.9f) targetProgress = 0.9f;
            progressBar.value = targetProgress;

            yield return null;
        }

        progressBar.value = 1f;

        float elapsed = Time.time - startTime;
        if (elapsed < minDisplayTime)
        {
            yield return new WaitForSeconds(minDisplayTime - elapsed);
        }

        operation.allowSceneActivation = true;

        while (!operation.isDone) { yield return null; }

        loadingPanel.SetActive(false);

        onComplete?.Invoke();
    }
}
