using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UpgradeUIMgr : Popup<UpgradeUIMgr>
{
    [Serializable]
    struct TMP
    {
        public TextMeshProUGUI title;
        public TextMeshProUGUI[] categories;
        public TextMeshProUGUI coin;
        public TextMeshProUGUI name;
        public TextMeshProUGUI level;
        public TextMeshProUGUI desc;
        public TextMeshProUGUI cost;
        public TextMeshProUGUI buy;
        public TextMeshProUGUI select;
    }

    [Serializable]
    struct Btn
    {
        public Button close;
        public Button buy;
    }

    [Serializable]
    struct Img
    {
        public Image icon;
    }

    [Serializable]
    struct Obj
    {
        public GameObject detail;
        public GameObject select;
    }

    [SerializeField] TMP tmp;
    [SerializeField] Btn btn;
    [SerializeField] Img img;
    [SerializeField] Obj obj;

    [SerializeField] RectTransform[] columns;
    [SerializeField] Transform content;
    [SerializeField] Transform lineContent;

    int selectKey;

    public override void Show()
    {
        SystemMgr.instance.SetTimeScale(0f);

        base.Show();
    }

    public override void Hide()
    {
        SystemMgr.instance.SetTimeScale(1f);

        base.Hide();
    }

    public override void SetScreen()
    {
        UIMgr.instance.AddButtonAction(btn.close, Hide, "SFX_UI_Close");
        UIMgr.instance.AddButtonAction(btn.buy, OnBuyClick, "SFX_UI_Click");

        tmp.title.text = CSVMgr.instance.GetString("UPGRADE_TITLE");
        tmp.buy.text = CSVMgr.instance.GetString("UPGRADE_BTN_BUY");
        tmp.select.text = CSVMgr.instance.GetString("UPGRADE_TXT_SELECT");

        for (int i = 0; i < tmp.categories.Length; i++)
        {
            tmp.categories[i].text = CSVMgr.instance.GetString(string.Format("UPGRADE_CATEGORY_{0}", i));
        }

        selectKey = 0;

        Draw();
    }

    void Draw()
    {
        content.DestroyChildren();
        lineContent.DestroyChildren();

        List<int> keys = UpgradeData.GetKeys();

        for (int i = 0; i < keys.Count; i++)
        {
            int parent = UpgradeData.GetParent(keys[i]);

            if (parent == 0)
            {
                continue;
            }

            UpgradeLineObj line = ResourceMgr.instance.GetPrefab("UI", "UpgradeLineObj").GetComponent<UpgradeLineObj>();

            line.transform.SetParent(lineContent);
            line.transform.localScale = Vector3.one;

            line.SetItem(GetPosition(parent) + new Vector2(0f, -118f), GetPosition(keys[i]) + new Vector2(0f, 58f), UpgradeData.GetLevel(parent) > 0);
        }

        for (int i = 0; i < keys.Count; i++)
        {
            UpgradeUIItem item = ResourceMgr.instance.GetPrefab("UI", "UpgradeUIItem").GetComponent<UpgradeUIItem>();

            item.transform.SetParent(content);
            item.transform.localScale = Vector3.one;

            item.SetItem(keys[i], GetPosition(keys[i]), keys[i] == selectKey);
        }

        tmp.coin.text = CSVMgr.instance.GetString("GAME_TXT_COIN", GameMgr.instance.GetCoin());

        SetDetail();
    }

    Vector2 GetPosition(int key)
    {
        return columns[(int)UpgradeData.GetCategory(key)].anchoredPosition + UpgradeData.GetPosition(key);
    }

    void SetDetail()
    {
        obj.detail.SetActive(selectKey != 0);
        obj.select.SetActive(selectKey == 0);

        if (selectKey == 0)
        {
            return;
        }

        bool max = UpgradeData.IsMax(selectKey);
        bool unlocked = UpgradeData.IsUnlocked(selectKey);

        img.icon.sprite = UpgradeData.GetSprite(selectKey);

        tmp.name.text = UpgradeData.GetName(selectKey);
        tmp.level.text = CSVMgr.instance.GetString("UPGRADE_TXT_LEVEL", UpgradeData.GetLevel(selectKey), UpgradeData.GetMaxLevel(selectKey));
        tmp.desc.text = UpgradeData.GetDesc(selectKey);

        if (!unlocked)
        {
            tmp.desc.text = CSVMgr.instance.GetString("UPGRADE_TXT_LOCK");
        }

        tmp.cost.text = max ? CSVMgr.instance.GetString("UPGRADE_TXT_MAX") : CSVMgr.instance.GetString("UPGRADE_TXT_COST", UpgradeData.GetCost(selectKey));

        btn.buy.interactable = unlocked && !max;
    }

    public void Select(int key)
    {
        selectKey = key;

        Draw();
    }

    void OnBuyClick()
    {
        if (!UpgradeData.IsUnlocked(selectKey) || UpgradeData.IsMax(selectKey))
        {
            return;
        }

        if (!GameMgr.instance.UseCoin(UpgradeData.GetCost(selectKey)))
        {
            ToastMgr.instance.Show("TOAST_TXT_NO_COIN");

            return;
        }

        UpgradeData.AddLevel(selectKey);

        ResourceMgr.instance.PlayFX("SFX_Coin");

        GameMgr.instance.RefreshUpgrade();

        Draw();
    }
}
