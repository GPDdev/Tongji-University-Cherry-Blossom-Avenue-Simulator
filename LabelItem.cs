using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LabelItem : MonoBehaviour
{
    private Camera mainCam;
    Image m_LabelImage;
    float m_value;


    public Color m_Color1 = new Color(0.2f, 0.5f, 1f, 1f);
    public Color m_Color2 = new Color(0.2f, 0.5f, 1f, 1f);

    // Start is called before the first frame update
    void Start()
    {
        // 获取主相机
        mainCam = Camera.main;

        //UpdateByValue();
    }

    public void SetValue(float _value)
    {
        m_value = _value;
        float _height = Mathf.Abs(_value * CharacterManager.Self.CarbonLabelLength);
        m_LabelImage = transform.Find("Label").GetComponent<Image>();
        m_LabelImage.GetComponent<RectTransform>().sizeDelta = new Vector2(100, _height);

        if (m_value > 0)
        {
            gameObject.SetActive(true);
            m_LabelImage.color = m_Color2;

        }
        else if (m_value < 0)
        {
            gameObject.SetActive(true);
            m_LabelImage.color = m_Color1;
        }
        else
        {
            gameObject.SetActive(false);
        }

    }

    private void Update()
    {
        // 让物体正面朝向相机
        //transform.LookAt(transform.position + mainCam.transform.forward);

        // 可选：只绕Y轴旋转（不歪头，更常用）
        Vector3 targetPos = new Vector3(mainCam.transform.position.x, transform.position.y, mainCam.transform.position.z);
        transform.LookAt(targetPos);
    }
}
