using System.Collections.Generic;
using DG.Tweening;
using Packing.Gameplay;
using Packing.LevelGeneration;
using Packing.Tutorial;
using Save_System;
using TMPro;
using UnityEngine;
using Random = UnityEngine.Random;

public class BotController : MonoBehaviour
{
    public int clicks;
    public List<SelectableItem> goals;
    public List<SelectableItem> storeGoals;
    public List<Transform> returnTargets;
    private int itemsEaten = 0;
    public Transform outPos;
    public int maxItems = 3;
    public bool start;
    public Transform targetItem;
    public Transform suckPos;
    public int counter;
    public float deltaTime;
    public float delay;
    public Transform leftLid, rightLid;
    public Transform Bottarget;
    private bool once;
    public GameObject breeze;
    public TextMeshProUGUI text, total;
    public SelectableItem target;
    public GameObject UI;
    Vector3 startPos;
    int counterIndex;
    [SerializeField] private TutorialController _tutorialController;
    private bool tutorialTriggered = false;

    // List to store all tweens
    private List<Tween> allTweens = new List<Tween>();
    
    public int ItemsEaten
    {
        get { return itemsEaten; }
        private set { itemsEaten = value; }
    }

    public void RemoveItemFromGoals(SelectableItem item)
    {
        if (goals.Count > 0)
        {
            goals.Remove(item);
            ResetRobot();
        }
    }

    private void CheckGoalIfLessThenLimit()
    {
        if (goals.Count <= maxItems)
        {
            maxItems = goals.Count;
        }
        total.SetText("/" + maxItems);
    }

    private void Update()
    {
        if (start && !_tutorialController.IsRobotTutorial)
        {
            CheckGoalIfLessThenLimit();

            if (deltaTime <= 0)
            {
                if (itemsEaten < maxItems)
                {
                    if (goals.Count > 0)
                    {
                        target = goals[counter];

                        if (target.isSelected)
                        {
                            ResetRobot();
                            return;
                        }
                        target.rigidbody.isKinematic = true;
                        target.notAvailable = true;
                        targetItem = target.transform;
                        GrabItem();
                    }
                }
            }
            else
            {
                deltaTime -= Time.deltaTime;
            }
        }
    }

    private Vector3 LookAtYAxisOnly(Vector3 targetPosition)
    {
        var direction = targetPosition - transform.position;
        direction.y = 0; // Ignore the Y-axis
        var lookAtPosition = transform.position + direction;
        return lookAtPosition;
    }

    private void GrabItem()
    {
        if (!once)
        {
            once = true;
            var lookAtTween = transform.DOLookAt(LookAtYAxisOnly(targetItem.position), 0.2f).SetEase(Ease.Linear)
                .OnComplete(() =>
                {
                    breeze.SetActive(true);
                    if (target.isSelected)
                    {
                        ResetRobot();

                        return;
                    }

                    var punchPositionTween = targetItem.DOPunchPosition(new Vector3(0.6f, 0.6f, 0.6f), 0.2f)
                        .SetLoops(4, LoopType.Yoyo).OnComplete(() =>
                        {
                            if (target.isSelected)
                            {
                                ResetRobot();

                                return;
                            }

                            var scaleTween = targetItem.DOScale(0.2f, 0.4f).SetEase(Ease.InQuint);
                            AudioManager.instance.TakeItem();
                            var jumpTween = targetItem.DOLocalJump(suckPos.position, 12, 1, 0.4f).SetEase(Ease.Flash)
                                .OnComplete(() =>
                                {
                                    targetItem.gameObject.SetActive(false);
                                    breeze.SetActive(false);
                                    var scaleYDownTween = transform.DOScaleY(0.7f, 0.1f).SetEase(Ease.Flash).OnComplete(
                                        () =>
                                        {
                                            var scaleYUpTween = transform.DOScaleY(1, 0.05f).SetEase(Ease.Flash);
                                            allTweens.Add(scaleYUpTween);
                                        });
                                    allTweens.Add(scaleYDownTween);
                                    StoreItem(goals[counter]);

                                    // Trigger the tutorial if it hasn't been triggered yet
                                    if (!tutorialTriggered && !_tutorialController.IsRobotTutorial && SaveData.Instance.currentLevel == 4)
                                    {
                                        tutorialTriggered = true;
                                        _tutorialController.StartRobotTutorial();
                                    }
                                });
                            allTweens.Add(jumpTween);
                            allTweens.Add(scaleTween);
                        });
                    allTweens.Add(punchPositionTween);
                });
            allTweens.Add(lookAtTween);
        }
    }

