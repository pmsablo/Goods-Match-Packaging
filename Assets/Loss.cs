using System;
using System.Collections;
using System.Collections.Generic;
using DefaultNamespace;
using Development.Scripts;
using DG.Tweening;
using Helpers;
using Packing.Utils;
using TMPro;
using UnityEngine;

public class Loss : MonoBehaviour
{
  [SerializeField] Transform _outOfMoves;
  [SerializeField] Transform _failPanel;
  [SerializeField] GameObject _bg;
  [SerializeField] UnityEngine.UI.Button _moveButton;
  [SerializeField] Money requiredCash;
  [SerializeField] TextMeshProUGUI _moveText;
  [SerializeField] TextMeshProUGUI _cashText;
  [SerializeField] public int moves;
 


  void Start()
  {
    Init();
  }

  public void OnLoss()
  {
    _bg.SetActive(true);
    OutOfMovePanel();
  }
  private void Init()
  {
   _moveText.SetText(moves.ToString());
   _cashText.SetText(requiredCash.ToString());
   if(GameEconomy.GameCash>=requiredCash)
   {
     _moveButton.interactable = true;
     _moveButton.onClick.AddListener((() =>
     {
    
       GameStates.gameStates = State.Play;
       _bg.SetActive(false);
       _outOfMoves.DOScale(0, .2f).SetEase(Ease.Linear);
       GameEconomy.GameCash -= requiredCash;
       if (GameEconomy.GameCash.ToInt()<0)
       {
         GameEconomy.GameCash = new Money(0);
       }
       UIController.Instance.UpdateCash();
     }));
   }
   else
   {
     _moveButton.interactable = false;
   }
   
   

  }

  public void Retry()
  {
    UnityEngine.SceneManagement.SceneManager.LoadScene(1);
  }
  public void OutOfMovePanel()
  {
    _outOfMoves.DOScale(1, .2f).SetEase(Ease.Linear);
  } 
  public void LoadFailPanel()
  {
    _outOfMoves.DOScale(0, .2f).SetEase(Ease.Linear).OnComplete((() =>
    {
      _failPanel.DOScale(1, .2f).SetEase(Ease.Linear);
    }));
   
  }

  public void CloseMovePanelPanel()
  {
    _outOfMoves.DOScale(0, .2f).SetEase(Ease.Linear);
  }public void CloseFailPanel()
  {
   // _outOfMoves.DOScale(0, .2f).SetEase(Ease.Linear)
  }
  
}
