using System;
using System.Collections;
using System.Collections.Generic;
using Development.Scripts;
using Packing.Utils;
using TMPro;
using UnityEngine;

public class Moves : MonoBehaviour
{
   public TextMeshProUGUI _movesText;
   public int totalMoves;

   void OnEnable()
   {
      EventSystem._upGradeMoves += UpGrade;
      EventSystem._updateMoves += UpdateMoves;
   }

   void OnDisable()
   {
      EventSystem._upGradeMoves -= UpGrade;
      EventSystem._updateMoves -= UpdateMoves;  
   }

   public void Init(int moves)
   {
      totalMoves = moves;
     UpdateText();
   }

   public void UpdateMoves()
   {
      totalMoves -= 1;
      if (totalMoves<1)
      {
         totalMoves = 0;
         GameStates.gameStates = State.Pause;
         UIController.Instance.GameFail();
      }
      UpdateText();
   }

   private void UpdateText()
   {
      _movesText.SetText(totalMoves.ToString());
   }
   private void UpGrade(int number)
   {
      totalMoves += number;
      UpdateText();
   }
   
}
