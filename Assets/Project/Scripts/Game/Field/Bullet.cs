using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    Enemy target;
    Vector3 direction;
    float damage;
    bool pierce;
    float speed;
    float lifeTime;
    List<Enemy> hits = new List<Enemy>();

    public void SetItem(Enemy target, float damage, bool pierce, float range)
    {
        this.target = target;
        this.damage = damage;
        this.pierce = pierce;

        speed = ConstData.GetFloat("BulletSpeed");
        lifeTime = range * 1.5f / speed;
        direction = (target.transform.position - transform.position).normalized;
    }

    void Update()
    {
        if (!GameMgr.instance.IsPlaying())
        {
            return;
        }

        if (!pierce && target != null && !target.IsDying())
        {
            direction = (target.transform.position - transform.position).normalized;
        }

        transform.position += direction * speed * Time.deltaTime;
        lifeTime -= Time.deltaTime;

        if (lifeTime <= 0f)
        {
            Destroy(gameObject);

            return;
        }

        Enemy enemy = GameMgr.instance.GetHitEnemy(transform.position, 12f, hits);

        if (enemy == null)
        {
            return;
        }

        hits.Add(enemy);

        enemy.Hit(damage);

        GameMgr.instance.PlayEffect(transform.position, false, new Color(1f, 0.9f, 0.5f), 50f);

        if (!pierce)
        {
            Destroy(gameObject);
        }
    }
}
