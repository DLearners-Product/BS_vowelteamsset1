using DLearners.PopUp;
using UnityEngine;
using UnityEngine.UI;

public class OnDoneButton : MonoBehaviour
{
    private Button button;
    private void Start()
    {
        button = transform.GetComponent<Button>();

        button.onClick.AddListener(OnDoneButtonClicked);
    }
    private void OnDoneButtonClicked()
    {
#if DLWHITE_LABEL
        PopUpsManager.Instance.ShowPopup(NormalPopUpTypes.ScoringActivityCompletePopUp);
#endif
    }
}
