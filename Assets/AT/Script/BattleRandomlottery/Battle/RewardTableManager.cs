using UnityEngine;

public class RewardTableManager : MonoBehaviour
{

    private int TableId;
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

            case 5:
                GetTableE(5);
                break;

           
        }
    }

    void GetTableA(int TableId)
    {
        Debug.Log(TableId+"テーブルAを獲得！");
    }

    void GetTableB(int TableId)
    {
        Debug.Log(TableId+"テーブルBを獲得！");
    }

    void GetTableC(int TableId)
    {
        Debug.Log(TableId+"テーブルCを獲得！");
    }

    void GetTableD(int TableId)
    {
        Debug.Log(TableId+"テーブルDを獲得！");
    }

    void GetTableE(int TableId)
    {
        Debug.Log(TableId+"テーブルEを獲得！");
    }

   




}
