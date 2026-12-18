using System;
using UnityEngine;
using UnityEngine.Events;

/// <summary>
/// 閃撃クロニクル：AT中の通常ゲーム終了後にVを狙え発生抽選を行う「追加専用」ブリッジ。
/// 既存のSlotGameManager / ReelController / AT演出スクリプトを変更しない。
///
/// 注意：本コンポーネントはSlotGameManager.GameStartedの true → false を監視している。
/// つまりATゲーム開始時ではなく、ATの1ゲームが完全停止した直後に疑似遊技を開始する。
/// V揃いの実出目制御はChronicleVAimExistingReels側、演出結果抽選はPresentation側で実施。
/// </summary>
public class ChronicleVAimATBridge : MonoBehaviour
{
    [Header("参照（Hierarchyから登録）")]
    [SerializeField] private SlotGameManager slotGameManager;
    [SerializeField] private ChronicleVAimExistingReels vAimGame;

    [Header("AT中・Vを狙え発生抽選")]
    [Tooltip("OFF：自動発生させない。手動APIや既存テストメニューは使用可能")]
    [SerializeField] private bool autoLotteryEnabled = true;

    [Tooltip("ATの1ゲーム終了ごとにVを狙えが発生する確率（％）。テスト時は100推奨")]
    [Range(0f, 100f)]
    [SerializeField] private float vAimOccurrencePercent = 5f;

    [Tooltip("Vを狙え発生後、次の自動発生まで最低何ゲーム空けるか。1=連続発生も可能")]
    [Min(1)]
    [SerializeField] private int minATGamesBetweenAppearances = 1;

    [Tooltip("通常ゲーム終了直後のほかのAT処理との競合を避ける、疑似遊技開始までの遅延（秒）")]
    [Min(0f)]
    [SerializeField] private float startDelaySeconds = 0.15f;

    [Header("報酬連携（必要ならInspectorから関数を登録）")]
    [SerializeField] private UnityEvent onSingleVReward = new UnityEvent();
    [SerializeField] private UnityEvent onDoubleVReward = new UnityEvent();
    [SerializeField] private UnityEvent onPinkVReward = new UnityEvent();
    [SerializeField] private UnityEvent onFake = new UnityEvent();

    [Header("デバッグ")]
    [SerializeField] private bool logDetails = true;

    // AT管理側がイベントから報酬を受け取りたい場合に購読する。
    // 既存VAimFinishedイベントをここから中継するので、報酬処理を一か所に集約できる。
    public event Action<ChronicleVAimExistingReels.VAimReward> RewardDetermined;

    private bool previousGameStarted;
    private bool pendingStart;
    private float scheduledStartTime;
    private int atGamesSinceLastAppearance;

    private void OnEnable()
    {
        previousGameStarted = slotGameManager != null && slotGameManager.GameStarted;
        pendingStart = false;

        if (vAimGame != null)
            vAimGame.VAimFinished += HandleVAimFinished;
    }

    private void OnDisable()
    {
        if (vAimGame != null)
            vAimGame.VAimFinished -= HandleVAimFinished;

        pendingStart = false;
    }

    private void Update()
    {
        if (slotGameManager == null || vAimGame == null) return;

        // V疑似遊技中はExistingReelsが通常GameManagerを一時無効化する。
        // 無効中のfalse値を「通常ゲーム終了」と勘違いしないよう監視を停止する。
        if (vAimGame.IsPlaying || !slotGameManager.enabled) return;

        bool nowStarted = slotGameManager.GameStarted;

        if (nowStarted)
        {
            // 次ゲームが始まったら古い予約は取り消す。
            pendingStart = false;
            previousGameStarted = true;
            return;
        }

        // 通常ゲームの完全停止後：GameStarted true → false を1回だけ検出。
        if (previousGameStarted)
        {
            previousGameStarted = false;
            OnNormalGameFinished();
        }

        if (!pendingStart || Time.time < scheduledStartTime) return;

        pendingStart = false;
        if (!slotGameManager.IsChronicleAT || slotGameManager.GameStarted) return;

        // 一部のAT演出が同フレームに切替を行う可能性があるため、開始可否は
        // ChronicleVAimExistingReels.StartVAim()でも再検証する。
        if (vAimGame.StartVAim())
        {
            atGamesSinceLastAppearance = 0;
            if (logDetails) Debug.Log("[Vを狙え・AT連携] 疑似遊技開始", this);
        }
        else if (logDetails)
        {
            Debug.LogWarning("[Vを狙え・AT連携] 開始条件を満たさないためスキップ。次ゲームで再抽選します。", this);
        }
    }

