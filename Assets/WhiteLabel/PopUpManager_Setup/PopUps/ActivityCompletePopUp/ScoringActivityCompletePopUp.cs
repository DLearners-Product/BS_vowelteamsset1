using DLearners.WhiteLabe;
using UnityEngine;
using UnityEngine.UI;

namespace DLearners.PopUp
{
    public class ScoringActivityCompletePopUp : PopUpsBase
    {
        [SerializeField] private ActivityCompletePopUpType activityCompletePopUpType;
        [SerializeField] private Color bgColor;

        [SerializeField] private Transform spokes;
        [SerializeField] private Transform activityCompleteText;

        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private Button doneButon;
        [SerializeField] private Button reLoadButon;

        private void Start()
        {
            Animate();
            WhiteLabelManager.Instance.SendCompletion();
            doneButon.gameObject.SetActive(false);
            reLoadButon.gameObject.SetActive(false);

            doneButon.gameObject.SetActive(true);
            switch (activityCompletePopUpType)
            {
                case ActivityCompletePopUpType.Normal:
                    break;
                case ActivityCompletePopUpType.Video:
                    reLoadButon.gameObject.SetActive(true);
                    break;
                default:
                    break;
            }

        }
        private void OnEnable()
        {
            doneButon.onClick.AddListener(OnDoneButton);
            reLoadButon.onClick.AddListener(OnReLoadButton);
        }
        private void OnDisable()
        {
            doneButon.onClick.RemoveAllListeners();
            reLoadButon.onClick.RemoveAllListeners();
        }

        private void OnReLoadButton()
        {
            base.OnCloseButton();
            Main_Blended.OBJ_main_blended.THI_cloneLevels();
        }

        private void Animate()
        {
            Fading.FADE(canvasGroup, 1f, 0.5f);

            Fading.ScaleInScaleOutInfinite(activityCompleteText, 1.2f, 0.25f);

            Fading.RotateInfinite(spokes, 20f);
        }
        private void OnDoneButton()
        {
            doneButon.interactable = false;
            //Need to add close 
            WhiteLabelManager.Instance.SendClose();
        }
    }
    enum ActivityCompletePopUpType
    {
        Normal,
        Video
    }
}