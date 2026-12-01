using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UpgradeUIItem : MonoBehaviour
{
    [Serializable]
    struct TMP
    {
        public TextMeshProUGUI level;
        public TextMeshProUGUI cost;
    }

    [Serializable]
    struct Btn
    {
        public Button item;
    }

    [Serializable]
    struct Img
    {
        public Image icon;
    }

    [Serializable]
    struct Obj
    {
        public GameObject select;
        public GameObject locked;
    }

    [SerializeField] TMP tmp;
    [SerializeField] Btn btn;
    [SerializeField] Img img;
    [SerializeField] Obj obj;

    public void SetItem(int key, Vector2 position, bool selected)
    {
        ((RectTransform)transform).anchoredPosition = position;

        bool unlocked = UpgradeData.IsUnlocked(key);
        bool max = UpgradeData.IsMax(key);

        img.icon.sprite = UpgradeData.GetSprite(key);
        img.icon.color = unlocked ? Color.white : new Color(0.45f, 0.45f, 0.45f);

        tmp.level.text = CSVMgr.instance.GetString("UPGRADE_TXT_LEVEL", UpgradeData.GetLevel(key), UpgradeData.GetMaxLevel(key));
        tmp.cost.text = max ? CSVMgr.instance.GetString("UPGRADE_TXT_MAX") : CSVMgr.instance.GetString("UPGRADE_TXT_COST", UpgradeData.GetCost(key));
        tmp.cost.color = !max && UpgradeData.GetCost(key) > GameMgr.instance.GetCoin() ? new Color(1f, 0.45f, 0.4f) : new Color(1f, 0.87f, 0.35f);

        obj.select.SetActive(selected);
        obj.locked.SetActive(!unlocked);

        UIMgr.instance.AddButtonAction(btn.item, () => OnItemClick(key), "SFX_UI_Click");
    }

    void OnItemClick(int key)
    {
        UpgradeUIMgr.instance.Select(key);
    }
}
