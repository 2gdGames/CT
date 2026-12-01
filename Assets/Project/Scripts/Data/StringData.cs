using System.Collections.Generic;

public class StringData
{
    static Dictionary<string, string> csv = new Dictionary<string, string>();

    public static void Clear()
    {
        csv.Clear();
    }

    public static void ADD(string[] fields)
    {
        csv[fields[0]] = fields[1].Replace("\\n", "\n");
    }

    public static string GetString(string key)
    {
        if (!csv.ContainsKey(key))
        {
            return key;
        }

        return csv[key];
    }
}
