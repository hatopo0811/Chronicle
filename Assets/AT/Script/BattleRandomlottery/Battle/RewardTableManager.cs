using UnityEngine;

public class RewardTableManager : MonoBehaviour
{
    [SerializeField]
    private RewadTableJudge _rewadTableJudge;
    [SerializeField]
    private RewardZensoku _rewardZensoku;
    public void GetTable(int TableId)
    {
        switch (TableId)
        {
            case 1:
                GetTableA(1);
                break;

            case 2:
                GetTableB(2);
                break;

            case 3:
                GetTableC(3);
                break;

            case 4:
                GetTableD(4);
                break;

           
        }
    }

    public void GetReward(int rewardId)
    {
        switch (rewardId)
        {
            case 1:
                GetVStock();
                break;
            case 2:
                GetZensoku();
                break;
            case 3:
                GetGoldVStock();
                break;
            case 4:
                GetMiseteyaru();
                break;
        }
    }

    void GetTableA(int TableId)
    {
       
        _rewadTableJudge.GetItemRamdom(0.94f, 0.040f, 0.016f, 0.004f);
        _rewadTableJudge.GetItem();
    }

    void GetTableB(int TableId)
    {
        _rewadTableJudge.GetItemRamdom(0.035f, 0.035f, 0.020f, 0.010f);
        _rewadTableJudge.GetItem();
    }

    void GetTableC(int TableId)
    {
        _rewadTableJudge.GetItemRamdom(0.025f, 0.025f, 0.025f, 0.025f);
        _rewadTableJudge.GetItem();
    }

    void GetTableD(int TableId)
    {
        _rewadTableJudge.GetItemRamdom(0f, 0f, 0.050f, 0.050f);
        _rewadTableJudge.GetItem();
    }

    
   void GetVStock()
    {
       //Debug.Log("Vストックを獲得！");
    }
    void GetZensoku()
    {
       //Debug.Log("全速を獲得！");
       _rewardZensoku.GetZensoku();
    }
    void GetGoldVStock()
    {
       //Debug.Log("ゴールドVストックを獲得！");
    }
    void GetMiseteyaru()
    {
       //Debug.Log("見せてやるを獲得！");
    }



    }
