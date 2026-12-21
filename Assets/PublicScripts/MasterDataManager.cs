using System.Collections.Generic;
using System.Reflection;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI;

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
    // CZ当選率データ
    private List<Entity_CZData.Param> CZRateData = null;
    // CZ当選率データ
    private List<Entity_ModeAData.Param> ModeAData = null;
    // CZ当選率データ
    private List<Entity_ModeBData.Param> ModeBData = null;
    // CZ当選率データ
    private List<Entity_ModeHeavenData.Param> ModeHeavenData = null;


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
        // CZ当選率データ読み込み
        CZRateData = Load<Entity_CZData, Entity_CZData.Sheet, Entity_CZData.Param>("CZData")[0];
        // CZ当選率データ読み込み
        ModeAData = Load<Entity_ModeAData, Entity_ModeAData.Sheet, Entity_ModeAData.Param>("CZData")[0];
        // CZ当選率データ読み込み
        ModeBData = Load<Entity_ModeBData, Entity_ModeBData.Sheet, Entity_ModeBData.Param>("CZData")[0];
        // CZ当選率データ読み込み
        ModeHeavenData = Load<Entity_ModeHeavenData, Entity_ModeHeavenData.Sheet, Entity_ModeHeavenData.Param>("CZData")[0];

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
    public Entity_SuperPointZoneMasterData.Param GetSuperPointZoneHitRate(int rateID)
    {
        if (rateID < 0) return null;
        for (int i = 0; i < SPointHitRateData.Count; i++)
        {
            if (SPointHitRateData[i].ID != rateID) continue;

            return SPointHitRateData[i];
        }
        return null;
    }

    /// <summary>
    /// ポイント特化ゾーン当選率取得
    /// </summary>
    public Entity_CZData.Param GetCZHitRate(int rateID)
    {
        if (rateID < 0) return null;
        for (int i = 0; i < CZRateData.Count; i++)
        {
            if (CZRateData[i].ID != rateID) continue;

            return CZRateData[i];
        }
        return null;
    }
    /// <summary>
    /// 前兆当選率取得
    /// </summary>
    public Entity_ModeAData.Param GetModeASignRate(int rateID)
    {
        if (rateID < 0) return null;
        for (int i = 0; i < ModeAData.Count; i++)
        {
            if (ModeAData[i].ID != rateID) continue;

            return ModeAData[i];
        }
        return null;
    }
    /// <summary>
    /// ポイント特化ゾーン当選率取得
    /// </summary>
    public Entity_ModeBData.Param GetModeBSignRate(int rateID)
    {
        if (rateID < 0) return null;
        for (int i = 0; i < ModeBData.Count; i++)
        {
            if (ModeBData[i].ID != rateID) continue;

            return ModeBData[i];
        }
        return null;
    }
    /// <summary>
    /// ポイント特化ゾーン当選率取得
    /// </summary>
    public Entity_ModeHeavenData.Param GetModeHeavenSignRate(int rateID)
    {
        if (rateID < 0) return null;
        for (int i = 0; i < ModeHeavenData.Count; i++)
        {
            if (ModeHeavenData[i].ID != rateID) continue;

            return ModeHeavenData[i];
        }
        return null;
    }


}