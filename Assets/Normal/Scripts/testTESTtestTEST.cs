using TMPro;
using UnityEngine;

public class testTESTtestTEST : MonoBehaviour
{

    [SerializeField] TextMeshProUGUI test;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {

        switch (SlotGameManager.instance.CurrentHitRole)
        {
            case SlotGameManager.HitRoleType.None:
                test.color = Color.white;
                break;
            case SlotGameManager.HitRoleType.Replay:
                test.color = Color.blue;
                break;
            case SlotGameManager.HitRoleType.Bell:
                test.color = Color.yellow;
                break;
            case SlotGameManager.HitRoleType.Cherry:
                test.color = Color.orange;
                break;
            case SlotGameManager.HitRoleType.Suika:
                test.color = Color.green;
                break;
            case SlotGameManager.HitRoleType.StrongCherry:
                test.color = Color.red;
                break;
        }





    }
}
