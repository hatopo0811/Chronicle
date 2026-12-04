using UnityEngine;

public class BattleRandomManager : MonoBehaviour
{

    [SerializeField]
    ATBattle _atBattle;
    [SerializeField]
    RewardTable _rewardTable;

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
        //Debug.Log("‰|–Ø‚ğŠl“¾I");
        //ƒxƒ‹ƒŠƒv‚ÌŠm—¦‚ğ‘‚­
        _rewardTable.GetTableRamdom(0f,0.969f, 0.023f, 0.008f);
        _atBattle.Battlenum(12);
        
    }

    void GetDouguchi()
    {
        //Debug.Log("“´Œû‚ğŠl“¾I");
        _rewardTable.GetTableRamdom(0f,0.984f,0.012f,0.4f);
        _atBattle.Battlenum(33);
    }

    void GetGamou()
    {
        //Debug.Log("Š—¶‚ğŠl“¾I");
        _rewardTable.GetTableRamdom(0.875f,0.109f, 0.012f, 0.004f);
        _atBattle.Battlenum(48);
    }

    void GetHamaoka()
    {
        //Debug.Log("•l‰ª‚ğŠl“¾I");
        _rewardTable.GetTableRamdom(0.938f,0.055f, 0.004f, 0.004f);
        _atBattle.Battlenum(50);
    }

    void GetAoshima()
    {
        //Debug.Log("Â“‡‚ğŠl“¾I");
        _rewardTable.GetTableRamdom(0f,0f, 0.957f, 0.043f);
        _atBattle.Battlenum(100);
    }

    void GetMINIMINI()
    {
        //Debug.Log("ƒ~ƒjƒ~ƒj‚ğŠl“¾I");
        _rewardTable.GetTableRamdom(0f,0f, 0f,1f);
        _atBattle.Battlenum(100);
    }



}
