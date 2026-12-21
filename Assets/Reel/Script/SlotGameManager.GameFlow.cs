
using System.Collections;
using TMPro;
using UnityEngine;

public partial class SlotGameManager
{
    [SerializeField]
    private Numberofgames _numberofgames;
    [SerializeField]
    private lotteryBattle _lotteryBattle;
    [SerializeField]
    private Judge _judge;
    [SerializeField]
    private lotteryJudge _lotteryJudge;

    // =========================================
    // データカウンター
    // =========================================

    [Header("データカウンター")]
    [SerializeField]
    private SlotDataCounter dataCounter;

    [Header("前兆演出")]
    [SerializeField]
    private NightBattle nightBattle;


    // =========================================
    // ゲーム開始
    // =========================================

    private void StartGame()
    {
        if (GameStarted) return;

        int currentBet = betCount;

        if (!replayNextGame)
        {
            if (Credit < currentBet)
            {
                if (slotAudio != null)
                    slotAudio.PlayCreditShortageSound();

                AddMedals();
                return;
            }

            Credit -= currentBet;
            UpdateCreditDisplay();

            if (slotAudio != null)
                slotAudio.PlayBetSound(currentBet);
        }
        else
        {
            replayNextGame = false;
        }

        LastPayout = 0;
        UpdatePayDisplay();

        leftStopped = centerStopped = rightStopped = false;

        //CurrentHitRole = HitRoleType.None;
        //CurrentHitLine = PayLine.None;

        SetPseudoPlayModeForAllReels(false);

        if (dataCounter != null)
            dataCounter.AddGame();

        // =========================================
        // 小役抽選・ATベル補正
        // 既存処理を維持
        // =========================================

        RoleType drawnRole = DrawNormalRole();

        CurrentRole = NormalizeChronicleBellRole(drawnRole);

        if (drawnRole != CurrentRole)
        {
            Debug.Log(
                "[クロニクル] ベル役補正: " +
                drawnRole + " -> " + CurrentRole
            );
        }

        PrepareChronicleATBellGame();

        

        if (DebugText != null)
            DebugText.text = GetRoleName(CurrentRole);

        SetReelTargets();

      

        StartAllReels();

       
    }


    // =========================================
    // メダル追加
    // =========================================

    private void AddMedals()
    {
        int oldCredit = Credit;

        Credit += PlusMedal;

        if (Credit > maxCredit)
        {
            Credit = maxCredit;
        }

        UpdateCreditDisplay();

        Debug.Log("★ メダル追加");

        Debug.Log(
            oldCredit +
            " → " +
            Credit +
            "枚"
        );

        if (slotAudio != null)
        {
            slotAudio.PlayMedalAddSound();
        }

        PanelON();
    }


    // =========================================
    // 3リール 疑似遊戯モード切替
    // =========================================

    private void SetPseudoPlayModeForAllReels(bool enabled)
    {
        if (leftReel != null)
        {
            leftReel.SetPseudoPlayMode(enabled);
        }

        if (centerReel != null)
        {
            centerReel.SetPseudoPlayMode(enabled);
        }

        if (rightReel != null)
        {
            rightReel.SetPseudoPlayMode(enabled);
        }
    }


    // =========================================
    // 3リール回転開始
    // =========================================

    private void StartAllReels()
    {

        

        // 演出選択
        nightBattle.SelectEvent();
        // シャッター閉じ演出
        if (nightBattle.IsFakeShutter || nightBattle.IsShutter)
        {
            StartCoroutine(nightBattle.CloseShutter());
        }

        _lotteryBattle.GetRole();

        // 前兆ジャッジゲーム数減算
        nightBattle.SubtractJudgeGame();
        
        // 決戦前夜中のゲームカウント加算
        nightBattle.PlusOne_NightBattleGameCount();

        // =========================================
        // ★変更：ウェイト開始
        // =========================================

        // 停止入力を禁止する
        canStopReels = false;

        // Update()側でウェイト中に
        // canStopReelsがtrueになるのを防ぐ
        spinStartTime = float.PositiveInfinity;

        // 待機中のSpace連打・モード切替を防ぐ
        GameStarted = true;


        // ウェイト終了後に回転
        StartCoroutine(StartReelsAfterWait());
    }


    // =========================================
    // ★新規追加
    // ウェイト終了後のリール回転処理
    // =========================================

