using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

public class Popup<T> : Singleton<T>, IPointerClickHandler
{
    [SerializeField] protected GameObject[] visible;
    [SerializeField] protected TweenComponent tweeners;
    [SerializeField] protected bool escape;
    [SerializeField] protected bool touchEscape;

    public virtual void SetScreen()
    {

    }

    public virtual void Show()
    {
        StopCoroutine("Close");

        UIMgr.instance.AddPopup(gameObject);

        SetScreen();

        for (int i = 0; i < visible.Length; i++)
        {
            visible[i].SetActive(true);
        }

        if (tweeners != null)
        {
            tweeners.ResetToStart();
            tweeners.PlayTweens();
        }
    }

    public virtual void Hide()
    {
        if (tweeners != null)
        {
            tweeners.ResetToEnd();
            tweeners.PlayTweensReverse();

            StartCoroutine("Close", tweeners.GetDuration());
        }
        else
        {
            StartCoroutine("Close", 0f);
        }
    }

    public void PressBack()
    {
        if (escape)
        {
            ResourceMgr.instance.PlayFX("SFX_UI_Close");
            Hide();
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (!touchEscape)
        {
            return;
        }

        for (int i = 0; i < visible.Length; i++)
        {
            if (eventData.pointerPressRaycast.gameObject == visible[i])
            {
                ResourceMgr.instance.PlayFX("SFX_UI_Close");
                Hide();

                return;
            }
        }
    }

    public bool IsActive()
    {
        return visible[0].activeSelf;
    }

    IEnumerator Close(float delay)
    {
        if (delay > 0f)
        {
            yield return new WaitForSecondsRealtime(delay);
        }

        for (int i = 0; i < visible.Length; i++)
        {
            visible[i].SetActive(false);
        }

        UIMgr.instance.RemovePopup(gameObject);
    }
}
