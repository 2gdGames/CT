using System;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameUIMgr : Popup<GameUIMgr>
{
    [Serializable]
    struct TMP
    {
        public TextMeshProUGUI coin;
        public TextMeshProUGUI round;
        public TextMeshProUGUI time;
        public TextMeshProUGUI ammo;
        public TextMeshProUGUI upgrade;
        public TextMeshProUGUI interest;
    }

    [Serializable]
    struct Btn
    {
        public Button upgrade;
        public Button[] skills;
    }

    [Serializable]
    struct Img
    {
        public Image[] cooldowns;
    }

    [Serializable]
    struct Obj
    {
        public GameObject boss;
    }

    [SerializeField] TMP tmp;
    [SerializeField] Btn btn;
    [SerializeField] Img img;
    [SerializeField] Obj obj;

    [SerializeField] Slider bossHp;
    [SerializeField] Turret turret;

    void Update()
    {
        if (!IsActive())
        {
            return;
        }

        tmp.time.text = CSVMgr.instance.GetString("GAME_TXT_TIME", Mathf.CeilToInt(GameMgr.instance.GetRoundTime()));

        for (int i = 0; i < img.cooldowns.Length; i++)
        {
            img.cooldowns[i].fillAmount = GameMgr.instance.GetSkillCooldownRatio((SkillType)i);
        }
    }

    public override void SetScreen()
    {
        UIMgr.instance.AddButtonAction(btn.upgrade, OnUpgradeClick, "SFX_UI_Click");

        for (int i = 0; i < btn.skills.Length; i++)
        {
            SkillType type = (SkillType)i;
            UIMgr.instance.AddButtonAction(btn.skills[i], () => GameMgr.instance.UseSkill(type), null);
        }

        tmp.upgrade.text = CSVMgr.instance.GetString("GAME_BTN_UPGRADE");
        tmp.interest.text = "";

        UpdateCoin();
        UpdateRound();
        UpdateAmmo();
        UpdateSkill();
        UpdateBoss();
    }

    public void UpdateCoin()
    {
        tmp.coin.text = CSVMgr.instance.GetString("GAME_TXT_COIN", GameMgr.instance.GetCoin());

        tmp.coin.transform.DOComplete();
        tmp.coin.transform.DOPunchScale(Vector3.one * 0.15f, 0.15f, 4).SetUpdate(true);
    }

    public void UpdateRound()
    {
        string key = GameMgr.instance.IsBossRound() ? "GAME_TXT_BOSS_ROUND" : "GAME_TXT_ROUND";

        tmp.round.text = CSVMgr.instance.GetString(key, GameMgr.instance.GetRound());
    }

    public void UpdateAmmo()
    {
        tmp.ammo.text = CSVMgr.instance.GetString("GAME_TXT_AMMO", turret.GetAmmo(), turret.GetMagazine());
    }

    public void UpdateSkill()
    {
        for (int i = 0; i < btn.skills.Length; i++)
        {
            btn.skills[i].gameObject.SetActive(GameMgr.instance.IsSkillLearned((SkillType)i));
        }
    }

    public void UpdateBoss()
    {
        obj.boss.SetActive(GameMgr.instance.HasBoss());

        bossHp.value = GameMgr.instance.GetBossHpRatio();
    }

    public void ShowInterest(int gain)
    {
        tmp.interest.text = CSVMgr.instance.GetString("TOAST_TXT_INTEREST", gain);

        tmp.interest.DOKill();
        tmp.interest.transform.DOComplete();

        tmp.interest.alpha = 1f;
        tmp.interest.transform.DOPunchScale(Vector3.one * 0.3f, 0.3f, 4);
        tmp.interest.DOFade(0f, 0.6f).SetDelay(0.8f);
    }

    void OnUpgradeClick()
    {
        UpgradeUIMgr.instance.Show();
    }
}
