using DLearners.WhiteLabe;
using UnityEngine;
using UnityEngine.Video;

public class Main_Blended : MonoBehaviour
{
    public GameObject[] GA_levelsIG;
    public int levelno;
    //public int[] IA_videoSlides;
    public string GameName;

    public GameObject G_Selected;
   // public GameObject welcome, mainmenu, details;

    public static Main_Blended OBJ_main_blended;

    public AudioSource AS_BGM;
    int i_vol;

    public string STR_date_with_time;
    public string sessionStartTime;
    public string sessionEndTime;


    public VideoPlayer Videoplayerinlevel;
    bool B_pause;



    public GameObject G_currenlevel;


    public int MAX_SLIDES;

    public string[] SLIDE_NAMES;
    public string[] TEACHER_INSTRUCTION;
    public bool[] HAS_VIDEO;
    public bool[] HAS_WORKSHEET;

    public object WhiteLabelManager { get; private set; }

    void Awake()
    {
        /*SLIDE_NAMES = new string[MAX_SLIDES];
        TEACHER_INSTRUCTION = new string[MAX_SLIDES];
        HAS_VIDEO = new bool[MAX_SLIDES];
        HAS_WORKSHEET = new bool[MAX_SLIDES];*/


        PlayerPrefs.DeleteAll();
        AS_BGM.volume = 0.5f;

        Time.timeScale = 1;
       // GameName = "Crash Game";

        OBJ_main_blended = this;

       // mainmenu.SetActive(true); // live

       /////////////////////////////////////////////////////////// STR_date_with_time = System.DateTime.Now.ToString("dd-MM-yy HH:mm");

        i_vol = 0;
        B_pause = false;
        levelno = 0;
        THI_cloneLevels();


    }
   
    public void THI_cloneLevels()
    {
        B_pause = true;
        if (G_currenlevel != null)
        {
            Destroy(G_currenlevel);
        }
#if DLWHITE_LABEL
        GameObject currentLevel = null;
        switch (DLearners.WhiteLabe.WhiteLabelManager.Instance.NavigationModeType)
        {
            case NavigationModeType.PanelNavigationMode:
                currentLevel = Instantiate(GA_levelsIG[DLearners.WhiteLabe.WhiteLabelManager.Instance.currentSlideID]);
                DLearners.WhiteLabe.WhiteLabelManager.Instance.CallInstructuinsPopUP();
                break;
            case NavigationModeType.IndexNavigation:
                currentLevel = Instantiate(GA_levelsIG[DLearners.WhiteLabe.WhiteLabelManager.Instance.SlideID()]);
                break;
            default:
                break;
        }
        currentLevel.transform.SetParent(GameObject.Find("Game_Panel").transform, false);
        currentLevel.transform.SetAsFirstSibling();
        // var currentLevel = Instantiate(GA_levelsIG[levelno]);
        currentLevel.transform.SetParent(GameObject.Find("Game_Panel").transform, false);
        currentLevel.transform.SetAsFirstSibling();
        G_currenlevel = currentLevel;
#endif
    }
   
    public void BUT_reset()
    {
        THI_cloneLevels();
    }

    public void THI_videoSlidesPausePlay()
    {
        for (int i = 0; i < HAS_VIDEO.Length; i++)
        {
            if(HAS_VIDEO[i] == true)
            {
                Videoplayerinlevel = GameObject.Find("Video Player").GetComponent<VideoPlayer>();
                if (!B_pause)
                {
                    if (Videoplayerinlevel != null)
                    {
                        Videoplayerinlevel.Pause();
                        B_pause = true;
                    }
                }
                else
                {
                    if (Videoplayerinlevel != null)
                    {
                        Videoplayerinlevel.Play();
                        B_pause = false;
                    }
                }
            }
        }
    }
  
    public void BUT_pause()
    {
        THI_videoSlidesPausePlay();
    }


    public void levelselect(int level)
    {
        B_pause = false;
        levelno = level;
      //  THI_videoSlidesMute();
        THI_cloneLevels();
    }
    


    public void BUT_volume()
    {
        i_vol++;
        if (i_vol % 2 == 1)
        {
            AS_BGM.volume = 0;
            PlayerPrefs.SetInt("Mute", 1);
        }
        if (i_vol % 2 == 0)
        {
            AS_BGM.volume = 0.5f;
            PlayerPrefs.SetInt("Mute", 0);
        }
    }

    public void setCurrentDate(string date)
    {
        STR_date_with_time = date;
    }
    public void setSessionStartTime(string starttime)
    {
        sessionStartTime = starttime;
    }
    public void setSessionEndTime(string endtime)
    {
        sessionEndTime = endtime;
    }

    public void HTML_next()
    {
        if (levelno < GA_levelsIG.Length - 1)
        {
            levelno++;
            THI_cloneLevels();
        }
    }

    public void HTML_Back()
    {
        if (levelno > 0)
        {
            levelno--;
            THI_cloneLevels();
        }
    }

    public void HTML_Exit()
    {
        levelno = MAX_SLIDES - 1;
        THI_cloneLevels();
    }
}