    private IEnumerator StartReelsAfterWait()
    {
        // =========================================
        // 指定時間待機
        // この間はリールを回転させない
        // =========================================

        yield return new WaitForSeconds(
            Mathf.Max(0f, stopEnableDelay)
        );

        // =========================================
        // 遊戯説明が表示されている場合は
        // 閉じるまで回転を開始しない
        // =========================================

        while (PlayGuidePanelManager.IsGuideOpen)
        {
            yield return null;
        }

        // =========================================
        // 既存の回転開始処理
        // =========================================

        if (slotAudio != null)
        {
            slotAudio.PlayLeverOnSound();
        }

        leftReel.StartSpin();
        centerReel.StartSpin();
        rightReel.StartSpin();

        // =========================================
        // ★変更：回転開始後に停止受付
        // =========================================

        spinStartTime = Time.time;

        canStopReels = true;

        // =========================================
        // ★変更：回転後にナビ通知
        // =========================================

        NotifyChronicleNavigationAfterSpinStarted();
    }


    // =========================================
    // リール停止通知
    // =========================================

    public void NotifyReelStopped(
        ReelController.ReelType reelType
    )
    {
        switch (reelType)
        {
            case ReelController.ReelType.Left:

                leftStopped = true;

                break;


            case ReelController.ReelType.Center:

                centerStopped = true;

                // 前兆中の演出、シャッターを開ける（色は上がらない）
                if(nightBattle.IsFakeShutter)
                {
                    StartCoroutine(nightBattle.OpenShutter());
                }

                break;


            case ReelController.ReelType.Right:

                rightStopped = true;

                break;
        }

        bool allStopped =
            leftStopped &&
            centerStopped &&
            rightStopped;

        if (slotAudio != null)
        {
            slotAudio.PlayReelStopSound();
        }

        if (
            allStopped &&
            slotAudio != null
        )
        {
            slotAudio.PlayThirdStopSound();
        }

        CheckAllReelsStopped();
    }


    // =========================================
    // 全リール停止確認
    // =========================================

    private void CheckAllReelsStopped()
    {
        // リールのどれかが止まっていなければリターン
        if (!leftStopped || !centerStopped || !rightStopped) return;
        
        // ポイント加算
        PointManager.instance.AddPoint(CurrentRole);

        // シャッターを開く
        if (nightBattle.IsShutter)
        {
            StartCoroutine(nightBattle.OpenShutter());
        }

        

        _judge.GetJudgeRole();

        // 通常時に引いたレア役とその時の状態(通常or高確)によってポイント特化ゾーンを抽選する
        NormalLotteryManager.instance.LotteryPointFocusZone(
            NormalLotteryManager.instance.InternalState, CurrentRole);
        // 通常時に引いたレア役とその時の状態(通常or高確)によってCZを抽選する
        NormalLotteryManager.instance.LotteryCZ(NormalLotteryManager.instance.InternalState, CurrentRole);

        _numberofgames.GetSetNum();
        
        nightBattle.ResetShutterPos();

        NormalLotteryManager.instance.AddHighStateCount();

        //ShowStoppedSymbols();

        CheckHitRole();

        ProcessPayout();

        EndGame();
    }


    // =========================================
    // 停止図柄
    // =========================================

    //private void ShowStoppedSymbols()
    //{
    //    Debug.Log(
    //        "========== 停止図柄 =========="
    //    );

    //    Debug.Log(
    //        "上段：" +
    //        leftReel.GetUpperSymbol() +
    //        " | " +
    //        centerReel.GetUpperSymbol() +
    //        " | " +
    //        rightReel.GetUpperSymbol()
    //    );

    //    Debug.Log(
    //        "中段：" +
    //        leftReel.GetCenterSymbol() +
    //        " | " +
    //        centerReel.GetCenterSymbol() +
    //        " | " +
    //        rightReel.GetCenterSymbol()
    //    );

    //    Debug.Log(
    //        "下段：" +
    //        leftReel.GetLowerSymbol() +
    //        " | " +
    //        centerReel.GetLowerSymbol() +
    //        " | " +
    //        rightReel.GetLowerSymbol()
    //    );

    //    Debug.Log(
    //        "=============================="
    //    );
    //}


    // =========================================
    // ゲーム終了
    // =========================================

    private void EndGame()
    {
        canStopReels = false;

        GameStarted = false;

        

        //Debug.Log(
        //    "3リール完全停止！ゲーム終了"
        //);
    }
}
