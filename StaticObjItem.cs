using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StaticObjItem : MonoBehaviour
{
    [Header("碳排碳汇值")]
    public float m_carbonValue = 10f;

    [Header("碳排条的高度")]
    public float m_carbonHeight = 2f;

    // Start is called before the first frame update
    void Start()
    {
        SetTagert();
    }

    public void SetTagert()
    {
        if (Mathf.Abs(m_carbonValue) > 0.0001f)
        {
            CreateCarbonValue(m_carbonValue);
        }
    }

    void CreateCarbonValue(float _carbonValue)
    {
        // 在 (0,1,0) 位置克隆
        GameObject newObj = Instantiate(CharacterManager.Self.m_LabelItem, new Vector3(0, 1, 0), Quaternion.identity);
        newObj.transform.SetParent(transform);
        newObj.transform.localPosition = new Vector3(0, m_carbonHeight, 0);
        newObj.GetComponent<LabelItem>().SetValue(m_carbonValue);
    }
}
