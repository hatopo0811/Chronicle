using UnityEngine;
using static UnityEditorInternal.ReorderableList;

public class RivalModeManager : MonoBehaviour
{
    public static RivalModeManager instance = null;

    public eRivalMode CurrentRivalMode { get; private set; } = eRivalMode.Invalid;





    void Start()
    {
        instance = this;

    }

    void Update()
    {
        // 仮実装　モード抽選　本実装は、AT終了時ゲームで抽選
        if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            SelectRivalMode();
        }
    }


    private eRivalMode SelectRivalMode()
    {
        int random = Random.Range(GameConst.RANDOM_MIN, GameConst.RANDOM_MAX);
        
        if (random >= 0 && random <= 55)
        {
            CurrentRivalMode = eRivalMode.Default;
            return CurrentRivalMode;
        }
        if (random >= 56 && random <= 85)
        {
            CurrentRivalMode = eRivalMode.Hamaoka;
            return CurrentRivalMode;
        }
        if (random >= 86 && random <= 95)
        {
            CurrentRivalMode = eRivalMode.Enoki;
            return CurrentRivalMode;
        }
        if (random >= 96 && random <= 100)
        {
            CurrentRivalMode = eRivalMode.Aosima;
            return CurrentRivalMode;
        }

        return eRivalMode.Invalid;


    }


}
