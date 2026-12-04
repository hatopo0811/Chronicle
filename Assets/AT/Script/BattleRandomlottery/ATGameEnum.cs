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
    _magentaJudge = 100
}

public enum eATMode
{
    Invalid = -1,
    Digestion,      //消化中
    Battle,         //バトル中
    Specialized,    //特化ゾーン中
    CBattles        //連戦中
}




