using DG.Tweening;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] SpriteRenderer spriteRenderer;
    [SerializeField] Transform body;

    float hp;
    float maxHp;
    float speed;
    int damage;
    int coin;
    float size;
    float attackTimer;
    bool isBoss;
    bool isDying;

    public void SetItem(int key, int round, bool isBoss)
    {
        this.isBoss = isBoss;

        maxHp = EnemyData.GetHp(key, round);
        hp = maxHp;
        speed = EnemyData.GetSpeed(key, round);
        damage = EnemyData.GetDamage(key);
        coin = EnemyData.GetCoin(key, round);
        size = EnemyData.GetSize(key);

        spriteRenderer.sprite = EnemyData.GetSprite(key);
        spriteRenderer.sortingOrder = isBoss ? 21 : 20;

        float scale = size / spriteRenderer.sprite.rect.width;

        body.localScale = Vector3.one * scale;
        body.DOScale(new Vector3(scale * 1.08f, scale * 0.92f, 1f), 0.3f).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo).SetLink(gameObject);
    }

    void Update()
    {
        if (isDying || !GameMgr.instance.IsPlaying())
        {
            return;
        }

        Vector3 toTurret = -transform.position;
        float stop = ConstData.GetFloat("TurretRadius") + size * 0.35f;

        if (toTurret.magnitude > stop)
        {
            transform.position += toTurret.normalized * speed * Time.deltaTime;
            spriteRenderer.flipX = toTurret.x < 0f;

            return;
        }

        attackTimer -= Time.deltaTime;

        if (attackTimer > 0f)
        {
            return;
        }

        attackTimer = ConstData.GetFloat("EnemyAttackInterval");

        transform.DOComplete();
        transform.DOPunchPosition(toTurret.normalized * 25f, 0.2f, 4).SetLink(gameObject);

        GameMgr.instance.Damaged(damage);
    }

    public void Hit(float damage)
    {
        if (isDying)
        {
            return;
        }

        hp -= damage;

        spriteRenderer.DOComplete();
        spriteRenderer.color = new Color(1f, 0.55f, 0.55f);
        spriteRenderer.DOColor(Color.white, 0.12f).SetLink(gameObject);

        ResourceMgr.instance.PlayFX("SFX_Hit");

        if (isBoss)
        {
            GameUIMgr.instance.UpdateBoss();
        }

        if (hp <= 0f)
        {
            isDying = true;

            GameMgr.instance.KillEnemy(this);
        }
    }

    public float GetHpRatio()
    {
        return Mathf.Max(0f, hp / maxHp);
    }

    public float GetSize()
    {
        return size;
    }

    public int GetCoin()
    {
        return coin;
    }

    public bool IsDying()
    {
        return isDying;
    }
}
