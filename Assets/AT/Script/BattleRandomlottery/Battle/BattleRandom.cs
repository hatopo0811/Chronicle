using UnityEngine;

//ぶっちぎりバトルの抽選を行うクラス
public class BattleRandom : MonoBehaviour
{

    public static BattleRandom instance { get; private set; }

    public int SManagement;
    public bool isScenario = false;
    private int _judgeMember;

  
    public void GetMember(int SManagement)
    {
        switch (SManagement)
        {
            case 1: InitalizeBatteJudge((int)eBattleMember._whiteMember); break;
            case 2: InitalizeBatteJudge((int)eBattleMember._blueMember); break;
            case 3: InitalizeBatteJudge((int)eBattleMember._yellowMember); break;
            case 4: InitalizeBatteJudge((int)eBattleMember._greenMember); break;
            case 5: InitalizeBatteJudge((int)eBattleMember._redMember); break;
            case 6: InitalizeBatteJudge((int)eBattleMember._magentaMember); break;
        }
    }
    private int RomdomDicts(int _judgeMember)
    {
        int num = 0;
        num = Random.Range(0, _judgeMember);
        return num;
    }
    void InitalizeBatteJudge(int _DictsJudge)
    {
        int _Judge = RomdomDicts(_judgeMember);
        if (_Judge <= _DictsJudge)
        {
            Debug.Log("成功");
           //上乗せさせる
        }
        else
        {
           //消化パートに戻る
        }
    }
   
    
}
