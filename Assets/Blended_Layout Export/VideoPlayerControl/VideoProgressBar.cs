using DLearners.PopUp;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.Video;

public class VideoProgressBar : MonoBehaviour, IDragHandler, IPointerDownHandler
{
    private GameObject spawnedLoader;
    private double lastTime;
    private float bufferTimer;
    private const float BUFFER_WAIT_TIME = 2f;
    private bool reachedEnd;
    private bool errorOccured;
    private Camera uiCamera; // null for Screen Space Overlay
    
    [Header("References")] 
    [SerializeField] private VideoPlayer videoPlayer;
    [SerializeField] private Image progress;
    [SerializeField] private GameObject videoLoading;
    [SerializeField] private GameObject videoLoadingErrorPanel;
    
    public Button playButton;
    private Image playButtonIMG;
    [SerializeField] private Sprite[] playIcon;
    
    [Header("Setup Data")] 
    [SerializeField] bool isLoadingAnimNeeded;
    [SerializeField] private Sprite thumbnailSprit;
    [SerializeField] private string videoUrl;
    #region Unity Lifecycle
    private void Awake()
    {
        if (!videoPlayer || !progress)
        {
            Debug.LogError("VideoPlayer or Progress Image not assigned!");
            enabled = false;
            return;
        }

        videoPlayer.url = videoUrl;
        videoPlayer.playOnAwake = false;
        videoPlayer.isLooping = false;

        videoPlayer.loopPointReached += OnVideoFinished;
        videoPlayer.errorReceived += OnVideoError;
        videoPlayer.prepareCompleted += OnVideoPrepared;
        // UI Camera (NULL if Canvas = Screen Space Overlay)
        uiCamera = Camera.main;
        playButton.onClick.AddListener(TogglePlayPause);
        playButtonIMG = playButton.transform.GetComponent<Image>();
        playButton.gameObject.SetActive(false);
    }

    private void OnVideoPrepared(VideoPlayer vp)
    {
        vp.time = 0;
        vp.frame = 0;

        vp.Pause();
        vp.StepForward();

        playButtonIMG.sprite = playIcon[0];
    }

    private void OnEnable()
    {
        reachedEnd = false;
        errorOccured = false;
        bufferTimer = 0f;

        videoPlayer.Prepare();
        SpawnLoader();
    }

    private void Update()
    {
        UpdateProgress();
        HandleBuffering();
    }

    private void OnDisable()
    {
        DestroyLoader();
    }

    #endregion

    #region Video Events

    private void OnVideoFinished(VideoPlayer vp)
    {
        reachedEnd = true;

        playButtonIMG.sprite = playIcon[0];

        PopUpsManager.Instance.ShowPopup(
            NormalPopUpTypes.ScoringActivityCompletePopUp2);

        DestroyLoader();
    }

    private void OnVideoError(VideoPlayer vp, string error)
    {
        Debug.LogError($"Video Error: {error}");
        errorOccured = true;
        DestroyLoader();
        Instantiate(videoLoadingErrorPanel, transform);
    }

    #endregion

    #region Progress & Buffering

    private void UpdateProgress()
    {
        if (!videoPlayer.isPrepared || videoPlayer.length <= 0) return;

        progress.fillAmount = (float)(videoPlayer.time / videoPlayer.length);
    }

    private void HandleBuffering()
    {
        if (errorOccured || reachedEnd) return;

        if (!videoPlayer.isPrepared)
        {
            SpawnLoader();
            return;
        }

        if (videoPlayer.isPlaying)
        {
            if (Mathf.Abs((float)(videoPlayer.time - lastTime)) < 0.01f)
            {
                bufferTimer += Time.deltaTime;
                if (bufferTimer >= BUFFER_WAIT_TIME)
                    SpawnLoader();
            }
            else
            {
                bufferTimer = 0f;
                DestroyLoader();
            }

            lastTime = videoPlayer.time;
        }
        else
        {
            // SpawnLoader();
            bufferTimer = 0f;
        }
    }

    #endregion

    #region Seeking

    public void OnPointerDown(PointerEventData eventData)
    {
        Seek(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        Seek(eventData);
    }

    private void Seek(PointerEventData eventData)
    {
        if (errorOccured || !videoPlayer.isPrepared) return;
        
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle(
                progress.rectTransform,
                eventData.position,
                uiCamera,
                out Vector2 localPoint))
        {
            float pct = 0;
            if (spawnedLoader == null)
            {
                pct = Mathf.InverseLerp(
                    progress.rectTransform.rect.xMin,
                    progress.rectTransform.rect.xMax,
                    localPoint.x);
            }

            SeekToPercent(pct);
        }
    }

    private void SeekToPercent(float pct)
    {
        if (videoPlayer.length <= 0) return;

        double targetTime = videoPlayer.length * Mathf.Clamp01(pct);

        videoPlayer.time = targetTime;

        if (!videoPlayer.isPlaying)
        {
            videoPlayer.Play();
            playButtonIMG.sprite = playIcon[1];
        }

        SpawnLoader2();
    }

    #endregion

    #region Loader Helpers

    private void SpawnLoader()
    {
        if (spawnedLoader == null && videoLoading != null)
        {
            spawnedLoader = Instantiate(videoLoading, transform);

            if (thumbnailSprit != null)
            {
                Image img = spawnedLoader.GetComponent<Image>();
                img.sprite = thumbnailSprit;
                Color c = img.color;
                c.a = 1;
                img.color = c;
            }

            if (!isLoadingAnimNeeded)
            {
                spawnedLoader.transform.GetChild(0).gameObject.SetActive(false);
            }
        }
    }

    private void SpawnLoader2()
    {
        if (spawnedLoader == null && videoLoading != null)
        {
            spawnedLoader = Instantiate(videoLoading, transform);

            /* if (thumbnailSprit != null)
             {
                 Image img = spawnedLoader.GetComponent<Image>();
                 img.sprite = thumbnailSprit;
                 Color c = img.color;
                 c.a = 1;
                 img.color = c;
             }*/
        }
    }

    private void DestroyLoader()
    {
        if (spawnedLoader != null)
        {
            Destroy(spawnedLoader);
            playButton.gameObject.SetActive(true);
        }
    }

    #endregion

    public void TogglePlayPause()
    {
        if (!videoPlayer.isPrepared || errorOccured)
            return;
        if (videoPlayer.isPlaying)
        {
            videoPlayer.Pause();
            playButtonIMG.sprite = playIcon[0];
        }
        else
        {
            videoPlayer.Play();
            playButtonIMG.sprite = playIcon[1];
        }
    }
}