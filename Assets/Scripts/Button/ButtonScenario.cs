using DG.Tweening;
using UnityEngine;

public class ButtonScenario : MonoBehaviour, IInteractable, IHighlightable
{
    [SerializeField] private GameObject[] scenarios;
    [SerializeField] private MeshRenderer meshRenderer;
    [SerializeField] private int caseNumber = 0;
    [SerializeField] private bool isReset = false;

    [Header("Outline")]
    [SerializeField] private int outlineMaterialIndex = 1;
    [SerializeField] private float outlineWidth = 0.02f;

    [Header("Button Animation")]
    [SerializeField] private float shrinkScale = 0.9f;
    [SerializeField] private float animationDuration = 0.1f;

    private MaterialPropertyBlock propertyBlock;
    private Vector3 originalScale;
    private Tween buttonTween;

    private void Awake()
    {
        propertyBlock = new MaterialPropertyBlock();

        originalScale = transform.localScale;

        ShowHighlight(false);
    }

    public void Interact()
    {

        buttonTween?.Kill();
        transform.localScale = originalScale;

        buttonTween = transform.DOScale(
            originalScale * shrinkScale,
            animationDuration
        ).SetLoops(2, LoopType.Yoyo);

        foreach (GameObject scenario in scenarios)
        {
            IUseTween tween = scenario.GetComponent<IUseTween>();
            if (tween != null)
            {
                if (isReset)
                {
                    tween.ResetAnimation();
                }
                else
                {
                    tween.PlayAnimation(caseNumber);
                }
            }
        }

    }

    public void ShowHighlight(bool state)
    {
        meshRenderer.GetPropertyBlock(propertyBlock, outlineMaterialIndex);

        propertyBlock.SetFloat("_OutlineSize", state ? outlineWidth : 0f);

        meshRenderer.SetPropertyBlock(propertyBlock, outlineMaterialIndex);
    }
}