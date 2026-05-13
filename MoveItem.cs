using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveItem : MonoBehaviour
{
    UnityEngine.AI.NavMeshAgent nav;
    StationItem m_target;
    Vector3 m_TargetPos;
    float m_speed = 1;

    // Start is called before the first frame update
    protected virtual void Start()
    {
        nav = GetComponent<UnityEngine.AI.NavMeshAgent>();
    }

    public void SetTagert(StationItem target, float _carbonValue, float _speed, float minZ, float maxZ)
    {
        m_target = target;
        m_TargetPos = m_target.GetRandomPostion(minZ, maxZ);
        m_speed = _speed;

        if (Mathf.Abs(_carbonValue) > 0.0001f)
        {
            CreateCarbonValue(_carbonValue);
        }
    }

    void CreateCarbonValue(float _carbonValue)
    {
        // ÔÚ (0,1,0) Î»ÖÃ¿ËÂ¡
        GameObject newObj = Instantiate(CharacterManager.Self.m_LabelItem, new Vector3(0, 1, 0), Quaternion.identity);
        newObj.transform.SetParent(transform);
        newObj.transform.localPosition = new Vector3(0, 2f, 0);
        newObj.GetComponent<LabelItem>().SetValue(_carbonValue);
    }

    // Update is called once per frame
    void Update()
    {
        if (m_target != null)
        {
            nav.SetDestination(m_TargetPos);
            nav.speed = m_speed;
            if ((transform.position - m_TargetPos).magnitude < 2f)
            {
                Destroy(gameObject);
            }
        }
    }
}
