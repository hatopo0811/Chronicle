using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

public class MasterDataManager
{
    private static MasterDataManager _instance;

    public static MasterDataManager instance
    {
        get
        {
            if (_instance == null)
                _instance = new MasterDataManager();

            return _instance;
        }
    }

    // マスターデータのファイルパス
    private const string _DATA_PATH = "MasterData/";


    // ポイント特化ゾーン当選率データ
    private List<Entity_SuperPointZoneMasterData.Param> SPointHitRateData = null;


    /// <summary>
    /// 全マスターデータ読み込み
    /// </summary>
    private MasterDataManager()
    {
        // ポイント特化ゾーン当選率データ読み込み
        SPointHitRateData =
            Load<Entity_SuperPointZoneMasterData,
                 Entity_SuperPointZoneMasterData.Sheet,
                 Entity_SuperPointZoneMasterData.Param>("SuperPointZoneData")[0];


    }


    /// <summary>
    /// マスターデータ読み込み
    /// </summary>
    private List<List<T3>> Load<T1, T2, T3>(string dataName) where T1 : ScriptableObject
    {
        // ファイルを読み込む
        T1 sourceData = Resources.Load<T1>(_DATA_PATH + dataName);
        if (sourceData == null)
        {
            Debug.LogError($"マスターデータが見つかりません：{dataName}");
            return new List<List<T3>>();
        }
        // シート取得
        FieldInfo sheetField = typeof(T1).GetField("sheets");
        List<T2> sheetListData = sheetField.GetValue(sourceData) as List<T2>;
        List<List<T3>> paramList = new List<List<T3>>();
        // シート内のデータ取得
        FieldInfo listField = typeof(T2).GetField("list");
        foreach (object element in sheetListData)
        {
            List<T3> param = listField.GetValue(element) as List<T3>;
            paramList.Add(param);
        }
        return paramList;
    }


    /// <summary>
    /// ポイント特化ゾーン当選率取得
    /// </summary>
    public int GetSuperPointZoneHitRate(eInternalState normalState, SlotGameManager.HitRoleType hitRole)
    {

        
        foreach (var data in SPointHitRateData)
        {
            // 状態が一致しなければスキップ
            if (data.normalState != normalState.ToString())
            {
                Debug.LogWarning("状態が一致しません");
                continue;
            }
            // レア役が一致しなければスキップ
            if (data.hitRole != hitRole.ToString())
            {
                Debug.LogWarning("レア役が一致しません");
                continue;
            }
            // 当選率を返す
            Debug.Log("確率取得完了");
            return data.hitRate;
        }

        Debug.LogWarning(
            $"当選率データが見つかりません State:{normalState} Role:{hitRole}");

        return -1;
    }
}