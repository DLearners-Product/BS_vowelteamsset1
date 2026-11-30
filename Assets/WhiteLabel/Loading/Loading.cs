using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityEngine.Video;

namespace DLearners.WhiteLabe
{
    public class Loading : MonoBehaviour
    {
        [SerializeField] private string sceneName;
        [SerializeField] private VideoPlayer videoPlayer;
        [SerializeField] private Button button;
        [SerializeField] private GameObject buttonBG;
        [SerializeField] private string videoUrl;

        private bool hasFailed = false;

        private void Awake()
        {
            videoPlayer.loopPointReached += OnVideoFinished;
            videoPlayer.errorReceived += OnVideoError;
            buttonBG.SetActive(true);
            // Play ONLY on button click
            button.onClick.AddListener(OnPlayButtonClicked);
        }

        private void OnPlayButtonClicked()
        {
            buttonBG.SetActive(false);
            PlayVideoFromURL(videoUrl);
        }

        public void PlayVideoFromURL(string url)
        {
            hasFailed = false;

            videoPlayer.source = VideoSource.Url;
            videoPlayer.url = url;

            videoPlayer.prepareCompleted += OnVideoPrepared;
            videoPlayer.Prepare();
        }

        private void OnVideoPrepared(VideoPlayer vp)
        {
            videoPlayer.prepareCompleted -= OnVideoPrepared;

            if (!hasFailed)
            {
                videoPlayer.Play(); // <-- starts after button click
            }
        }

        private void OnVideoFinished(VideoPlayer vp)
        {
            LoadNextScene();
        }

        private void OnVideoError(VideoPlayer vp, string errorMessage)
        {
            Debug.LogError($"VideoPlayer Error: {errorMessage}");
            hasFailed = true;
            videoPlayer.Stop();
            LoadNextScene();
        }

        private void LoadNextScene()
        {
            videoPlayer.loopPointReached -= OnVideoFinished;
            videoPlayer.errorReceived -= OnVideoError;

            SceneManager.LoadScene(sceneName);
        }

        private void OnDestroy()
        {
            videoPlayer.loopPointReached -= OnVideoFinished;
            videoPlayer.prepareCompleted -= OnVideoPrepared;
            videoPlayer.errorReceived -= OnVideoError;
        }
    }
}