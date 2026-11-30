using System;
using UnityEngine;

namespace DLearners.WhiteLabe
{
    [CreateAssetMenu(fileName = "InstructionPopUpDataSO", menuName = "ScriptableObjects/InstructionPopUpDataSO", order = 1)]
    public class InstructionPopUpDataSO : ScriptableObject
    {
        [SerializeField] private InstructionPopUpData[] instructionPopUpDatas;
        public int GetTotalSlides()
        {
            return instructionPopUpDatas.Length;
        }
        public String GetInstructionPopUpText(int id)
        {
            return instructionPopUpDatas[id].instructionText;
        }
        public AudioClip GetInstructionPopUpAudio(int id)
        {
            return instructionPopUpDatas[id].instructionSound;
        }
        public bool GetisInstructionButtonNeeded(int id)
        {
            return instructionPopUpDatas[id].isInstructionButtonNeeded;
        }
    }
    [System.Serializable]
    public struct InstructionPopUpData
    {
        public string instructionText;
        public AudioClip instructionSound;
        public bool isInstructionButtonNeeded;
    }
}