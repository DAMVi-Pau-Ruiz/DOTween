
using System;
using DG.Tweening;
using Unity.Mathematics;
using UnityEngine;

public class Scenario2 : MonoBehaviour, IUseTween
{
    [Header("General")]
    [SerializeField] private Rigidbody cube1;
    [SerializeField] private Rigidbody cube2;

    [Header("Case 1")]
    [SerializeField] private Transform case1Target1;
    [SerializeField] private Transform case1Target2;
    [SerializeField] private float case1Duration = 1;

    [Header("Case 2")]
    [SerializeField] private Transform case2Target1;
    [SerializeField] private Transform case2Target2;
    [SerializeField] private float case2Duration = 1;

    [Header("Case 3")]
    [SerializeField] private float case3Duration = 1;

    [Header("Case 4")]
    [SerializeField] private Transform case4Target1;
    [SerializeField] private Transform case4Target2;
    [SerializeField] private float case4Duration = 1;

    [Header("Case 5")]
    [SerializeField] private Transform case5Target1;
    [SerializeField] private Transform case5Target2;
    [SerializeField] private float case5Duration = 1;

    private Vector3 cube1Start;
    private Vector3 cube2Start;
    private Vector3 cube1StartScale;
    private Vector3 cube2StartScale;
    
    private Vector3 stretchScale = new Vector3(0.8f, 1.2f, 0.8f);
    private Vector3 squashScale = new Vector3(1.2f, 0.8f, 1.2f);


    private Sequence case1Sequence;
    private Sequence case2Sequence;
    private Sequence case3Sequence;
    private Sequence case4Sequence;
    private Sequence case5Sequence;

    private void Start()
    {
        cube1Start = cube1.position;
        cube2Start = cube2.position;

        cube1StartScale = cube1.transform.localScale;
        cube2StartScale = cube2.transform.localScale;

        StartCase1();
    }

    public void PlayAnimation(int caseNumber)
    {
        switch (caseNumber)
        {
            case 1:
                StartCase1();
                break;

            case 2:
                StartCase2();
                break;

            case 3:
                StartCase3();
                break;

            case 4:
                StartCase4();
                break;

            case 5:
                StartCase5();
                break;
        }
    }

    public void ResetAnimation()
    {
        cube1.position = cube1Start;
        cube2.position = cube2Start;

        cube1.linearVelocity = Vector3.zero;
        cube2.linearVelocity = Vector3.zero;

        cube1.transform.localScale = cube1StartScale;
        cube2.transform.localScale = cube2StartScale;
        KillSequences();
    }

    private void KillSequences()
    {
        case1Sequence.Kill();
        case2Sequence.Kill();
        case3Sequence.Kill();
        case4Sequence.Kill();
        case5Sequence.Kill();
    }

    private void StartCase1()
    {
        KillSequences();

        cube1.position = cube1Start;
        cube2.position = cube2Start;

        cube1.linearVelocity = Vector3.zero;
        cube2.linearVelocity = Vector3.zero;

        cube1.transform.localScale = cube1StartScale;
        cube2.transform.localScale = cube2StartScale;

        case1Sequence = DOTween.Sequence();

        case1Sequence.Append(cube1.DOJump(case1Target1.position, 2, 1, case1Duration));
        case1Sequence.Join(cube1.transform.DOScale(stretchScale, case1Duration / 2));

        case1Sequence.Append(cube1.transform.DOScale(cube1StartScale, case1Duration / 2));

        case1Sequence.Append(cube2.DOJump(case1Target2.position, 2, 1, case1Duration));
        case1Sequence.Join(cube2.transform.DOScale(stretchScale, case1Duration / 2));

        case1Sequence.Append(cube2.transform.DOScale(cube2StartScale, case1Duration / 2));
    }

    private void StartCase2()
    {
        KillSequences();

        cube1.position = cube1Start;
        cube2.position = cube2Start;

        cube1.linearVelocity = Vector3.zero;
        cube2.linearVelocity = Vector3.zero;

        cube1.transform.localScale = cube1StartScale;
        cube2.transform.localScale = cube2StartScale;

        case2Sequence = DOTween.Sequence();

        case2Sequence.Append(cube1.DOMove(case2Target1.position, case2Duration));
        case2Sequence.Join(cube2.DOJump(case2Target2.position, 2, 1, case2Duration));

        case2Sequence.Join(cube1.transform.DOScale(squashScale, case2Duration / 2));
        case2Sequence.Join(cube2.transform.DOScale(stretchScale, case2Duration / 2));

        case2Sequence.Append(cube1.transform.DOScale(cube1StartScale, case2Duration / 2));
        case2Sequence.Join(cube2.transform.DOScale(cube2StartScale, case2Duration / 2));
    }

