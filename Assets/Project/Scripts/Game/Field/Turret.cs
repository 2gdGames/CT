using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;

public class Turret : MonoBehaviour
{
    [SerializeField] SpriteRenderer spriteRenderer;
    [SerializeField] Sprite[] sprites;
    [SerializeField] Transform body;
    [SerializeField] Transform range;

    int ammo;
    int shotCount;
    float attackTimer;
    float autoLoadTimer;
    float rushTime;

    void Start()
    {
        UpdateRange();
    }

    void Update()
    {
        if (!GameMgr.instance.IsPlaying())
        {
            return;
        }

        rushTime -= Time.deltaTime;
        spriteRenderer.color = IsRush() ? new Color(1f, 0.75f, 0.5f) : Color.white;

        ProcessAutoLoad();
        ProcessAttack();
    }

    public int GetAmmo()
    {
        return ammo;
    }

    public int GetMagazine()
    {
        return (int)UpgradeData.GetValue(UpgradeType.Magazine, ConstData.GetFloat("TurretMagazine"));
    }

    float GetRange()
    {
        return UpgradeData.GetValue(UpgradeType.Range, ConstData.GetFloat("TurretRange"));
    }

    float GetAttackInterval()
    {
        float interval = UpgradeData.GetValue(UpgradeType.AttackSpeed, ConstData.GetFloat("TurretAttackInterval"));

        if (IsRush())
        {
            interval /= ConstData.GetFloat("RushMultiplier");
        }

        return interval;
    }

    bool IsRush()
    {
        return rushTime > 0f;
    }

    public void Load()
    {
        int magazine = GetMagazine();

        if (ammo >= magazine)
        {
            ToastMgr.instance.Show("TOAST_TXT_FULL");

            return;
        }

        int count = 1 + (int)UpgradeData.GetValue(UpgradeType.LoadMulti, 0f);

        count = Mathf.Min(count, magazine - ammo, GameMgr.instance.GetCoin());

        if (count <= 0)
        {
            ToastMgr.instance.Show("TOAST_TXT_NO_COIN");

            return;
        }

        GameMgr.instance.UseCoin(count);

        ammo += count;

        Punch(0.15f);

        ResourceMgr.instance.PlayFX("SFX_Load");

        GameUIMgr.instance.UpdateAmmo();
    }

    void ProcessAutoLoad()
    {
        if (UpgradeData.GetLevel(UpgradeType.AutoLoad) == 0)
        {
            return;
        }

        autoLoadTimer -= Time.deltaTime;

        if (autoLoadTimer > 0f)
        {
            return;
        }

        autoLoadTimer = UpgradeData.GetValue(UpgradeType.AutoLoad, 0f);

        if (ammo < GetMagazine() && GameMgr.instance.UseCoin(1))
        {
            ammo++;

            GameUIMgr.instance.UpdateAmmo();
        }
    }

    void ProcessAttack()
    {
        attackTimer -= Time.deltaTime;

        if (attackTimer > 0f || ammo <= 0)
        {
            return;
        }

        if (!Fire())
        {
            return;
        }

        attackTimer = GetAttackInterval();

        ammo--;
        shotCount++;

        int subAttack = (int)UpgradeData.GetValue(UpgradeType.SubAttack, 0f);

        if (subAttack > 0 && shotCount % subAttack == 0)
        {
            DOVirtual.DelayedCall(0.12f, () => Fire()).SetLink(gameObject);
        }

        GameUIMgr.instance.UpdateAmmo();
    }

    bool Fire()
    {
        int count = (int)UpgradeData.GetValue(UpgradeType.MultiTarget, 1f);
        List<Enemy> targets = GameMgr.instance.GetTargets(transform.position, GetRange(), count);

        if (targets.Count == 0)
        {
            return false;
        }

        float damage = UpgradeData.GetValue(UpgradeType.Damage, ConstData.GetFloat("TurretDamage"));
        bool pierce = UpgradeData.GetLevel(UpgradeType.Pierce) > 0;

        SetDirection(targets[0].transform.position - transform.position);

        for (int i = 0; i < targets.Count; i++)
        {
            Vector3 direction = (targets[i].transform.position - transform.position).normalized;

            Bullet bullet = ResourceMgr.instance.GetPrefab("Game", "Bullet").GetComponent<Bullet>();

            bullet.transform.SetParent(GameMgr.instance.GetBaseBullet());
            bullet.transform.localScale = Vector3.one;
            bullet.transform.position = transform.position + new Vector3(0f, 8f, 0f) + direction * 60f;

            bullet.SetItem(targets[i], damage, pierce, GetRange());
        }

        Punch(0.08f);

        ResourceMgr.instance.PlayFX("SFX_Shot");

        return true;
    }

    void SetDirection(Vector3 direction)
    {
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        int index = Mathf.RoundToInt(angle / 45f);

        spriteRenderer.sprite = sprites[(index % 8 + 8) % 8];
    }

    void Punch(float strength)
    {
        body.DOComplete();
        body.DOPunchScale(Vector3.one * strength, 0.15f, 6);
    }

    public void PlayHurt()
    {
        spriteRenderer.DOComplete();
        spriteRenderer.DOColor(new Color(1f, 0.4f, 0.4f), 0.08f).SetLoops(2, LoopType.Yoyo);

        Punch(-0.12f);
    }

    public void StartRush(float duration)
    {
        rushTime = duration;

        Punch(0.25f);
    }

    public void ResetTurret()
    {
        ammo = 0;
        shotCount = 0;
        rushTime = 0f;

        GameUIMgr.instance.UpdateAmmo();
    }

    public void UpdateRange()
    {
        float size = range.GetComponent<SpriteRenderer>().sprite.rect.width;

        range.localScale = Vector3.one * (GetRange() * 2f / size);
    }
}
