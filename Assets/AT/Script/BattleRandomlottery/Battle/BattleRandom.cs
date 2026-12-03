
using System.Collections.Generic;
using UnityEngine;

public class BattleRandom : MonoBehaviour
{
    // アイテムのデータ
    private Dictionary<int, string> BattleInfo;

    // ドロップ確率
    private Dictionary<int, float> BattleDict;

    // アイテム管理クラス
    [SerializeField]
    private BattleRandomManager _battleRandomManager;
    //バトルメンバー抽選


    private float _EnokiMember = 0.3f;//榎木
    private float _DouguchiMember = 0.24f;   //洞口
    private float _GamouMember = 0.25f;//蒲生
    private float _HamaokaMember = 0.17f;  //浜岡
    private float _AoshimaMember = 0.02f;  //青島
    private float _MINIMINIMember = 0.02f;//ミニミニ
    


    void Start()
    {
        for(int i = 0; i < 1000; i++)
        {
            GetDropItem();
        }
    }

    // ドロップ抽選
    public void GetDropItem()
    {
        InitializeDicts();

        int memberId = Choose();

        if (memberId != 0)
        {
            // BattleRandomManagerの処理を呼び出す
            _battleRandomManager.GetMember(memberId);
        }
        else
        {
            Debug.Log("gue-sindango");
        }
    }

    // 辞書の初期化
    void InitializeDicts()
    {
        BattleInfo = new Dictionary<int, string>();

        BattleInfo.Add(1, "榎木");
        BattleInfo.Add(2, "洞口");
        BattleInfo.Add(3, "蒲生");
        BattleInfo.Add(4, "浜岡");
        BattleInfo.Add(5, "青島");
        BattleInfo.Add(6, "ミニミニ");

        BattleDict = new Dictionary<int, float>();

        BattleDict.Add(1, _EnokiMember);
        BattleDict.Add(2, _DouguchiMember);
        BattleDict.Add(3, _GamouMember);
        BattleDict.Add(4, _HamaokaMember);
        BattleDict.Add(5, _AoshimaMember);
        BattleDict.Add(6, _MINIMINIMember);
    }

    // 重み付き抽選
    int Choose()
    {
        float total = 0f;

        foreach (KeyValuePair<int, float> elem in BattleDict)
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

        foreach (KeyValuePair<int, float> elem in BattleDict)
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
