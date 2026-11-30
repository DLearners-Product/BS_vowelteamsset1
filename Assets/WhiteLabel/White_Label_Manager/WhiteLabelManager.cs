using DLearners.PopUp;
using System;
using System.Collections;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.SceneManagement;

namespace DLearners.WhiteLabe
{
    public class WhiteLabelManager : MonoBehaviour
    {
        public bool turnOnInstructionAtStart;
        [SerializeField] private NavigationModeType navigationModeType;
        public NavigationModeType NavigationModeType
        {
            get { return navigationModeType; }
            private set { navigationModeType = value; }
        }

        #region All URLS

        private ServerEnvironment serverEnvironment;
        private string launchId;
        private string POST_COMPLETION_URL_LIVE
        {
            get
            {
                return $"https://api.caprics.app/api/games/{LaunchConfig.gameId}/{LaunchConfig.slideId}/completed";
            }
        }
        private string POST_COMPLETION_URL_STAGING
        {
            get
            {
                return $"https://staging-api.caprics.app/api/games/{LaunchConfig.gameId}/{LaunchConfig.slideId}/completed";
            }
        }
        private string POST_COMPLETION_URL_UAT
        {
            get
            {
                return $"https://api-uat.caprics.app/api/games/{LaunchConfig.gameId}/{LaunchConfig.slideId}/completed";
            }
        }

        private string POST_CLOSE_URL_LIVE
        {
            get
            {
                return $"https://api.caprics.app/api/games/{LaunchConfig.gameId}/{LaunchConfig.slideId}/closed";
            }
        }
        private string POST_CLOSE_URL_STAGING
        {
            get
            {
                return $"https://staging-api.caprics.app/api/games/{LaunchConfig.gameId}/{LaunchConfig.slideId}/closed";
            }
        }
        private string POST_CLOSE_URL_UAT
        {
            get
            {
                return $"https://api-uat.caprics.app/api/games/{LaunchConfig.gameId}/{LaunchConfig.slideId}/closed";
            }
        }

        private string GetBaseUrl()
        {
            switch (serverEnvironment)
            {
                case ServerEnvironment.Staging:
                    return "https://staging-api.caprics.app";
                case ServerEnvironment.UAT:
                    return "https://api-uat.caprics.app";
                case ServerEnvironment.Production:
                    return "https://api.caprics.app";
                default:
                    return "";
            }
        }
        #endregion

        #region Instance and Awake
        public static WhiteLabelManager Instance;
        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            DontDestroyOnLoad(this.gameObject);
            SetEnvironmentFromUrl();
            isInstructionDone = false;
        }
        private void SetEnvironmentFromUrl()
        {
#if DEVELOPMENT_BUILD
            Debug.LogError("Environment set to_Start: " + serverEnvironment);
#endif
#if UNITY_WEBGL
            if (string.IsNullOrEmpty(Application.absoluteURL))
            {
#if DEVELOPMENT_BUILD
                Debug.LogError("absoluteURL is empty, defaulting to Production");
#endif
                serverEnvironment = ServerEnvironment.Staging;
                return;
            }

            string host = new System.Uri(Application.absoluteURL).Host.ToLowerInvariant();
#if DEVELOPMENT_BUILD
            Debug.LogError("Detected host: " + host);
#endif
            if (host.Contains("caprics.app") && !host.Contains("staging") && !host.Contains("uat"))
                serverEnvironment = ServerEnvironment.Production;
            else if (host.Contains("caprics.app") && host.Contains("uat"))
                serverEnvironment = ServerEnvironment.UAT;
            else
                serverEnvironment = ServerEnvironment.Staging;


#elif UNITY_EDITOR
                // Editor / non-WebGL
                serverEnvironment = ServerEnvironment.Staging;
#endif
#if DEVELOPMENT_BUILD
            Debug.LogError("Environment set to_End: " + serverEnvironment);
            Debug.LogError("Application absoluteURL(END): " + host);
#endif

        }

        private void Start()
        {
            Init();
            //Debug.LogError("Application absoluteURL(INIT): " + new System.Uri(Application.absoluteURL).Host);
        }
        #endregion


        [HideInInspector] public int currentSlideID;
        [HideInInspector] public int totalSlides;


        [Header("For Testing")]
        [SerializeField] private bool isTesting;
        [SerializeField] private int slideIDTesting;
        [SerializeField] private bool isTestingJSON;
        [SerializeField] private string JSON;

        [Header("Instruction Data")]
        [SerializeField] private string sceanName;
        [SerializeField] private InstructionPopUpDataSO instructionPopUpDataSO;
        [HideInInspector] public bool isInstructionDone;
        private LaunchConfig launchConfig;
        public LaunchConfig LaunchConfig
        {
            get => launchConfig;
            private set => launchConfig = value;
        }

