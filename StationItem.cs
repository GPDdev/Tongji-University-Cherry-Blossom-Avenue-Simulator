using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StationItem : MonoBehaviour
{
    //出入口名称
    string StationName;

    Vector3 m_Range1;
    Vector3 m_Range2;

    private void Awake()
    {
        StationName = gameObject.name;
        m_Range1 = transform.Find("range1").position;
        m_Range2 = transform.Find("range2").position;

        GetComponent<MeshRenderer>().enabled = false;
        for (int i = 0; i < transform.childCount; i++)
        {
            if (transform.GetChild(i).GetComponent<MeshRenderer>())
            {
                transform.GetChild(i).GetComponent<MeshRenderer>().enabled = false;
            } 
        }
        
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    public Vector3 GetRandomPostion()
    {
        float ratio = Random.Range(0f,1f);
        return ((m_Range2- m_Range1)*ratio + m_Range1);
    }
    public Vector3 GetRandomPostion(float minZ, float maxZ)
    {
        float x = Random.Range(
            Mathf.Min(m_Range1.x, m_Range2.x),
            Mathf.Max(m_Range1.x, m_Range2.x)
        );

        float y = Random.Range(
            Mathf.Min(m_Range1.y, m_Range2.y),
            Mathf.Max(m_Range1.y, m_Range2.y)
        );

        float z = Random.Range(minZ, maxZ);

        return new Vector3(x, y, z);
    }
}