    private void StartCase3()
    {
        KillSequences();

        cube1.position = cube1Start;
        cube2.position = cube2Start;

        cube1.linearVelocity = Vector3.zero;
        cube2.linearVelocity = Vector3.zero;

        cube1.transform.localScale = cube1StartScale;
        cube2.transform.localScale = cube2StartScale;

        case3Sequence = DOTween.Sequence();

        case3Sequence.Append(cube1.DOJump(cube1Start + Vector3.up, 1, 1, case3Duration));
        case3Sequence.Join(cube2.DOJump(cube2Start + Vector3.up, 1, 1, case3Duration));

        case3Sequence.Join(cube1.transform.DOScale(stretchScale, case3Duration / 2));
        case3Sequence.Join(cube2.transform.DOScale(stretchScale, case3Duration / 2));

        case3Sequence.Append(cube1.transform.DOScale(cube1StartScale, case3Duration / 2));
        case3Sequence.Join(cube2.transform.DOScale(cube2StartScale, case3Duration / 2));
    }

    private void StartCase4()
    {
        KillSequences();

        cube1.position = cube1Start;
        cube2.position = cube2Start;

        cube1.linearVelocity = Vector3.zero;
        cube2.linearVelocity = Vector3.zero;

        cube1.transform.localScale = cube1StartScale;
        cube2.transform.localScale = cube2StartScale;

        case4Sequence = DOTween.Sequence();

        case4Sequence.Append(cube1.DOJump(case4Target1.position, 2, 1, case4Duration));
        case4Sequence.Join(cube1.transform.DOScale(stretchScale, case4Duration / 2));

        case4Sequence.Append(cube1.transform.DOScale(cube1StartScale, case4Duration / 2));

        case4Sequence.Append(cube2.DOMove(cube1Start, case4Duration));
        case4Sequence.Join(cube2.transform.DOScale(squashScale, case4Duration / 2));

        case4Sequence.Append(cube2.transform.DOScale(cube2StartScale, case4Duration / 2));

        case4Sequence.Append(cube1.DOMove(cube1Start, case4Duration));
        case4Sequence.Join(cube2.DOJump(case4Target2.position, 2, 1, case4Duration));
        case4Sequence.Join(cube2.transform.DOScale(stretchScale, case4Duration / 2));
    }

    private void StartCase5()
    {
        KillSequences();

        cube1.position = cube1Start;
        cube2.position = cube2Start;

        cube1.linearVelocity = Vector3.zero;
        cube2.linearVelocity = Vector3.zero;

        cube1.transform.localScale = cube1StartScale;
        cube2.transform.localScale = cube2StartScale;

        case5Sequence = DOTween.Sequence();

        case5Sequence.Append(cube1.DOMove(case5Target1.position, case5Duration));
        case5Sequence.Join(cube2.DOMove(case5Target2.position, case5Duration));

        case5Sequence.Join(cube1.transform.DOScale(squashScale, case5Duration / 2));
        case5Sequence.Join(cube2.transform.DOScale(squashScale, case5Duration / 2));

        case5Sequence.Append(cube1.transform.DOScale(cube1StartScale, case5Duration / 2));
        case5Sequence.Join(cube2.transform.DOScale(cube2StartScale, case5Duration / 2));

        case5Sequence.Append(cube1.DOJump(cube1.position, 2, 1, case5Duration));
        case5Sequence.Join(cube2.DOJump(cube2.position, 2, 1, case5Duration));

        case5Sequence.Join(cube1.transform.DOScale(stretchScale, case5Duration / 2));
        case5Sequence.Join(cube2.transform.DOScale(stretchScale, case5Duration / 2));

        case5Sequence.Append(cube1.transform.DOScale(cube1StartScale, case5Duration / 2));
        case5Sequence.Join(cube2.transform.DOScale(cube2StartScale, case5Duration / 2));
    }
}
