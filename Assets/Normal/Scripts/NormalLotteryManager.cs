using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class NormalLotteryManager : MonoBehaviour
{
    public static NormalLotteryManager instance = null;

    private SlotGameManager _SlotManagerInstance = null;

    [SerializeField] private TextMeshProUGUI testText;


    // 状態管理
    public eInternalState InternalState { get; private set; }
    public bool IsLow { get { return InternalState == eInternalState.Normal; } }
    public bool IsHigh { get { return InternalState == eInternalState.High; } }

    const int MAX_HI_STATE = 15;
    public int HighStateCount { get; private set; }

    const int HIGH_STATE_LOTTERY_RATE = 50;


    public bool IsGetSuperPoint {  get; private set; }


    private void Awake()
    {
        instance = this;

    }





    void Start()
    {
        
        _SlotManagerInstance = SlotGameManager.instance;

        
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
    public void AddHiStateCount()
    {
        if (!IsHigh) return;
        HighStateCount++;
        if (HighStateCount == MAX_HI_STATE)
        {
            InternalState = eInternalState.Normal;
            HighStateCount = 0;
        }
    }
    

    public void LotteryPointFocusZone()
    {
        // ★★★★★引いた役とその時の状態によって確率が変わっていくのでScriptableObjectで管理したい★★★★★

        // マスターデータから取得したポイント特化ゾーン当選確率を格納
        int hitRate = MasterDataManager.instance.GetSuperPointZoneHitRate(
            InternalState, _SlotManagerInstance.CurrentHitRole);

        if (Random.Range(GameConst.RANDOM_MIN,GameConst.RANDOM_MAX) < hitRate)
        {
            IsGetSuperPoint = true;

            testText.text = "ポイント特化ゾーンゲット！！！！！！！！！";

        }






    }



}
