using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace DLearners.WhiteLabe
{
    public class OverlayControls : MonoBehaviour
    {
        [SerializeField] private GameObject G_Prefab;
        [SerializeField] private GameObject G_Thumbnails;
        [SerializeField] private GameObject G_Panel;
        [SerializeField] private Button controlsButton;
        [SerializeField] private Button instructionButton;
        [SerializeField] private Button BTN_VideoPlayPause;
        [SerializeField] private Button BTN_Back;
        [SerializeField] private Button BTN_Next;


        private bool _isControlsActive = false;
        private int _currentIndex = 0;
        private bool _isVideoAvailable = false;



        #region logic
        //==================================================================================================



        private void Start()
        {
            instructionButton.gameObject.SetActive(false);
            controlsButton.gameObject.SetActive(false);
            instructionButton.onClick.AddListener(OnInstructionButton);

            instructionButton.gameObject.SetActive(WhiteLabelManager.Instance.GetIsInstructionButtonNeeded());

            switch (WhiteLabelManager.Instance.NavigationModeType)
            {
                case NavigationModeType.PanelNavigationMode:
                    controlsButton.gameObject.SetActive(true);
                    for (int i = 0; i < Main_Blended.OBJ_main_blended.GA_levelsIG.Length; i++)
                    {
                        GameObject obj = Instantiate(G_Prefab, G_Thumbnails.transform);
                        int index = i;
                        obj.transform.GetChild(0).GetComponent<TextMeshProUGUI>().text = (i + 1).ToString();
                        obj.GetComponent<Button>().onClick.AddListener(() => GotoSelectedSlide(index));
                    }
                    controlsButton.onClick.AddListener(() => BUT_Controls());
                    CheckForVideo();
                    CheckForEdges();
                    break;
                case NavigationModeType.IndexNavigation:

                    break;
                default:
                    break;
            }

        }
        private void OnInstructionButton()
        {
            WhiteLabelManager.Instance.CallInstructuinsPopUP();
        }
#if UNITY_EDITOR
        void Update()
        {
            if (Input.GetKeyDown(KeyCode.LeftArrow))
            {
                BUT_Back();
            }
            if (Input.GetKeyDown(KeyCode.RightArrow))
            {
                BUT_Next();
            }
            if (Input.GetKeyDown(KeyCode.Space))
            {
                BUT_PlayPause();
            }
            if (Input.GetKeyDown(KeyCode.R))
            {
                BUT_Reset();
            }
            if (Input.GetKeyDown(KeyCode.C))
            {
                BUT_Controls();
            }
        }
#endif

        public void GotoSelectedSlide(int index)
        {
           
            WhiteLabelManager.Instance.currentSlideID = index;
            Main_Blended.OBJ_main_blended.THI_cloneLevels();
            SCALE();
            CheckForVideo();

            CheckForEdges();
            instructionButton.gameObject.SetActive(WhiteLabelManager.Instance.GetIsInstructionButtonNeeded());
        }


        public void BUT_Reset()
        {
            Main_Blended.OBJ_main_blended.THI_cloneLevels();
            SCALE();
        }


        public void BUT_PlayPause()
        {
            for (int i = 0; i < 2; i++)
            {
                Main_Blended.OBJ_main_blended.THI_videoSlidesPausePlay();
                SCALE();
            }
        }


        public void BUT_Next()
        {
           
            if (WhiteLabelManager.Instance.currentSlideID < WhiteLabelManager.Instance.totalSlides-1)
            {
                WhiteLabelManager.Instance.currentSlideID++;
                Main_Blended.OBJ_main_blended.THI_cloneLevels();
            }

            SCALE();
            _currentIndex = WhiteLabelManager.Instance.currentSlideID;
            CheckForVideo();
            CheckForEdges();
            instructionButton.gameObject.SetActive(WhiteLabelManager.Instance.GetIsInstructionButtonNeeded());
        }


        public void BUT_Back()
        {
            Main_Blended.OBJ_main_blended.HTML_Back();

            if (WhiteLabelManager.Instance.currentSlideID > 0)
            {
                WhiteLabelManager.Instance.currentSlideID--;
                Main_Blended.OBJ_main_blended.THI_cloneLevels();
            }

            SCALE();
            _currentIndex = WhiteLabelManager.Instance.currentSlideID;
            CheckForVideo();
            CheckForEdges();
            instructionButton.gameObject.SetActive(WhiteLabelManager.Instance.GetIsInstructionButtonNeeded());
        }


        public void BUT_Controls()
        {
            SCALE();

            if (!_isControlsActive)
            {
                // FADE(CG_Panel, true, 0.5f, 1);
                G_Panel.gameObject.SetActive(true);
                _isControlsActive = true;
            }
            else
            {
                // FADE(CG_Panel, false, 0.5f, 0);
                G_Panel.gameObject.SetActive(false);
                _isControlsActive = false;
            }
        }


        public void CheckForVideo()
        {
            if (Main_Blended.OBJ_main_blended.HAS_VIDEO[_currentIndex])
            {
                BTN_VideoPlayPause.interactable = true;
            }
            else
            {
                BTN_VideoPlayPause.interactable = false;
            }
        }


        public void CheckForEdges()
        {
            BTN_Back.interactable = _currentIndex != 0;
            BTN_Next.interactable = _currentIndex != Main_Blended.OBJ_main_blended.GA_levelsIG.Length - 1;
        }


        //!end of region - logic
        //XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX
        #endregion



        #region dotween
        //==================================================================================================

        public void SCALE() //(Transform obj, float duration = 0.5f, float max = 1.25f)
        {
            GameObject clickedButton = EventSystem.current.currentSelectedGameObject;

            if (clickedButton == null) return;

            clickedButton.transform.DOScale(1.2f, 0.25f).OnComplete(() => clickedButton.transform.DOScale(1, 0.25f));
        }


        //!end of region - dotween
        //XXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXXX
        #endregion


    }
}