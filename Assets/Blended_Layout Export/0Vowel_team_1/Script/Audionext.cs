using DLearners.PopUp;
using UnityEngine;
using UnityEngine.UI;

public class Audionext : MonoBehaviour
{
    public GameObject[] GA_Objects;
    public AudioSource AS_Empty;
    public AudioClip[] AudioClips;
    public int I_Qcount;
    public Button backButton;
    private void Start()
    {
        backButton.interactable = false;
        I_Qcount = 0;
        ShowObject();
    }
    public void ShowObject()
    {
        for(int i=0;i<GA_Objects.Length;i++)
        {
            GA_Objects[i].SetActive(false);
        }
        GA_Objects[I_Qcount].SetActive(true);
    }
    public void BUT_Speaker()
    {
        AS_Empty.clip = AudioClips[I_Qcount];
        AS_Empty.Play();
    }

    public void BUT_Next()
    {

        backButton.interactable = true;
        if (I_Qcount<AudioClips.Length-1)
        {
            I_Qcount++;
            ShowObject();
        }
        else
        {
#if DLWHITE_LABEL
            PopUpsManager.Instance.ShowPopup(NormalPopUpTypes.ScoringActivityCompletePopUp);
#endif
        }

    }
    public void BUT_Back()
    {
        if (I_Qcount >0)
        {
            I_Qcount--;
            ShowObject();
        }
        else
        {
            backButton.interactable = false;
        }


    }
}
