using UnityEngine;

/// <summary>
/// 継続率
/// </summary>
public enum eJudge
{
    Invalid = -1,
    _whiteJudge = 10,
    _blueJudge = 20,
    _yellowJudge = 50,
    _greenJudge = 66,
    _redJudge = 80,
    _magentaJudge = 100,
}

public enum eATMode
{
    Invalid = -1,
    Digestion,      //消化中
    Battle,         //バトル中
    Specialized     //特化ゾーン中
}
//バトルメンバー抽選
public enum eBattleMember
{
    Invalid = -1,
    _whiteMember = 12,　//榎木
    _blueMember = 12,   //洞口
    _yellowMember = 12, //蒲生
    _greenMember = 12,  //浜岡
    _redMember = 100,   //青島
    _magentaMember = 100,//ミニミニ
}

//報酬Table
public enum eReward
{
       Invalid = -1,
    RewardA,
    RewardB,
    RewardC,
    RewardD,
    RewardE
}


