using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace DLearners.WhiteLabe
{
    public class TestingManager : MonoBehaviour
    {
        public static TestingManager Instance;
        private void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
            }
            DontDestroyOnLoad(this);
        }


        public Button startButton;
        public TMP_InputField tMP_InputField;

        private void Start()
        {
            startButton.onClick.AddListener(OnStartButton);
        }
        private void OnStartButton()
        {
            enterSlideNumberis = GetInput();
            SceneManager.LoadScene("WhiteLabel");
        }
        public string enterSlideNumberis;
        string GetInput()
        {
            return tMP_InputField.text;
        }
    }
}