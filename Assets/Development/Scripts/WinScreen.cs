using System.Collections;
using System.Collections.Generic;
using DefaultNamespace;
using DG.Tweening;
using Helpers;
using TMPro;
using UnityEngine;

public class WinScreen : MonoBehaviour
{
    public List<RectTransform> stars;
    public List<RectTransform> speel;
    public RectTransform header;
    public RectTransform next;
    public GameObject cash;
    public TextMeshProUGUI cashText;
    public Money giveCash=new Money();
    void Start()
    {
        header.DOAnchorPosY(-650, .3f).SetEase(Ease.Linear).OnComplete((() =>
        {
            StartCoroutine(ShowStars());
        }));
    }

    

    IEnumerator ShowStars()
    {
        foreach (var star in stars)
        {
            star.gameObject.SetActive(true);
            star.DOScale(1.2f, .2f).SetEase(Ease.Flash).OnComplete((() =>
            {
                star.DOScale(1f, .2f).SetEase(Ease.Flash);
            }));
            yield return new WaitForSeconds(.1f);
        }

        GameEconomy.GameCash += giveCash;
        cashText.SetText(giveCash.ToString());
         cash.gameObject.SetActive(true);
        next.DOAnchorPosY(500, .4f).SetEase(Ease.Linear);
        StartCoroutine(ShowExcelent());
    }
    
    IEnumerator ShowExcelent()
    {
        foreach (var star in speel)
        {
            star.gameObject.SetActive(true);
            star.DOScale(1.2f, .2f).SetEase(Ease.Flash).OnComplete((() =>
            {
                star.DOScale(1f, .2f).SetEase(Ease.Flash);
            }));
            yield return new WaitForSeconds(.05f);
        }
      
    }
}
