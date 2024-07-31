using DG.Tweening;
using UnityEngine;

public class TutorialManager : MonoBehaviour
{
    [SerializeField] RectTransform _handOffset;
    [SerializeField] Camera _camera;

    public static TutorialManager Instance;

    void Awake()
    {
        if (!Instance) Instance = this;
    }

    public void MoveHandTo(Transform target,float time)
    {
        var _target = _camera.WorldToScreenPoint(target.position);
        _handOffset.DOAnchorPos(_target, time).SetEase(Ease.Linear);

    }
}
