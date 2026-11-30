using UnityEngine;
using UnityEngine.UI;

public class vowelintro : MonoBehaviour
{

    public GameObject[] GA_Images;
    public GameObject G_mainmenu;
    public Button backButton;
    public Button doneButton;
    // Start is called before the first frame update
    void Start()
    {
        backButton.interactable = false;
        doneButton.interactable = true;
        G_mainmenu.SetActive(true);
        for (int i = 0; i < GA_Images.Length; i++)
        {
            GA_Images[i].SetActive(false);
        }
    }

    public void BUT_ShowExample(int index)
    {
        backButton.interactable = true;
        doneButton.interactable = false;
        G_mainmenu.SetActive(false);
        for (int i=0;i<GA_Images.Length;i++)
        {
            GA_Images[i].SetActive(false);
        }
        GA_Images[index].SetActive(true);
    }
    
    public void BUT_Back()
    {
        backButton.interactable = false;
        doneButton.interactable = true;
        for (int i = 0; i < GA_Images.Length; i++)
        {
            GA_Images[i].SetActive(false);
        }
        G_mainmenu.SetActive(true);
    }
}
