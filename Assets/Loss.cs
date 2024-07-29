using System;
using System.Collections;
using System.Collections.Generic;
using Development.Scripts;
using DG.Tweening;
using Packing.Utils;
using TMPro;
using UnityEngine;

public class Loss : MonoBehaviour
{
  [SerializeField] Transform _outOfMoves;
  [SerializeField] Transform _failPanel;
  [SerializeField] GameObject _bg;
  [SerializeField] UnityEngine.UI.Button _moveButton;
 
  [SerializeField] TextMeshProUGUI _moveText;
  [SerializeField] TextMeshProUGUI _cashText;
  [SerializeField] public int moves;
  [SerializeField] public int price;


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
   _cashText.SetText(price.ToString());
   _moveButton.onClick.AddListener((() =>
   {
     EventSystem.UpGradeMoves(moves);
     GameStates.gameStates = State.Play;
     _bg.SetActive(false);
     _outOfMoves.DOScale(0, .2f).SetEase(Ease.Linear);
   }));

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
