using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

public class UpgradeData
{
    class CSV
    {
        public readonly int key;
        public readonly UpgradeCategory category;
        public readonly int parent;
        public readonly string texture;
        public readonly Vector2 position;
        public readonly int[] cost;
        public readonly float[] value;

        public CSV(string[] fields)
        {
            int column = 0;

            key = int.Parse(fields[column++]);
            category = (UpgradeCategory)int.Parse(fields[column++]);
            parent = int.Parse(fields[column++]);
            texture = fields[column++];
            position = new Vector2(float.Parse(fields[column++]), float.Parse(fields[column++]));

            string[] costs = fields[column++].Split(';');
            cost = new int[costs.Length];

            for (int i = 0; i < costs.Length; i++)
            {
                cost[i] = int.Parse(costs[i]);
            }

            string[] values = fields[column++].Split(';');
            value = new float[values.Length];

            for (int i = 0; i < values.Length; i++)
            {
                value[i] = float.Parse(values[i], CultureInfo.InvariantCulture);
            }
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

    public static List<int> GetKeys()
    {
        return new List<int>(csv.Keys);
    }

    public static UpgradeCategory GetCategory(int key)
    {
        return csv[key].category;
    }

    public static int GetParent(int key)
    {
        return csv[key].parent;
    }

    public static Vector2 GetPosition(int key)
    {
        return csv[key].position;
    }

    public static int GetMaxLevel(int key)
    {
        return csv[key].cost.Length;
    }

    public static int GetCost(int key)
    {
        return csv[key].cost[GetLevel(key)];
    }

    public static float GetNextValue(int key)
    {
        return csv[key].value[GetLevel(key)];
    }

    public static string GetName(int key)
    {
        return CSVMgr.instance.GetString(string.Format("UPGRADE_NAME_{0}", key));
    }

    public static string GetDesc(int key)
    {
        int index = Mathf.Min(GetLevel(key), GetMaxLevel(key) - 1);

        return CSVMgr.instance.GetString(string.Format("UPGRADE_DESC_{0}", key), csv[key].value[index]);
    }

    public static Sprite GetSprite(int key)
    {
        return ResourceMgr.instance.GetSprite("Upgrade", csv[key].texture);
    }

    static Dictionary<int, int> data = new Dictionary<int, int>();

    public static void Reset()
    {
        data.Clear();

        foreach (int key in csv.Keys)
        {
            data.Add(key, 0);
        }
    }

    public static int GetLevel(int key)
    {
        return data[key];
    }

    public static int GetLevel(UpgradeType type)
    {
        return data[(int)type];
    }

    public static void AddLevel(int key)
    {
        data[key]++;
    }

    public static bool IsMax(int key)
    {
        return data[key] >= GetMaxLevel(key);
    }

    public static bool IsUnlocked(int key)
    {
        int parent = csv[key].parent;

        return parent == 0 || data[parent] > 0;
    }

    public static float GetValue(UpgradeType type, float baseValue)
    {
        int level = data[(int)type];

        if (level == 0)
        {
            return baseValue;
        }

        return csv[(int)type].value[level - 1];
    }
}