        public bool GetIsInstructionButtonNeeded()
        {
            return instructionPopUpDataSO.GetisInstructionButtonNeeded(currentSlideID);
        }
        private void Init()
        {
            totalSlides = instructionPopUpDataSO.GetTotalSlides();
#if DEVELOPMENT_BUILD
            Debug.LogError("Init");
#endif
            if (!isTestingJSON)
            {
                bool success = false;
                //StartCoroutine(GetLaunchData((success, launchConfig) =>
                StartCoroutine(GetLaunchConfig((success, launchConfig) =>
                {
                    if (success)
                    {
                        SceneManager.LoadScene(sceanName);
                    }
                    else
                    {
                        //retry
                    }
                }));
            }
            else
            {
                LaunchConfig _launchConfig = JsonUtility.FromJson<LaunchConfig>(JSON);
                launchConfig = _launchConfig;
#if DEVELOPMENT_BUILD
                Debug.LogError($"config.studentID : config.gameId : config.slideId : config.slideId : config.serverType");
#endif
                SceneManager.LoadScene(sceanName);
            }
        }

        public int SlideID()
        {
            isInstructionDone = false;
            switch (navigationModeType)
            {
                case NavigationModeType.PanelNavigationMode:

                    break;
                case NavigationModeType.IndexNavigation:
                    currentSlideID = GetSlideID();
                    break;
                default:
                    break;
            }


            if (turnOnInstructionAtStart)
            {
                CallInstructuinsPopUP();
            }

            return currentSlideID;
        }
        private int GetSlideID()
        {
            int temp = 0;
            if (isTesting)
            {
                if (TestingManager.Instance != null)
                {
                    temp = int.Parse(TestingManager.Instance.enterSlideNumberis ?? "0");
                }
                else
                {
                    temp = slideIDTesting;
                }
            }
            else
            {
                if (TestingManager.Instance != null)
                {
                    temp = int.Parse(TestingManager.Instance.enterSlideNumberis ?? "0");
                }
                else
                {
                    Debug.LogError(LaunchConfig.slideId);
                    temp = int.Parse(LaunchConfig.slideId ?? "0");
                }
            }
            return temp;
        }
        public void CallInstructuinsPopUP()
        {
            isInstructionDone = false;
            PopUpsManager.Instance.ShowPopup(NormalPopUpTypes.InstructionPopUp);
            PopUpsManager.Instance.GetPopup<InstructionPopUp>().InstructionPopUpInit(instructionPopUpDataSO.GetInstructionPopUpText(currentSlideID), instructionPopUpDataSO.GetInstructionPopUpAudio(currentSlideID), () => isInstructionDone = true);
        }
        private void OnApplicationClose()
        {
#if UNITY_WEBGL && !UNITY_EDITOR
    Application.ExternalEval("window.close();");
Application.ExternalEval("window.open('', '_self').close();");
Application.ExternalEval("navigator.app.exitApp?navigator.app.exitApp():'';");
#endif
        }

