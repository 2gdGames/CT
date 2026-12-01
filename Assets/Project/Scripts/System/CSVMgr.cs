using UnityEngine;

public class CSVMgr : Singleton<CSVMgr>
{
    static readonly string[] CSVList = { "StringData", "ConstData", "EnemyData", "UpgradeData" };

    public void LoadCSV()
    {
        for (int i = 0; i < CSVList.Length; i++)
        {
            TextAsset textAsset = Resources.Load<TextAsset>(string.Format("CSV/{0}", CSVList[i]));
            string[] lines = textAsset.text.Split(new char[] { '\r', '\n' }, System.StringSplitOptions.RemoveEmptyEntries);

            LoadCSV(CSVList[i], lines);
        }
    }

    void LoadCSV(string csvName, string[] lines)
    {
        switch (csvName)
        {
            case "StringData":
                StringData.Clear();

                for (int i = 1; i < lines.Length; i++)
                {
                    StringData.ADD(lines[i].Split(new char[] { ',' }, 2));
                }
                break;
            case "ConstData":
                ConstData.Clear();

                for (int i = 1; i < lines.Length; i++)
                {
                    ConstData.ADD(lines[i].Split(','));
                }
                break;
            case "EnemyData":
                EnemyData.Clear();

                for (int i = 1; i < lines.Length; i++)
                {
                    EnemyData.ADD(lines[i].Split(','));
                }
                break;
            case "UpgradeData":
                UpgradeData.Clear();

                for (int i = 1; i < lines.Length; i++)
                {
                    UpgradeData.ADD(lines[i].Split(','));
                }

                UpgradeData.Reset();
                break;
        }
    }

    public string GetString(string key, params object[] parameters)
    {
        return string.Format(StringData.GetString(key), parameters);
    }
}
