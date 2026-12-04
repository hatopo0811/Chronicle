using System.Collections.Generic;
using UnityEngine;

public class RewadTableJudge : MonoBehaviour
{
    // アイテムのデータ
    private Dictionary<int, string> TableInfo;

    // ドロップ確率
    private Dictionary<int, float> TableDict;

    [SerializeField]
    private RewardTableManager _rewardTableManager;

    private float VStock;
    private float Zensoku;
    private float GoldVStock;
    private float Miseteyaru;



    public void GetItemRamdom(float A, float B, float C, float D)
    {
        VStock = A;
        Zensoku = B;
        GoldVStock = C;
        Miseteyaru = D;

        //Debug.Log("VStock:" + VStock + " Zensoku:" + Zensoku + " GoldVStock:" + GoldVStock + " Miseteyaru:" + Miseteyaru);
    }



    // ドロップ抽選
    public void GetItem()
    {
        InitializeDicts();

        int rewardId = Choose();

        if (rewardId != 0)
        {
            // RewardTableManagerの処理を呼び出す
            _rewardTableManager.GetReward(rewardId);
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



        TableDict = new Dictionary<int, float>();

        TableDict.Add(1, VStock);
        TableDict.Add(2, Zensoku);
        TableDict.Add(3, GoldVStock);
        TableDict.Add(4, Miseteyaru);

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
