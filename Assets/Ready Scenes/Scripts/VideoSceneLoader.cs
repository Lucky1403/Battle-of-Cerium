using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Video;

public class VideoSceneLoader : MonoBehaviour
{
    public VideoPlayer videoPlayer; // Reference to the VideoPlayer component
    public string nextSceneName; // Name of the next scene to load
    public float delayAfterVideo = 2f; // Delay in seconds after video ends

    void Start()
    {
        if (videoPlayer == null)
        {
            videoPlayer = GetComponent<VideoPlayer>();
        }

        // Subscribe to the video end event
        videoPlayer.loopPointReached += OnVideoEnd;
    }

    void OnVideoEnd(VideoPlayer vp)
    {
        // Start coroutine to load the next scene after a delay
        StartCoroutine(LoadNextSceneAfterDelay());
    }

    System.Collections.IEnumerator LoadNextSceneAfterDelay()
    {
        // Wait for the specified delay
        yield return new WaitForSeconds(delayAfterVideo);
        // Load the next scene
        SceneManager.LoadScene(nextSceneName);
    }
}
