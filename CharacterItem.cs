using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class CharacterItem : MoveItem
{

    public CharacterType m_CharacterType;

    // Start is called before the first frame update
    protected override void Start()
    {
        base.Start();

        if (m_CharacterType == CharacterType.慢走)
        {
            transform.GetComponent<Animation>().Play("走路");
        }
        else if (m_CharacterType == CharacterType.快走)
        {
            transform.GetComponent<Animation>().Play("跑步");
        }
    }
}

/// <summary>
/// 行人类型
/// </summary>
public enum CharacterType
{
    None = 0,
    慢走 = 1,//慢走
    快走 = 2,//跑
    骑自行车 = 3,//自行车
}