    public void ReturnBot()
    {
        UI.SetActive(false);
        var rotateTween = transform.DORotate(new Vector3(0, 90, 0), .1f).SetEase(Ease.Linear).OnComplete(() =>
        {
            var moveTween = transform.DOMove(startPos, 2).SetEase(Ease.Linear);
            allTweens.Add(moveTween);
        });
        allTweens.Add(rotateTween);
        ResetRobot();
    }

    public void StartRobot(List<Item> data)
    {
        foreach (var item in data)
        {
            goals.Add(item.GetComponent<SelectableItem>());
        }
        ShuffleList(goals);
        gameObject.SetActive(true);
        deltaTime = delay;
        startPos = transform.position;
        var moveTween = transform.DOMove(Bottarget.position, 2).SetEase(Ease.Linear).OnComplete(() =>
        {
            start = true;
            UI.SetActive(true);
            text.SetText(storeGoals.Count.ToString());
            total.SetText("/" + maxItems);
        });
        allTweens.Add(moveTween);
    }
    void ShuffleList(List<SelectableItem> list)
    {
        System.Random rng = new System.Random();
        int n = list.Count;
        while (n > 1)
        {
            n--;
            int k = rng.Next(n + 1);
            SelectableItem value = list[k];
            list[k] = list[n];
            list[n] = value;
        }
    }
    public void ResetRobot()
    {
        if (target)
        {
            target.notAvailable = false;
            target.rigidbody.isKinematic = false;
            target = null;
            targetItem = null;
            breeze.SetActive(false);
            deltaTime = delay;
            once = false;
            start = true;
            KillAllTweens();
        }
    }

    public void StoreItem(SelectableItem item)
    {
        storeGoals.Add(item);
        item.rigidbody.isKinematic = true;
        item.gameObject.SetActive(false);
        counter++;
        itemsEaten++;
        text.SetText(itemsEaten.ToString());
        deltaTime = delay;
        target = null;
        targetItem = null;
        once = false;
        start = true;
    }

    public void ReturnItem()
    {
        if (storeGoals.Count == 0)
        {
            counterIndex = 0;
            return;
        }

        counterIndex++;
        AudioManager.instance.ItemHit();

        if (counterIndex >= clicks)
        {
            if (target)
            {
                if (target.isSelected)
                {
                    ResetRobot();
                    return;
                }
            }
            start = false;

            var items = storeGoals[0];
            items.transform.position = outPos.position;
            items.transform.localScale = items.startScale / 2;
            items.gameObject.SetActive(true);
            var leftLidTween = leftLid.DOScaleZ(.2f, 0.05f).SetEase(Ease.Linear).OnComplete(() =>
            {
                var scaleTween = items.transform.DOScale(items.startScale, 0.5f).SetEase(Ease.InSine);
                var jumpTween = items.transform.DOLocalJump(returnTargets[0].transform.position, 12, 1, 0.5f)
                    .OnComplete(() =>
                    {
                        storeGoals.Remove(items);
                        items.gameObject.SetActive(true);
                        deltaTime = delay;
                        items.notAvailable = false;
                        text.SetText(storeGoals.Count.ToString());
                        items.rigidbody.isKinematic = false;
                        counterIndex = 0;
                        counter--;
                        itemsEaten--;
                        if (counter < 0) counter = 0;
                        if (itemsEaten < 0) itemsEaten = 0;
                        start = true;
                        if (_tutorialController.IsRobotTutorial)
                        {
                            _tutorialController.StopRobotTutorial();
                        }
                    });
                allTweens.Add(jumpTween);
                allTweens.Add(scaleTween);
            });
            allTweens.Add(leftLidTween);

            var rightLidTween = rightLid.DOScaleZ(.2f, 0.05f).SetEase(Ease.Linear);
            allTweens.Add(rightLidTween);

            var rightLidResetTween = rightLid.DOScaleZ(1, 0.05f).SetDelay(0.1f).SetEase(Ease.Linear);
            allTweens.Add(rightLidResetTween);

            var leftLidResetTween = leftLid.DOScaleZ(1, 0.05f).SetDelay(0.1f).SetEase(Ease.Linear);
            allTweens.Add(leftLidResetTween);
        }
        else
        {
            var punchPositionTween = transform
                .DOPunchPosition(new Vector3(0.6f, Random.Range(-.5f, .5f), Random.Range(-.5f, .5f)), 0.15f)
                .SetEase(Ease.Linear);
            allTweens.Add(punchPositionTween);
        }
    }

    private void KillAllTweens()
    {
        foreach (var tween in allTweens)
        {
            if (tween.IsActive())
            {
                tween.Kill();
            }
        }
        allTweens.Clear();
    }
}