using UnityEngine;
using UnityEngine.Rendering;

//•ñVTable‚ÅƒAƒCƒeƒ€‚ğŠl“¾‚·‚éƒNƒ‰ƒX
public class RewardTable : MonoBehaviour
{
   
    void Start()
    {
        //•ñVTable‚Ì’Š‘I‚ğs‚¤
        int rewardNum = Random.Range(0, 5);
        switch (rewardNum)
        {
            case 0:
                Debug.Log("RewardA‚ğŠl“¾");
                break;
            case 1:
                Debug.Log("RewardB‚ğŠl“¾");
                break;
            case 2:
                Debug.Log("RewardC‚ğŠl“¾");
                break;
            case 3:
                Debug.Log("RewardD‚ğŠl“¾");
                break;
            case 4:
                Debug.Log("RewardE‚ğŠl“¾");
                break;
        }
    }

    void Reward(int GameNum,int Vstock,int zensoku,int GoldV,int miseteyaru)
    {
        





    }




}
