using UnityEngine;

public class RewardZensoku : MonoBehaviour
{
   private int _zensokuCount;
    [SerializeField] SlotGameManager _slotGameManager;
    private void Update()
    {
        if(Input.GetKeyDown(KeyCode.K))
        {
            _zensokuCount = ZensokuCount();

            Debug.Log("残り連戦回数" + _zensokuCount);
        }
        Debug.Log("残り連戦回数" + _zensokuCount);

       if(Input.GetKeyDown(KeyCode.Space)){

            if (_zensokuCount > 0)
            {
                _zensokuCount--;
                if (_slotGameManager.CurrentHitRole == SlotGameManager.HitRoleType.Bell)
                {
                    GetGameCount();
                }
            }
            else
            {
                Debug.Log("残り連戦回数がありません");
                return;
            }
        }
    }

    int RomdomDicts()
    {
        int num = 0;
        num = Random.Range(0, 101);
        return num;
    }

    int ZensokuCount()
    {
        int Count;

        Count = 10;

        return Count;

    }

    void GetGameCount()
    {
        int _Judge = RomdomDicts();
        if (_Judge >= 0&&_Judge<=50)
        {
           //GameCountを10増やす処理を書く
        }
        if (_Judge >= 50 && _Judge <= 90)
        {
            //GameCountを20増やす処理を書く
        }
        if (_Judge >= 90 && _Judge <= 100)
        {
            //GameCountを30増やす処理を書く
        }
    }
    public void GetZensoku()
    {
            _zensokuCount = ZensokuCount();
      
        if (Input.GetKeyDown(KeyCode.Space))
        {

            if (_zensokuCount > 0)
            {
                _zensokuCount--;
                if (_slotGameManager.CurrentHitRole == SlotGameManager.HitRoleType.Bell)
                {
                    GetGameCount();
                }
            }
            else
            {
                Debug.Log("残り連戦回数がありません");
                return;
            }
        }
    }
}
