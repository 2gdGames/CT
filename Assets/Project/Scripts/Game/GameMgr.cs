using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class GameMgr : Singleton<GameMgr>
{
    [SerializeField] Camera mainCamera;
    [SerializeField] Turret turret;
    [SerializeField] Transform baseEnemy;
    [SerializeField] Transform baseCoin;
    [SerializeField] Transform baseBullet;
    [SerializeField] Transform baseEffect;

    List<Enemy> enemies = new List<Enemy>();
    List<Coin> coins = new List<Coin>();
    Enemy boss;

    bool playing;
    int round;
    float roundTime;
    float spawnTimer;
    float coinSpawnTimer;
    float interestTimer;
    int coin;
    float[] skillCooldowns = new float[2];

    void Start()
    {
        coin = ConstData.GetInt("StartCoin");
        interestTimer = ConstData.GetFloat("InterestInterval");

        GameUIMgr.instance.Show();

        StartRound(1);
    }

    void Update()
    {
        if (!playing || Time.timeScale == 0f)
        {
            return;
        }

        ProcessInput();
        ProcessRound();
        ProcessSpawn();
        ProcessCoinSpawn();
        ProcessInterest();
        ProcessSkill();
    }

    public bool IsPlaying()
    {
        return playing && Time.timeScale > 0f;
    }

    #region 라운드

    void StartRound(int round)
    {
        this.round = round;

        roundTime = ConstData.GetFloat("RoundTime");
        spawnTimer = 0.5f;
        playing = true;

        if (IsBossRound())
        {
            SpawnEnemy(ConstData.GetInt("BossKey"));

            ToastMgr.instance.Show("TOAST_TXT_BOSS_ROUND_START", round);
        }
        else
        {
            ToastMgr.instance.Show("TOAST_TXT_ROUND_START", round);
        }

        ResourceMgr.instance.PlayFX("SFX_Round");

        GameUIMgr.instance.UpdateRound();
    }

    void ProcessRound()
    {
        roundTime -= Time.deltaTime;

        if (roundTime <= 0f)
        {
            StartRound(round + 1);
        }
    }

    public int GetRound()
    {
        return round;
    }

    public float GetRoundTime()
    {
        return roundTime;
    }

    public bool IsBossRound()
    {
        return round % ConstData.GetInt("BossRoundInterval") == 0;
    }

    #endregion

    #region 적

    void ProcessSpawn()
    {
        spawnTimer -= Time.deltaTime;

        if (spawnTimer > 0f)
        {
            return;
        }

        spawnTimer = GetSpawnInterval();

        SpawnEnemy(EnemyData.GetRandomKey(round));
    }

    float GetSpawnInterval()
    {
        float interval = ConstData.GetFloat("SpawnInterval") * Mathf.Pow(ConstData.GetFloat("SpawnIntervalDecay"), round - 1);

        interval = Mathf.Max(ConstData.GetFloat("SpawnIntervalMin"), interval);

        if (IsBossRound())
        {
            interval /= ConstData.GetFloat("BossRoundNormalRatio");
        }

        return interval;
    }

    void SpawnEnemy(int key)
    {
        bool isBoss = key == ConstData.GetInt("BossKey");
        float angle = Random.Range(0f, Mathf.PI * 2f);
        float width = mainCamera.orthographicSize * mainCamera.aspect + 100f;
        float height = mainCamera.orthographicSize + 100f;

        Enemy enemy = ResourceMgr.instance.GetPrefab("Game", "Enemy").GetComponent<Enemy>();

        enemy.transform.SetParent(baseEnemy);
        enemy.transform.localScale = Vector3.one;
        enemy.transform.position = new Vector3(Mathf.Cos(angle) * width, Mathf.Sin(angle) * height, 0f);

        enemy.SetItem(key, round, isBoss);

        enemies.Add(enemy);

        if (isBoss)
        {
            boss = enemy;

            GameUIMgr.instance.UpdateBoss();
        }
    }

    public List<Enemy> GetTargets(Vector3 position, float range, int count)
    {
        List<Enemy> targets = new List<Enemy>();

        for (int i = 0; i < enemies.Count; i++)
        {
            if (Vector3.Distance(position, enemies[i].transform.position) - enemies[i].GetSize() * 0.5f <= range)
            {
                targets.Add(enemies[i]);
            }
        }

        targets.Sort((a, b) => Vector3.Distance(position, a.transform.position).CompareTo(Vector3.Distance(position, b.transform.position)));

        if (targets.Count > count)
        {
            targets.RemoveRange(count, targets.Count - count);
        }

        return targets;
    }

    public Enemy GetHitEnemy(Vector3 position, float radius, List<Enemy> exclude)
    {
        for (int i = 0; i < enemies.Count; i++)
        {
            if (exclude.Contains(enemies[i]))
            {
                continue;
            }

            if (Vector3.Distance(position, enemies[i].transform.position) <= radius + enemies[i].GetSize() * 0.4f)
            {
                return enemies[i];
            }
        }

        return null;
    }

    public void KillEnemy(Enemy enemy)
    {
        enemies.Remove(enemy);

        int count = enemy.GetCoin();

        if (Random.value * 100f < UpgradeData.GetValue(UpgradeType.KillBonus, 0f))
        {
            count++;
        }

        for (int i = 0; i < count; i++)
        {
            Vector3 offset = Random.insideUnitCircle * (30f + count * 6f);

            SpawnCoin(enemy.transform.position, enemy.transform.position + offset);
        }

        PlayEffect(enemy.transform.position, false, new Color(1f, 0.95f, 0.8f), enemy.GetSize() * 1.6f);

        if (enemy == boss)
        {
            boss = null;

            Shake(0.4f, 25f);

            GameUIMgr.instance.UpdateBoss();
        }

        Destroy(enemy.gameObject);
    }

    public float GetBossHpRatio()
    {
        if (boss == null)
        {
            return 0f;
        }

        return boss.GetHpRatio();
    }

    public bool HasBoss()
    {
        return boss != null;
    }

    #endregion

    #region 동전

    void ProcessCoinSpawn()
    {
        coinSpawnTimer -= Time.deltaTime;

        if (coinSpawnTimer > 0f)
        {
            return;
        }

        coinSpawnTimer = UpgradeData.GetValue(UpgradeType.CoinSpawn, ConstData.GetFloat("CoinSpawnInterval"));

        if (coins.Count >= ConstData.GetInt("MaxFieldCoin"))
        {
            return;
        }

        Vector3 position = Vector3.zero;

        while (position.magnitude < 160f)
        {
            position = new Vector3(Random.Range(-0.5f, 0.5f) * ConstData.GetFloat("MapWidth"), Random.Range(-0.5f, 0.5f) * ConstData.GetFloat("MapHeight"), 0f);
        }

        SpawnCoin(position, position);
    }

    void SpawnCoin(Vector3 from, Vector3 to)
    {
        Coin item = ResourceMgr.instance.GetPrefab("Game", "Coin").GetComponent<Coin>();

        item.transform.SetParent(baseCoin);
        item.transform.localScale = Vector3.one;

        item.SetItem(from, to);

        coins.Add(item);
    }

    void PickCoin(Vector3 position)
    {
        Coin target = GetNearestCoin(position, ConstData.GetFloat("ClickRadius"));

        if (target == null)
        {
            return;
        }

        CollectCoin(target);

        int extra = (int)UpgradeData.GetValue(UpgradeType.Pickup, 0f);

        for (int i = 0; i < extra; i++)
        {
            Coin near = GetNearestCoin(target.transform.position, ConstData.GetFloat("PickupRadius"));

            if (near == null)
            {
                break;
            }

            CollectCoin(near);
        }
    }

    Coin GetNearestCoin(Vector3 position, float radius)
    {
        Coin nearest = null;
        float nearestDistance = radius;

        for (int i = 0; i < coins.Count; i++)
        {
            float distance = Vector3.Distance(position, coins[i].transform.position);

            if (distance <= nearestDistance)
            {
                nearest = coins[i];
                nearestDistance = distance;
            }
        }

        return nearest;
    }

    void CollectCoin(Coin item)
    {
        coins.Remove(item);

        item.Collect();

        AddCoin(1);

        ResourceMgr.instance.PlayFX("SFX_Coin");
    }

    void ProcessMagnet(Vector3 position)
    {
        float radius = UpgradeData.GetValue(UpgradeType.MagnetRange, ConstData.GetFloat("MagnetRadius"));

        for (int i = coins.Count - 1; i >= 0; i--)
        {
            if (Vector3.Distance(position, coins[i].transform.position) <= radius)
            {
                CollectCoin(coins[i]);
            }
        }
    }

    public int GetCoin()
    {
        return coin;
    }

    public void AddCoin(int value)
    {
        coin += value;

        GameUIMgr.instance.UpdateCoin();
    }

    public bool UseCoin(int value)
    {
        if (coin < value)
        {
            return false;
        }

        coin -= value;

        GameUIMgr.instance.UpdateCoin();

        return true;
    }

    void ProcessInterest()
    {
        interestTimer -= Time.deltaTime;

        if (interestTimer > 0f)
        {
            return;
        }

        interestTimer = ConstData.GetFloat("InterestInterval");

        int gain = Mathf.FloorToInt(coin * UpgradeData.GetValue(UpgradeType.Interest, ConstData.GetFloat("InterestRate")) / 100f);

        if (gain <= 0)
        {
            return;
        }

        AddCoin(gain);

        GameUIMgr.instance.ShowInterest(gain);
    }

    #endregion

    #region 입력

    void ProcessInput()
    {
        Vector3 position = mainCamera.ScreenToWorldPoint(Mouse.current.position.ReadValue());

        position.z = 0f;

        if (UpgradeData.GetLevel(UpgradeType.Magnet) > 0)
        {
            ProcessMagnet(position);
        }

        if (EventSystem.current.IsPointerOverGameObject())
        {
            return;
        }

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            PickCoin(position);
        }

        if (Mouse.current.rightButton.wasPressedThisFrame && Vector3.Distance(position, turret.transform.position) <= ConstData.GetFloat("TurretRadius") * 1.5f)
        {
            turret.Load();
        }
    }

    #endregion

    #region 스킬

    void ProcessSkill()
    {
        for (int i = 0; i < skillCooldowns.Length; i++)
        {
            skillCooldowns[i] = Mathf.Max(0f, skillCooldowns[i] - Time.deltaTime);
        }

        if (Keyboard.current.digit1Key.wasPressedThisFrame)
        {
            UseSkill(SkillType.Rush);
        }

        if (Keyboard.current.digit2Key.wasPressedThisFrame)
        {
            UseSkill(SkillType.Hammer);
        }
    }

    public void UseSkill(SkillType type)
    {
        if (!IsPlaying() || !IsSkillLearned(type) || skillCooldowns[(int)type] > 0f)
        {
            return;
        }

        switch (type)
        {
            case SkillType.Rush:
                turret.StartRush(UpgradeData.GetValue(UpgradeType.Rush, 0f));

                skillCooldowns[(int)type] = ConstData.GetFloat("RushCooldown");
                break;
            case SkillType.Hammer:
                if (!UseCoin(ConstData.GetInt("HammerCost")))
                {
                    ToastMgr.instance.Show("TOAST_TXT_NO_COIN");

                    return;
                }

                Hammer();

                skillCooldowns[(int)type] = ConstData.GetFloat("HammerCooldown");
                break;
        }
    }

    void Hammer()
    {
        float radius = ConstData.GetFloat("HammerRadius");
        float damage = UpgradeData.GetValue(UpgradeType.Hammer, 0f);
        List<Enemy> targets = GetTargets(turret.transform.position, radius, enemies.Count);

        for (int i = 0; i < targets.Count; i++)
        {
            targets[i].Hit(damage);
        }

        PlayEffect(turret.transform.position, true, new Color(1f, 0.85f, 0.3f), radius * 2f);

        Shake(0.35f, 30f);

        ResourceMgr.instance.PlayFX("SFX_Hammer");
    }

    public bool IsSkillLearned(SkillType type)
    {
        return UpgradeData.GetLevel(type == SkillType.Rush ? UpgradeType.Rush : UpgradeType.Hammer) > 0;
    }

    public float GetSkillCooldownRatio(SkillType type)
    {
        float max = ConstData.GetFloat(type == SkillType.Rush ? "RushCooldown" : "HammerCooldown");

        return skillCooldowns[(int)type] / max;
    }

    #endregion

    #region 피격·패배

    public void Damaged(int damage)
    {
        if (!playing)
        {
            return;
        }

        if (Random.value * 100f < UpgradeData.GetValue(UpgradeType.Dodge, 0f))
        {
            ShowFloatText(turret.transform.position, "MISS", new Color(0.6f, 0.9f, 1f));

            ResourceMgr.instance.PlayFX("SFX_Dodge");

            return;
        }

        if (coin <= 0)
        {
            Defeat();

            return;
        }

        coin = Mathf.Max(0, coin - damage);

        GameUIMgr.instance.UpdateCoin();

        ShowFloatText(turret.transform.position, string.Format("-{0}", damage), new Color(1f, 0.4f, 0.35f));

        turret.PlayHurt();

        Shake(0.15f, 10f);

        ResourceMgr.instance.PlayFX("SFX_Hurt");
    }

    void Defeat()
    {
        playing = false;

        int restartRound = Mathf.Max(1, round - 1);

        ClearField();

        ResourceMgr.instance.PlayFX("SFX_Defeat");

        OneButtonMgr.instance.Show(OnDefeatClose, "MSG_TXT_DEFEAT", restartRound);
    }

    void OnDefeatClose(object[] parameters)
    {
        coin = ConstData.GetInt("StartCoin");
        interestTimer = ConstData.GetFloat("InterestInterval");

        for (int i = 0; i < skillCooldowns.Length; i++)
        {
            skillCooldowns[i] = 0f;
        }

        turret.ResetTurret();

        GameUIMgr.instance.UpdateCoin();

        StartRound((int)parameters[0]);
    }

    void ClearField()
    {
        baseEnemy.DestroyChildren();
        baseCoin.DestroyChildren();
        baseBullet.DestroyChildren();

        enemies.Clear();
        coins.Clear();
        boss = null;

        GameUIMgr.instance.UpdateBoss();
    }

    #endregion

    #region 연출

    public Transform GetBaseBullet()
    {
        return baseBullet;
    }

    public void PlayEffect(Vector3 position, bool ring, Color color, float size)
    {
        EffectObj effect = ResourceMgr.instance.GetEffect("Game", "EffectObj").GetComponent<EffectObj>();

        effect.transform.SetParent(baseEffect);
        effect.transform.position = position;

        effect.SetItem(ring, color, size);
    }

    void ShowFloatText(Vector3 position, string text, Color color)
    {
        FloatTextObj floatText = ResourceMgr.instance.GetEffect("Game", "FloatTextObj").GetComponent<FloatTextObj>();

        floatText.transform.SetParent(baseEffect);
        floatText.transform.position = position + new Vector3(0f, 90f, 0f);

        floatText.SetItem(text, color);
    }

    void Shake(float duration, float strength)
    {
        mainCamera.transform.DOComplete();
        mainCamera.transform.DOShakePosition(duration, strength, 20);
    }

    public void RefreshUpgrade()
    {
        turret.UpdateRange();

        GameUIMgr.instance.UpdateAmmo();
        GameUIMgr.instance.UpdateSkill();
    }

    #endregion
}