        #region EndPoints
        #region StartJson    
        IEnumerator GetLaunchConfig(Action<bool, LaunchConfig> callback)
        {
#if UNITY_EDITOR
            launchId = "LCH_mkmfn1d33Z0FAT";//for testing this should be out
#elif UNITY_WEBGL
    launchId = Application.absoluteURL.Split("launchId=")[1];//for testing this should be Commented.
#endif
#if DEVELOPMENT_BUILD
            Debug.LogError("LaunchId: " + launchId);
#endif
            string url = GetBaseUrl() + "/api/games/launch-config/" + launchId;//for testing this should be Commented.
                                                                               // string url = "https://staging-api.caprics.app/api/games/launch-config/" + launchId;//

            using (UnityWebRequest request = UnityWebRequest.Get(url))
            {
                yield return request.SendWebRequest();

                if (request.result != UnityWebRequest.Result.Success)
                {
#if DEVELOPMENT_BUILD
                    Debug.LogError("Fetch failed: " + request.error + " | URL: " + url);
#endif
                    callback?.Invoke(false, null);
                }
                else
                {
                    Debug.Log("LaunchConfig RAW JSON:\n" + request.downloadHandler.text);

                    LaunchConfigResponse response = JsonUtility.FromJson<LaunchConfigResponse>(request.downloadHandler.text);

                    if (response == null || response.data == null)
                    {
#if DEVELOPMENT_BUILD
                        Debug.LogError("LaunchConfig parsing FAILED");
#endif
                        callback?.Invoke(false, null);
                        yield break;
                    }
                    LaunchConfig = response.data;
                    Debug.LogError(LaunchConfig.slideId);
                    callback?.Invoke(true, response.data);
                }
            }
        }
        #endregion
        #region SendCompletion
        public void SendCompletion()
        {
            StartCoroutine(PostCompletion(LaunchConfig, DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ")));
        }

        private IEnumerator PostCompletion(LaunchConfig _launchConfig, string duration)
        {
            // Create the data object
            CompletionData data = new CompletionData
            {
                studentId = _launchConfig.studentID,
                completedAt = duration,  // Use the fixed date as specified
            };

            // Serialize to JSON
            string json = JsonUtility.ToJson(data);
            byte[] bodyRaw = Encoding.UTF8.GetBytes(json);

            // Build the URL by replacing {gameId}
            string url = "";

            switch (serverEnvironment)
            {
                case ServerEnvironment.Staging:
                    url = POST_COMPLETION_URL_STAGING;
                    break;
                case ServerEnvironment.UAT:
                    url = POST_COMPLETION_URL_UAT;
                    break;
                case ServerEnvironment.Production:
                    url = POST_COMPLETION_URL_LIVE;
                    break;
                default:
                    Debug.LogError("serverType is not Properly given");
                    break;
            }
            Debug.Log(url + "  " + json);
            // Create the request
            using (UnityWebRequest request = new UnityWebRequest(url, "POST"))
            {
                request.uploadHandler = new UploadHandlerRaw(bodyRaw);
                request.downloadHandler = new DownloadHandlerBuffer();
                request.SetRequestHeader("Content-Type", "application/json");
                // Send the request
                yield return request.SendWebRequest();

                if (request.result == UnityWebRequest.Result.Success)
                {
                    Debug.Log("Completion sent successfully: " + request.downloadHandler.text);
                }
                else
                {
                    Debug.LogError("Error sending completion: " + request.error + " Response: " + request.downloadHandler.text);
                }
            }
        }
        #endregion
        #region SendClose
        public void SendClose()
        {
            StartCoroutine(PostClose(LaunchConfig, DateTime.UtcNow.ToString("yyyy-MM-ddTHH:mm:ssZ")));
        }

        private IEnumerator PostClose(LaunchConfig _launchConfig, string duration)
        {
            // Create the data object
            CompletionData data = new CompletionData
            {
                studentId = _launchConfig.studentID,
                completedAt = duration,  // Use the fixed date as specified
            };

            // Serialize to JSON
            string json = JsonUtility.ToJson(data);
            byte[] bodyRaw = Encoding.UTF8.GetBytes(json);

            // Build the URL by replacing {gameId}
            string url = "";

            switch (serverEnvironment)
            {
                case ServerEnvironment.Staging:
                    url = POST_CLOSE_URL_STAGING;
                    break;
                case ServerEnvironment.UAT:
                    url = POST_CLOSE_URL_UAT;
                    break;
                case ServerEnvironment.Production:
                    url = POST_CLOSE_URL_LIVE;
                    break;
                default:
                    Debug.LogError("serverType is not Properly given");
                    break;
            }

            Debug.Log(url + "  " + json);
            // Create the request
            using (UnityWebRequest request = new UnityWebRequest(url, "POST"))
            {
                request.uploadHandler = new UploadHandlerRaw(bodyRaw);
                request.downloadHandler = new DownloadHandlerBuffer();
                request.SetRequestHeader("Content-Type", "application/json");
                // Send the request
                yield return request.SendWebRequest();

                if (request.result == UnityWebRequest.Result.Success)
                {
                    Debug.Log("Completion sent successfully: " + request.downloadHandler.text);
                }
                else
                {
                    Debug.LogError("Error sending completion: " + request.error + " Response: " + request.downloadHandler.text);
                }
            }
            yield return new WaitForSeconds(1);
            OnApplicationClose();
        }
        #endregion
        #endregion
    }
    [System.Serializable]
    public class LaunchConfigResponse
    {
        public string status;
        public LaunchConfig data;
    }
    [Serializable]
    public class LaunchConfig
    {
        public string studentID = "Dumy:studentID";
        public string gameId = "Dumy:gameId";
        public string slideId = "4";
        public string serverType = "staging";//live , staging ,UAT
        public string difficultyLevel = "";//easy, medium , hard
    }
    [Serializable]
    public class CompletionData
    {
        public string studentId;
        public string completedAt;
    }

    [Serializable]
    public enum ServerEnvironment
    {
        Staging,
        UAT,
        Production
    }
    [Serializable]
    public enum NavigationModeType
    {
        PanelNavigationMode,
        IndexNavigation
    }
}