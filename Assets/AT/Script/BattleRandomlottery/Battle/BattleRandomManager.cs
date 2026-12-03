using UnityEngine;

public class BattleRandomManager : MonoBehaviour
{

    [SerializeField]
    ATBattle _atBattle;

    public void GetMember(int memberId)
    {
        switch (memberId)
        {
            case 1:
                GetEnoki();
                break;

            case 2:
                GetDouguchi();
                break;

            case 3:
                GetGamou();
                break;

            case 4:
                GetHamaoka();
                break;

            case 5:
                GetAoshima();
                break;

            case 6:
                GetMINIMINI();
                break;

        }
    }

    void GetEnoki()
    {
        Debug.Log("榎木を獲得！");
        //ベルリプの確率を書く
        _atBattle.Battlenum(12);
    }

    void GetDouguchi()
    {
        Debug.Log("洞口を獲得！");
        _atBattle.Battlenum(33);
    }

    void GetGamou()
    {
        Debug.Log("蒲生を獲得！");
        _atBattle.Battlenum(48);
    }

    void GetHamaoka()
    {
        Debug.Log("浜岡を獲得！");
        _atBattle.Battlenum(50);
    }

    void GetAoshima()
    {
        Debug.Log("青島を獲得！");
        _atBattle.Battlenum(100);
    }

    void GetMINIMINI()
    {
        Debug.Log("ミニミニを獲得！");
        _atBattle.Battlenum(100);
    }



}
