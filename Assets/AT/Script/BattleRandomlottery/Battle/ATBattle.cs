using UnityEngine;

public class ATBattle : MonoBehaviour
{
 
    private int _battleCount;
    private int _bellCount;
    [SerializeField]
    RewardTable _rewardTable;

    private void Start()
    {
        _battleCount = 2;
    }
    private int RomdomDicts()
    {
        int num = 0;
        num = Random.Range(0, 101);
        return num;
    }
   public void Battlenum(int _bellCount)
    {

        int _Judge = RomdomDicts();
        if (_Judge <= _bellCount)
        {
            //上乗せテーブルに移動
            Debug.Log(_bellCount + "上乗せテーブルに移動");
            _rewardTable.GetTable();
        }
        else
        {
            //通常時に戻る
            Debug.Log(_bellCount + "通常時に戻る");

        }



    }



}



