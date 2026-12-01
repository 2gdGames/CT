using System.Collections;
using TMPro;
using UnityEngine;

public class ToastMgr : Popup<ToastMgr>
{
    [SerializeField] TextMeshProUGUI tmp;

    public void Show(string message, params object[] parameters)
    {
        tmp.text = CSVMgr.instance.GetString(message, parameters);

        StopCoroutine("HideDelay");

        base.Show();

        StartCoroutine("HideDelay");
    }

    IEnumerator HideDelay()
    {
        yield return new WaitForSecondsRealtime(1.5f);

        Hide();
    }
}
