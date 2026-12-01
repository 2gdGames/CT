using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class OneButtonMgr : Popup<OneButtonMgr>
{
    [Serializable]
    struct TMP
    {
        public TextMeshProUGUI title;
        public TextMeshProUGUI info;
        public TextMeshProUGUI close;
    }

    [Serializable]
    struct Btn
    {
        public Button close;
    }

    [SerializeField] TMP tmp;
    [SerializeField] Btn btn;

    Action<object[]> onFinished;
    object[] parameters;

    public void Show(Action<object[]> onFinished, string info, params object[] parameters)
    {
        this.onFinished = onFinished;
        this.parameters = parameters;

        UIMgr.instance.AddButtonAction(btn.close, OnCloseClick, "SFX_UI_Close");

        tmp.title.text = CSVMgr.instance.GetString("MSG_TITLE");
        tmp.info.text = CSVMgr.instance.GetString(info, parameters);
        tmp.close.text = CSVMgr.instance.GetString("COMMON_BTN_CONFIRM");

        base.Show();
    }

    public override void Hide()
    {
        base.Hide();

        if (onFinished != null)
        {
            Action<object[]> action = onFinished;

            onFinished = null;
            action(parameters);
        }
    }

    void OnCloseClick()
    {
        Hide();
    }
}
