using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoxAnimator : MonoBehaviour
{
    public Animator _animator;

    public void OrderComplete()=> _animator.Play("MC");
    public void OrderReset()=> _animator.Play("CM");
    public void OnMagnet()=> _animator.Play("BO");
    public void OnMagnetOFF()=> _animator.Play("FOM");
    
}
