using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class WinScreen : MonoBehaviour
{
    public List<RectTransform> stars;
    public RectTransform header;
    public RectTransform next;
    public GameObject cash;
    void Start()
    {
        header.DOAnchorPosY(-521, .3f).SetEase(Ease.Linear).OnComplete((() =>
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
cash.gameObject.SetActive(true);
        next.DOAnchorPosY(230, .4f).SetEase(Ease.Linear);
    }
}
