using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class NormalLotteryManager : MonoBehaviour
{
    public static NormalLotteryManager instance = null;

    [SerializeField] private TextMeshProUGUI testText;
    [SerializeField] private TextMeshProUGUI tesText;


    // ポイント特化の抽選データID
    private const int NORMAL_SUIKA_RATE_DATA      = 0;
    private const int HIGH_SUIKA_RATE_DATA        = 1;
    private const int NORMAL_CHARRY_RATE_DATA     = 2;
    private const int HIGH_CHARRY_RATE_DATA       = 3;
    private const int NORMAL_HIGHCHARRY_RATE_DATA = 4;
    private const int HIGH_HIGHCHERRY_RATE_DATA   = 5;




    // 状態管理
    public eInternalState InternalState { get; private set; }
    public bool IsLow { get { return InternalState == eInternalState.Normal; } }
    public bool IsHigh { get { return InternalState == eInternalState.High; } }

    const int MAX_HI_STATE = 15;
    public int HighStateCount { get; private set; }

    const int HIGH_STATE_LOTTERY_RATE = 50;

    private int hitRateID = -1;

    public bool IsGetSuperPoint {  get; private set; }


    private void Awake()
    {
        instance = this;

    }





    void Start()
    {

        
    }



    void Update()
    {
        // 状態管理デバックキー
        if (Input.GetKeyDown(KeyCode.H))
        {
            InternalState = eInternalState.High;
        }
        if (Input.GetKeyDown(KeyCode.L))
        {
            InternalState = eInternalState.Normal;
        }

        // スイカでの高確移行抽選
        if (SlotGameManager.instance.IsSuika)
        {
            LotteryHighModeBysuika();
        }



    }


    /// <summary>
    /// 通常時の状態(低確・高確)抽選
    /// スイカ成立時または各状態(優出モード、激走チャージ、超抜チャレンジ)終了時に抽選
    /// </summary>
    public void LotteryHighModeBysuika()
    {
        if (!Normal_GameManager.instance.IsNormal) return;

        // 50%で高確に移行
        if (Random.Range(GameConst.RANDOM_MIN, GameConst.RANDOM_MAX) > HIGH_STATE_LOTTERY_RATE)
        {
            InternalState = eInternalState.High;

            HighStateCount = 0;
        }
    }
    /// <summary>
    /// 通常時の高確状態ゲーム数加算
    /// </summary>
    public void AddHighStateCount()
    {
        if (!IsHigh) return;
        HighStateCount++;
        if (HighStateCount == MAX_HI_STATE)
        {
            InternalState = eInternalState.Normal;
            HighStateCount = 0;
        }
    }


    /// <summary>
    /// 状態とレア役の2つの要素でのポイント特化ゾーン抽選
    /// </summary>
    /// <param name="internalState"></param>
    /// <param name="currentRole"></param>
    public void LotteryPointFocusZone(eInternalState internalState, SlotGameManager.RoleType currentRole)
    {
        // 子役と状態で分岐
        switch (internalState, currentRole)
        {
            case (eInternalState.Normal,SlotGameManager.RoleType.Suika):
                Debug.Log("通常スイカ");
                hitRateID = NORMAL_SUIKA_RATE_DATA;
                break;
            case (eInternalState.Normal, SlotGameManager.RoleType.Cherry):
                Debug.Log("通常弱チェ");
                hitRateID = NORMAL_CHARRY_RATE_DATA;
                break;
            case (eInternalState.Normal, SlotGameManager.RoleType.StrongCherry):
                Debug.Log("通常強チェ");
                hitRateID = NORMAL_HIGHCHARRY_RATE_DATA;
                break;
            case (eInternalState.High, SlotGameManager.RoleType.Suika):
                Debug.Log("高確スイカ");
                hitRateID = HIGH_SUIKA_RATE_DATA;
                break;
            case (eInternalState.High, SlotGameManager.RoleType.Cherry):
                Debug.Log("高確弱チェ");
                hitRateID = HIGH_CHARRY_RATE_DATA;
                break;
            case (eInternalState.High, SlotGameManager.RoleType.StrongCherry):
                Debug.Log("高確強チェ");
                hitRateID = HIGH_HIGHCHERRY_RATE_DATA;
                break;
        }

        // マスターデータから取得したポイント特化ゾーン当選確率を格納
        Entity_SuperPointZoneMasterData.Param rateData =
            MasterDataManager.instance.GetSuperPointZoneHitRate(hitRateID);

        Debug.Log($"取得したID：{rateData?.ID}");
        Debug.Log($"取得した当選率：{rateData?.hitRate}");

        // rateDataはcurrentHitRole次第で決まる。]
        if (rateData == null) return;
        if (Random.Range(GameConst.RANDOM_MIN, GameConst.RANDOM_MAX) < rateData.hitRate)
        {
            IsGetSuperPoint = true;
            testText.text = "SuperAddPointZone Get!!!!!!!!!!!!";

        }
    }


    /// <summary>
    /// 状態とレア役の2つの要素でのCZ抽選
    /// </summary>
    /// <param name="internalState"></param>
    /// <param name="currentRole"></param>
    public void LotteryCZ(eInternalState internalState, SlotGameManager.RoleType currentRole)
    {

        Debug.Log($"hitRateID : {hitRateID}　/" + $"状態：{internalState} / " + $"役：{currentRole}");

        // 子役と状態で分岐
        switch (internalState, currentRole)
        {
            case (eInternalState.Normal, SlotGameManager.RoleType.Suika):
                Debug.Log("通常スイカ");
                hitRateID = NORMAL_SUIKA_RATE_DATA;
                break;
            case (eInternalState.Normal, SlotGameManager.RoleType.Cherry):
                Debug.Log("通常弱チェ");
                hitRateID = NORMAL_CHARRY_RATE_DATA;
                break;
            case (eInternalState.Normal, SlotGameManager.RoleType.StrongCherry):
                Debug.Log("通常強チェ");
                hitRateID = NORMAL_HIGHCHARRY_RATE_DATA;
                break;
            case (eInternalState.High, SlotGameManager.RoleType.Suika):
                Debug.Log("高確スイカ");
                hitRateID = HIGH_SUIKA_RATE_DATA;
                break;
            case (eInternalState.High, SlotGameManager.RoleType.Cherry):
                Debug.Log("高確弱チェ");
                hitRateID = HIGH_CHARRY_RATE_DATA;
                break;
            case (eInternalState.High, SlotGameManager.RoleType.StrongCherry):
                Debug.Log("高確強チェ");
                hitRateID = HIGH_HIGHCHERRY_RATE_DATA;
                break;
        }

        // マスターデータから取得したポイント特化ゾーン当選確率を格納
        Entity_CZData.Param rateData =
            MasterDataManager.instance.GetCZHitRate(hitRateID);

        // rateDataはcurrentHitRole次第で決まる
        if (rateData == null) return;
        if (Random.Range(GameConst.RANDOM_MIN, GameConst.RANDOM_MAX) < rateData.hitRate)
        {
            IsGetSuperPoint = true;
            tesText.text = "CZ Get!!!!!!!!!!!!";

        }
    }

}
