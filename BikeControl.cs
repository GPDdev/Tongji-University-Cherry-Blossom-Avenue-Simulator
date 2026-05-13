using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BikeControl : MoveItem
{
    Animator m_Animator1;
    Animator m_Animator2;

    // Start is called before the first frame update

    protected override void Start()
    {
        base.Start();
        m_Animator1 = transform.GetChild(0).GetComponent<Animator>();
        m_Animator2 = transform.GetChild(1).GetComponent<Animator>();

        m_Animator1.SetTrigger("Easy Pedaling");
        m_Animator2.SetTrigger("Easy Pedaling");

        Debug.Log("Start-----------");
    }



}
