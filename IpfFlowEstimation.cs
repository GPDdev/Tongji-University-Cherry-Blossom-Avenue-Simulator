using System;
using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using UnityEngine;


public class IpfFlowEstimation : MonoBehaviour
{
    //慢走 先验偏好矩阵
    public static float[,] S_walk = new float[,]
    {
        { 0,     0.714f},
        { 0.429f, 0,}
    };

    //快走 先验偏好矩阵
    public static float[,] S_Run = new float[,]
    {
        { 0,     0.714f},
        { 0.429f, 0,}
    };

    //骑车 先验偏好矩阵
    public static float[,] S_Bike = new float[,]
    {
        { 0,     0.714f},
        { 0.429f, 0,}
    };

    //汽车 先验偏好矩阵
    public static float[,] S_Car = new float[,]
    {
        { 0,     0.714f},
        { 0.429f, 0,}
    };

    [Header("迭代配置")]
    public static int maxIter = 1000;                 // 最大迭代次数
    public static float tol = 1e-6f;                  // 收敛误差阈值

    public static float[,] G_CalculateIPF(float[] _inflow, float[] _outflow)
    {
        return CalculateIPF(_inflow, _outflow, S_walk, maxIter, tol);
    }

    /// <summary>
    /// 核心IPF算法实现（纯Unity原生，无第三方依赖）
    /// </summary>
    /// <param name="inflow">行目标流量</param>
    /// <param name="outflow">列目标流量</param>
    /// <param name="S">先验矩阵</param>
    /// <param name="maxIter">最大迭代次数</param>
    /// <param name="tol">收敛阈值</param>
    /// <returns>估算的流量矩阵</returns>
    private static float[,] CalculateIPF(float[] inflow, float[] outflow, float[,] S, int maxIter, float tol)
    {
        int rowCount = inflow.Length;
        int colCount = outflow.Length;

        // 深拷贝先验矩阵作为初始矩阵T（避免修改原数组）
        float[,] T = new float[rowCount, colCount];
        for (int i = 0; i < rowCount; i++)
        {
            for (int j = 0; j < colCount; j++)
            {
                T[i, j] = S[i, j];
            }
        }

        // 初始化：每行标准化后乘以对应流入量
        for (int i = 0; i < rowCount; i++)
        {
            // 计算行和
            float rowSum = 0;
            for (int j = 0; j < colCount; j++)
            {
                rowSum += T[i, j];
            }
            // 避免除以0
            rowSum = rowSum == 0 ? 1.0f : rowSum;

            // 标准化行 + 乘以流入量
            for (int j = 0; j < colCount; j++)
            {
                T[i, j] = (T[i, j] / rowSum) * inflow[i];
            }
        }

        // 迭代过程
        for (int iter = 0; iter < maxIter; iter++)
        {
            // 1. 列调整：按列和与流出量的比例调整
            float[] colSums = new float[colCount];
            float[] colFactors = new float[colCount];
            // 计算列和
            for (int j = 0; j < colCount; j++)
            {
                colSums[j] = 0;
                for (int i = 0; i < rowCount; i++)
                {
                    colSums[j] += T[i, j];
                }
                // 计算列调整因子（避免除以0）
                colFactors[j] = colSums[j] > 0 ? outflow[j] / colSums[j] : 1.0f;
            }
            // 应用列因子
            for (int i = 0; i < rowCount; i++)
            {
                for (int j = 0; j < colCount; j++)
                {
                    T[i, j] *= colFactors[j];
                }
            }

            // 2. 行调整：按行和与流入量的比例调整
            float[] rowSums = new float[rowCount];
            float[] rowFactors = new float[rowCount];
            // 计算行和
            for (int i = 0; i < rowCount; i++)
            {
                rowSums[i] = 0;
                for (int j = 0; j < colCount; j++)
                {
                    rowSums[i] += T[i, j];
                }
                // 计算行调整因子（避免除以0）
                rowFactors[i] = rowSums[i] > 0 ? inflow[i] / rowSums[i] : 1.0f;
            }
            // 应用行因子
            for (int i = 0; i < rowCount; i++)
            {
                for (int j = 0; j < colCount; j++)
                {
                    T[i, j] *= rowFactors[i];
                }
            }

            // 3. 检查收敛性
            float rowError = 0;
            float colError = 0;

            // 计算行误差（无穷范数）
            for (int i = 0; i < rowCount; i++)
            {
                float currentRowSum = 0;
                for (int j = 0; j < colCount; j++)
                {
                    currentRowSum += T[i, j];
                }
                rowError = Mathf.Max(rowError, Mathf.Abs(currentRowSum - inflow[i]));
            }

            // 计算列误差（无穷范数）
            for (int j = 0; j < colCount; j++)
            {
                float currentColSum = 0;
                for (int i = 0; i < rowCount; i++)
                {
                    currentColSum += T[i, j];
                }
                colError = Mathf.Max(colError, Mathf.Abs(currentColSum - outflow[j]));
            }

            // 满足收敛条件则退出迭代
            if (Mathf.Max(rowError, colError) < tol)
            {
                Debug.Log($"迭代收敛，迭代次数：{iter + 1}");
                break;
            }
        }

        return T;
    }

    /// <summary>
    /// 打印矩阵到Unity控制台
    /// </summary>
    public static void PrintMatrix(string title, float[,] matrix)
    {
        int rowCount = matrix.GetLength(0);
        int colCount = matrix.GetLength(1);

        Debug.Log($"=== {title} ===");
        string matrixStr = "";
        for (int i = 0; i < rowCount; i++)
        {
            for (int j = 0; j < colCount; j++)
            {
                // 四舍五入到整数，保持和Python版一致的输出格式
                matrixStr += $"{Mathf.Round(matrix[i, j])}\t";
            }
            matrixStr += "\n";
        }
        Debug.Log(matrixStr);
    }

    /// <summary>
    /// 打印矩阵行和到Unity控制台
    /// </summary>
    private void PrintRowSums(string title, float[,] matrix)
    {
        int rowCount = matrix.GetLength(0);
        int colCount = matrix.GetLength(1);

        Debug.Log($"=== {title} ===");
        string rowSumStr = "";
        for (int i = 0; i < rowCount; i++)
        {
            float sum = 0;
            for (int j = 0; j < colCount; j++)
            {
                sum += matrix[i, j];
            }
            rowSumStr += $"{Mathf.Round(sum)}\t";
        }
        Debug.Log(rowSumStr);
    }

    /// <summary>
    /// 打印矩阵列和到Unity控制台
    /// </summary>
    private void PrintColSums(string title, float[,] matrix)
    {
        int rowCount = matrix.GetLength(0);
        int colCount = matrix.GetLength(1);

        Debug.Log($"=== {title} ===");
        string colSumStr = "";
        for (int j = 0; j < colCount; j++)
        {
            float sum = 0;
            for (int i = 0; i < rowCount; i++)
            {
                sum += matrix[i, j];
            }
            colSumStr += $"{Mathf.Round(sum)}\t";
        }
        Debug.Log(colSumStr);
    }
}
