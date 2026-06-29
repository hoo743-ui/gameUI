using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using System.Collections;

// 버튼에 추가하면 hover/click 스케일 애니메이션이 자동으로 붙음
// 사용법: 버튼 GameObject에 Add Component → ButtonEffect
[RequireComponent(typeof(Button))]
public class ButtonEffect : MonoBehaviour,
    IPointerEnterHandler, IPointerExitHandler,
    IPointerDownHandler, IPointerUpHandler
{
    [SerializeField] private float hoverScale   = 1.07f;
    [SerializeField] private float clickScale   = 0.93f;
    [SerializeField] private float animDuration = 0.08f;

    private Vector3    _originalScale;
    private Coroutine  _coroutine;

    void Awake()
    {
        _originalScale = transform.localScale;
    }

    public void OnPointerEnter(PointerEventData e) => AnimateTo(_originalScale * hoverScale);
    public void OnPointerExit(PointerEventData e)  => AnimateTo(_originalScale);
    public void OnPointerDown(PointerEventData e)  => AnimateTo(_originalScale * clickScale);
    public void OnPointerUp(PointerEventData e)    => AnimateTo(_originalScale * hoverScale);

    private void AnimateTo(Vector3 target)
    {
        if (_coroutine != null) StopCoroutine(_coroutine);
        _coroutine = StartCoroutine(ScaleRoutine(target));
    }

    private IEnumerator ScaleRoutine(Vector3 target)
    {
        Vector3 start   = transform.localScale;
        float   elapsed = 0f;
        while (elapsed < animDuration)
        {
            elapsed           += Time.deltaTime;
            transform.localScale = Vector3.Lerp(start, target, elapsed / animDuration);
            yield return null;
        }
        transform.localScale = target;
    }
}
