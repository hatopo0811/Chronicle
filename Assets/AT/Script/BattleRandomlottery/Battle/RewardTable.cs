using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

//報酬Tableでアイテムを獲得するクラス
public class RewardTable : MonoBehaviour
{
    // アイテムのデータ
    private Dictionary<int, string> TableInfo;

    // ドロップ確率
    private Dictionary<int, float> TableDict;

    // アイテム管理クラス
    [SerializeField]
    private RewardTableManager _rewardTableManager;
    //バトルメンバー抽選

    

    private float TableA = 0.30f;
    private float TableB = 0.24f;
    private float TableC = 0.25f;
    private float TableD = 0.17f;  
    private float TableE = 0.02f;  
  



   

    // ドロップ抽選
    public void GetTable()
    {
        InitializeDicts();

        int TableId = Choose();

        if (TableId != 0)
        {
            // RewardTableManagerの処理を呼び出す
            _rewardTableManager.GetTable(TableId);
        }
        else
        {
            Debug.Log("gue-sindango");
        }
    }

    // 辞書の初期化
    void InitializeDicts()
    {
        TableInfo = new Dictionary<int, string>();

        TableInfo.Add(1, "A");
        TableInfo.Add(2, "B");
        TableInfo.Add(3, "C");
        TableInfo.Add(4, "D");
        TableInfo.Add(5, "E");
        

        TableDict = new Dictionary<int, float>();

        TableDict.Add(1, TableA);
        TableDict.Add(2, TableB);
        TableDict.Add(3, TableC);
        TableDict.Add(4, TableD);
        TableDict.Add(5, TableE);
        
    }

    // 重み付き抽選
    int Choose()
    {
        float total = 0f;

        foreach (KeyValuePair<int, float> elem in TableDict)
        {
            total += elem.Value;
        }

        // 全確率が0以下なら抽選しない
        if (total <= 0f)
        {
            Debug.LogWarning("0");
            return 0;
        }

        float randomPoint = Random.value * total;

        foreach (KeyValuePair<int, float> elem in TableDict)
        {
            if (randomPoint < elem.Value)
            {
                return elem.Key;
            }

            randomPoint -= elem.Value;
        }

        return 0;
    }
}
