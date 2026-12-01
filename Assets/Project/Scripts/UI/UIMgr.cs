using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class UIMgr : Singleton<UIMgr>
{
    List<GameObject> popups = new List<GameObject>();

    void Update()
    {
        if (!Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            return;
        }

        for (int i = popups.Count - 1; i >= 0; i--)
        {
            if (popups[i] == null)
            {
                popups.RemoveAt(i);
            }
        }

        if (popups.Count >= 1)
        {
            popups[popups.Count - 1].SendMessage("PressBack");
        }
    }

    public void AddPopup(GameObject popup)
    {
        if (!popups.Contains(popup))
        {
            popups.Add(popup);
        }
    }

    public void RemovePopup(GameObject popup)
    {
        popups.Remove(popup);
    }

    public void AddButtonAction(Button button, UnityAction action, string sound, bool tween = true)
    {
        button.onClick.RemoveAllListeners();

        button.onClick.AddListener(delegate
        {
            if (!string.IsNullOrEmpty(sound))
            {
                ResourceMgr.instance.PlayFX(sound);
            }

            if (tween)
            {
                button.transform.DOKill();
                button.transform.localScale = Vector3.one;
                button.transform.DOScale(1.05f, 0.08f).SetUpdate(true).SetLoops(2, LoopType.Yoyo);
            }
        });

        button.onClick.AddListener(action);
    }

    public int GetPopupCnt()
    {
        return popups.Count;
    }
}
