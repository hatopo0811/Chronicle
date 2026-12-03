using UnityEngine;

public class RewardTableManager : MonoBehaviour
{
    public void GetTable(int TableId)
    {
        switch (TableId)
        {
            case 1:
                GetTableA();
                break;

            case 2:
                GetTableB();
                break;

            case 3:
                GetTableC();
                break;

            case 4:
                GetTableD();
                break;

            case 5:
                GetTableE();
                break;

           
        }
    }

    void GetTableA()
    {
        Debug.Log("テーブルAを獲得！");
    }

    void GetTableB()
    {
        Debug.Log("テーブルBを獲得！");
    }

    void GetTableC()
    {
        Debug.Log("テーブルCを獲得！");
    }

    void GetTableD()
    {
        Debug.Log("テーブルDを獲得！");
    }

    void GetTableE()
    {
        Debug.Log("テーブルEを獲得！");
    }

  




}