    private void OnNormalGameFinished()
    {
        // 通常時・優出モードではVを狙えを抽選しない。
        if (!autoLotteryEnabled || !slotGameManager.IsChronicleAT) return;

        atGamesSinceLastAppearance++;
        if (atGamesSinceLastAppearance < Mathf.Max(1, minATGamesBetweenAppearances))
            return;

        bool hit = UnityEngine.Random.value * 100f < vAimOccurrencePercent;
        if (logDetails)
        {
            Debug.Log("[Vを狙え・AT連携] ATゲーム終了：V抽選=" +
                (hit ? "当選" : "非当選") + " / 発生率=" +
                vAimOccurrencePercent + "%", this);
        }

        if (!hit) return;
        pendingStart = true;
        scheduledStartTime = Time.time + startDelaySeconds;
    }

    /// <summary>
    /// ATチーム側のイベントから直接Vを狙えを開始したい場合の公開API。
    /// 通常ゲームやリールが回転中なら開始しない。
    /// </summary>
    public bool TryStartVAimNow()
    {
        if (slotGameManager == null || vAimGame == null) return false;
        if (!slotGameManager.IsChronicleAT || slotGameManager.GameStarted) return false;
        if (vAimGame.IsPlaying || !slotGameManager.enabled) return false;

        pendingStart = false;
        bool started = vAimGame.StartVAim();
        if (started) atGamesSinceLastAppearance = 0;
        return started;
    }

    // ==================================================================
    // ★★★ AT報酬付与の接続場所はここ！ ★★★
    // ExistingReelsの第三停止 → 結果表示 → 通常リール復帰が完了した後に
    // VAimFinished(outcome, reward)が1回呼ばれ、その結果をここで受け取る。
    // ==================================================================
    private void HandleVAimFinished(
        ChronicleVAimPresentation.VAimOutcome outcome,
        ChronicleVAimExistingReels.VAimReward reward)
    {
        if (logDetails)
            Debug.Log("[Vを狙え・報酬] 結果=" + outcome + " / 報酬区分=" + reward, this);

        switch (reward)
        {
            case ChronicleVAimExistingReels.VAimReward.Single:
                // ★【シングルVの報酬付与はここ】
                // 例：ATゲーム数上乗せ、ATストック付与など。
                // 実際のAT管理スクリプトのAPIが決まったらここで呼ぶ。
                // 例（架空の関数名。まだ有効化しないこと）：
                // atManager.AddATGames(10);
                onSingleVReward?.Invoke();
                break;

            case ChronicleVAimExistingReels.VAimReward.Double:
                // ★【ダブルVの報酬付与はここ】
                // 例：シングルより強い上乗せ、特化ゾーン抽選など。
                // 例（架空）：
                // atManager.StartSpecialZone();
                onDoubleVReward?.Invoke();
                break;

            case ChronicleVAimExistingReels.VAimReward.Premium:
                // ★【ピンクV（最上位）の報酬付与はここ】
                // 例：上位AT確定、上位ATストック、最上位特化など。
                // 例（架空）：
                // atManager.StartUpperAT();
                onPinkVReward?.Invoke();
                break;

            default:
                // ★【フェイクの処理はここ】
                // 原則として報酬は付与しない。失敗SE・演出だけならここへ。
                onFake?.Invoke();
                break;
        }

        // ★報酬を別スクリプトで管理したい場合はこのイベントを購読する。
        // 報酬の二重付与を避けるため、上のUnityEventと両方で同じ報酬を
        // 実行しないように注意すること。
        RewardDetermined?.Invoke(reward);
    }
}
