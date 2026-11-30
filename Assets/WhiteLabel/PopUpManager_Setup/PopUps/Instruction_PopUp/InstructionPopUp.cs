using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DLearners.PopUp
{
    public class InstructionPopUp : PopUpsBase
    {
       [SerializeField] private TextMeshProUGUI text;
        [SerializeField] private AudioSource audioSource;
        [SerializeField] private Button replaySoundButton;
        protected override void Init()
        {
            base.Init();      
        }
        Action action;
        public override void OnCloseButton()
        {
            base.OnCloseButton();
            action?.Invoke();
        }
        public void InstructionPopUpInit(string _string,AudioClip audioClip=null, Action onComplete = null)
        {
            if(onComplete!=null)
            {
                action = onComplete;
            }
           
            text.SetText(_string);

            if(audioClip !=null)
            {
                replaySoundButton.onClick.RemoveAllListeners();
                replaySoundButton.gameObject.SetActive(true);
                audioSource.clip = audioClip;
                audioSource.Play();
                replaySoundButton.onClick.AddListener(OnReplaySoundButton);
            }
            else
            {
                replaySoundButton.gameObject.SetActive(false);
            }    
        }

        private void OnReplaySoundButton()
        {
            audioSource.Play();
        }
    }
}