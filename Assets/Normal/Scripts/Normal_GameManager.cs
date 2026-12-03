using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;


public class Normal_GameManager : MonoBehaviour
{
    public static Normal_GameManager instance = null;

    

     
    // ゲームステート
    public eGameState GameState {  get; set; }
    public bool IsNormal { get { return GameState == eGameState.Normal; } }
    public bool IsNightBattle { get { return GameState == eGameState.NightBattle; } }
    public bool IsNightBattleJudge { get { return GameState == eGameState.NightBattleJudge; } }

    public bool IsCZ { get { return GameState == eGameState.CZ; } }
    public bool IsAT { get { return GameState == eGameState.AT; } }

    // 状態管理
    public eInternalState InternalState { get; private set; }
    public bool IsLow { get { return InternalState == eInternalState.Low; } }
    public bool IsHigh { get { return InternalState == eInternalState.High; } }

    const int MAX_HI_STATE = 15;
    public int HiStateCount { get; private set; }


    // ゲーム数はまなとのHOHANAしているファイルにもともとあった物を使っている
    // 現在のモード
    public eNormalMode Mode { get; private set; } = eNormalMode.Invalid;
    // 現在の周期
    public eCycleCount cycleCount { get; private set; } = eCycleCount.Invalid;

    private void Awake()
    {
        instance = this;

        // モードと周期の初期設定
        Mode = eNormalMode.Morning;
        cycleCount = eCycleCount.First;
    }


    private void OnEnable()
    {
        GameState = eGameState.Normal;
    }
    

    void Update()
    {
        // 仮実装　モード抽選　本実装は、AT終了時ゲームで抽選
        if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            SelectMode();
        }

        // 状態管理デバックキー
        if (Input.GetKeyDown(KeyCode.H))
        {
            InternalState = eInternalState.High;
        }
        if (Input.GetKeyDown(KeyCode.L))
        {
            InternalState = eInternalState.Low;
        }

        // スイカでの高確移行抽選
        if (SlotGameManager.instance.IsSuika)
        {
            LotteryHighModeBysuika();
        }
    }

    /// <summary>
    /// AT終了時にモードを抽選
    /// </summary>
    /// <returns></returns>
    public eNormalMode SelectMode()
    {
        int random = Random.Range(GameConst.RANDOM_MIN, GameConst.RANDOM_MAX);

        if (random >= 0 && random <= 55)
        {
            Mode = eNormalMode.A;
            return Mode;
        }
        if (random >= 56 && random <= 85)
        {
            Mode = eNormalMode.B;
            return Mode;
        }
        if (random >= 86 && random <= 95)
        {
            Mode = eNormalMode.Heaven;
            return Mode;
        }
        if (random >= 96 && random <= 100)
        {
            Mode = eNormalMode.SokuYusyutu;
            return Mode;
        }

        return eNormalMode.Invalid;
    }


    /// <summary>
    /// 通常時の状態(低確・高確)抽選
    /// スイカ成立時または各状態(優出モード、激走チャージ、超抜チャレンジ)終了時に抽選
    /// </summary>
    private void LotteryHighModeBysuika()
    {
        if (!IsNormal) return;

        // 50%で高確に移行
        if (Random.Range(GameConst.RANDOM_MIN, GameConst.RANDOM_MAX) > 20)
        {
            InternalState = eInternalState.High;
            
            HiStateCount = 0;
        }
    }
    public void AddHiStateCount()
    {
        if (!IsHigh) return;
        HiStateCount++;
        if (HiStateCount == MAX_HI_STATE)
        {
            InternalState = eInternalState.Low;
            HiStateCount = 0;
        }
    }


}
