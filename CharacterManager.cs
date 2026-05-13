using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterManager : MonoBehaviour
{
    public static CharacterManager Self;

    [HideInInspector]
    public GameObject m_LabelItem;
    public StationItem[] m_StationList;
    Transform CharacterParent;

    [Header("公共参数")]
    [Tooltip("碳排碳汇条长度系数")]
    public float CarbonLabelLength = 100;
    [Tooltip("角色在这个时间内生成完成(分钟)")]
    public float GenerationEndTime = 5;

    [Header("慢走人参数")]
    [Tooltip("移动速度 m/s")]
    public float WalkSpeed = 1.5f;
    [Tooltip("碳排碳汇值")]
    public float CarbonValue_Walk = 10;
    [Tooltip("进流量")]
    public float[] m_inflow_Walk;
    [Tooltip("出流量")]
    public float[] m_outflow_Walk;

    [Header("快走人参数")]
    [Tooltip("移动速度 m/s")]
    public float RunSpeed = 3f;
    [Tooltip("碳排碳汇值")]
    public float CarbonValue_Run = 20;
    [Tooltip("进流量")]
    public float[] m_inflow_Run;
    [Tooltip("出流量")]
    public float[] m_outflow_Run;

    [Header("骑车人参数")]
    [Tooltip("移动速度 m/s")]
    public float BicycleSpeed = 5f;
    [Tooltip("碳排碳汇值")]
    public float CarbonValue_Bicycle = 30;
    [Tooltip("进流量")]
    public float[] m_inflow_Bicycle;
    [Tooltip("出流量")]
    public float[] m_outflow_Bicycle;


    List<GameObject> m_PrefabList_Walk = new List<GameObject>();
    List<GameObject> m_PrefabList_Run = new List<GameObject>();
    List<GameObject> m_PrefabList_Bike = new List<GameObject>();

    private void Awake()
    {
        Self = this;

        System.Object Tmp = Resources.Load("Model/LabelCanvas");
        m_LabelItem = (GameObject)Tmp;
    }

    // Start is called before the first frame update
    void Start()
    {
        CharacterParent = GameObject.Find("CharacterParent").transform;

        float[,]  MatrixWalk = IpfFlowEstimation.G_CalculateIPF(m_inflow_Walk, m_outflow_Walk);
        System.Object[] tmpObject1 = Resources.LoadAll("Model/NPC/Roam");
        for (int i = 0; i < tmpObject1.Length; i++)
        {
            m_PrefabList_Walk.Add((GameObject)tmpObject1[i]);
        }

        float[,] MatrixRun = IpfFlowEstimation.G_CalculateIPF(m_inflow_Run, m_outflow_Run);
        System.Object[] tmpObject2 = Resources.LoadAll("Model/NPC/Run");
        for (int i = 0; i < tmpObject2.Length; i++)
        {
            m_PrefabList_Run.Add((GameObject)tmpObject2[i]);
        }

        float[,] MatrixBike = IpfFlowEstimation.G_CalculateIPF(m_inflow_Bicycle, m_outflow_Bicycle);
        System.Object[] tmpObject3 = Resources.LoadAll("Model/NPC/Bike");
        for (int i = 0; i < tmpObject3.Length; i++)
        {
            m_PrefabList_Bike.Add((GameObject)tmpObject3[i]);
        }




        StartMoveItem(m_PrefabList_Walk, MatrixWalk, WalkSpeed, CarbonValue_Walk, -4.95f, 4.95f);
        StartMoveItem(m_PrefabList_Run, MatrixRun, RunSpeed, CarbonValue_Run, -4.95f, 4.95f);
        StartMoveItem(m_PrefabList_Bike, MatrixBike, BicycleSpeed, CarbonValue_Bicycle, -2.75f, 2.75f);


        IpfFlowEstimation.PrintMatrix("慢行人计算结果", MatrixWalk);
    }

    void StartMoveItem(List<GameObject> ObjList, float[,] _Matrix, float _speed, float _CarbonValue, float minZ, float maxZ)
    {
        StartCoroutine(WalkLogic(ObjList, _Matrix, _speed, _CarbonValue, minZ, maxZ));
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    IEnumerator WalkLogic(List<GameObject> ObjList, float[,] _MatrixWalk, float _speed, float _CarbonValue, float minZ, float maxZ)
    {
        float WaitTime = UnityEngine.Random.Range(0,3f);
        List<PathPlanning> PathList = new List<PathPlanning>();
        List<MoveItem> m_MoveList = new List<MoveItem>();

        int rowCount = _MatrixWalk.GetLength(0);
        int colCount = _MatrixWalk.GetLength(1);

        yield return new WaitForSeconds(WaitTime);

        for (int i = 0; i < rowCount; i++)
        {
            for (int j = 0; j < colCount; j++)
            {
                int _value = (int)Mathf.Round(_MatrixWalk[i, j]);

                if (_value > 0)
                {
                    for (int k = 0; k < _value; k++)
                    {
                        PathPlanning tmp = new PathPlanning();
                        tmp.StartStationId = i;
                        tmp.EndStationId = j;

                        PathList.Add(tmp);
                    }
                    
                }
            }
        }

        // 直接乱序
        PathList.Shuffle();

        float waittime = 1f;
        if (PathList.Count>0)
        {
            waittime = GenerationEndTime * 60f / PathList.Count;
        }

        yield return 1;

        for (int i = 0; i < PathList.Count; i++)
        {
            int _randPrefab = UnityEngine.Random.Range(0, ObjList.Count);

            Vector3 startPos = m_StationList[PathList[i].StartStationId].GetRandomPostion(minZ, maxZ);
            Vector3 endPos = m_StationList[PathList[i].EndStationId].GetRandomPostion(minZ, maxZ);

            Vector3 dir = endPos - startPos;
            dir.y = 0;

            Quaternion rot = dir.sqrMagnitude > 0.001f
                ? Quaternion.LookRotation(dir)
                : Quaternion.identity;

            MoveItem tmp = GameObject.Instantiate(
                ObjList[_randPrefab],
                startPos,
                rot,
                CharacterParent
            ).GetComponent<MoveItem>();

            tmp.SetTagert(m_StationList[PathList[i].EndStationId], _CarbonValue, _speed, minZ, maxZ);

            m_MoveList.Add(tmp);
            yield return new WaitForSeconds(waittime);
        }
    }
}

public class PathPlanning
{
    public int StartStationId;
    public int EndStationId;

}

public static class ListExtensions
{
    // 乱序 List（原地修改，不生成新列表）
    public static void Shuffle<T>(this List<T> list)
    {
        System.Random rnd = new System.Random();
        int n = list.Count;
        while (n > 1)
        {
            n--;
            int k = rnd.Next(n + 1);
            T value = list[k];
            list[k] = list[n];
            list[n] = value;
        }
    }
}