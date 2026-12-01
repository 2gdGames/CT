using System.Collections.Generic;
using System.Globalization;

public class ConstData
{
    static Dictionary<string, float> csv = new Dictionary<string, float>();

    public static void Clear()
    {
        csv.Clear();
    }

    public static void ADD(string[] fields)
    {
        csv.Add(fields[0], float.Parse(fields[1], CultureInfo.InvariantCulture));
    }

    public static float GetFloat(string key)
    {
        return csv[key];
    }

    public static int GetInt(string key)
    {
        return (int)csv[key];
    }
}
