using System.Collections.Generic;
using UnityEngine;

public class EnemyData
{
    class CSV
    {
        public readonly int key;
        public readonly string texture;
        public readonly float hp;
        public readonly float speed;
        public readonly int damage;
        public readonly int coin;
        public readonly float size;
        public readonly int weight;
        public readonly int minRound;

        public CSV(string[] fields)
        {
            int column = 0;

            key = int.Parse(fields[column++]);
            texture = fields[column++];
            hp = float.Parse(fields[column++]);
            speed = float.Parse(fields[column++]);
            damage = int.Parse(fields[column++]);
            coin = int.Parse(fields[column++]);
            size = float.Parse(fields[column++]);
            weight = int.Parse(fields[column++]);
            minRound = int.Parse(fields[column++]);
        }
    }

    static Dictionary<int, CSV> csv = new Dictionary<int, CSV>();

    public static void Clear()
    {
        csv.Clear();
    }

    public static void ADD(string[] fields)
    {
        csv.Add(int.Parse(fields[0]), new CSV(fields));
    }

    public static int GetRandomKey(int round)
    {
        int total = 0;

        foreach (CSV row in csv.Values)
        {
            if (row.weight > 0 && row.minRound <= round)
            {
                total += row.weight;
            }
        }

        int pick = Random.Range(0, total);

        foreach (CSV row in csv.Values)
        {
            if (row.weight <= 0 || row.minRound > round)
            {
                continue;
            }

            if (pick < row.weight)
            {
                return row.key;
            }

            pick -= row.weight;
        }

        return 1;
    }

    public static float GetHp(int key, int round)
    {
        return csv[key].hp * Mathf.Pow(ConstData.GetFloat("EnemyHpGrowth"), round - 1);
    }

    public static float GetSpeed(int key, int round)
    {
        return csv[key].speed * Mathf.Pow(ConstData.GetFloat("EnemySpeedGrowth"), round - 1);
    }

    public static int GetDamage(int key)
    {
        return csv[key].damage;
    }

    public static int GetCoin(int key, int round)
    {
        return Mathf.RoundToInt(csv[key].coin * (1f + (round - 1) * ConstData.GetFloat("CoinDropGrowth")));
    }

    public static float GetSize(int key)
    {
        return csv[key].size;
    }

    public static Sprite GetSprite(int key)
    {
        return ResourceMgr.instance.GetSprite("Enemy", csv[key].texture);
    }
}
