using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 路徑圖（地圖資料）：只保存 NodeData，不保存任何 A* 計算用的資料。
/// 規則：m_NodeList[i].Id == i，用 ID 就能直接取得節點。
/// </summary>
public class WaypointGraph
{
    public List<NodeData> m_NodeList = new List<NodeData>();
    private GraphFileIO m_IO = new GraphFileIO();   // 原本只宣告沒有 new，呼叫時會 NullReferenceException

    /// <summary>從 txt 讀入路徑圖。成功回傳 true。</summary>
    public bool Init()
    {
        if (!m_IO.LoadWP()) return false;

        // ★ LoadWP 是把資料讀進「m_IO 自己的」m_NodeList，
        //   要把它拿過來，否則 WaypointGraph 的列表永遠是空的。
        m_NodeList = m_IO.m_NodeList;
        return true;
    }

    /// <summary>用 ID 取得節點，超出範圍回傳 null。</summary>
    public NodeData GetNode(int id)
    {
        if (id < 0 || id >= m_NodeList.Count) return null;
        return m_NodeList[id];
    }

    // 為何這裡不需要 ClearAstartInfo？
    // 老師的 PathNode 身上同時放了地圖資料和 A* 的 G/H/F/Parent，所以地圖要負責清除。
    // 我們把 A* 的資料搬到 AStarNode 了，NodeData 身上沒有東西要清，清除改由 AStarPathfinder 自己做。

    /// <summary>找出指定樓層中，離 pos 最近而且中間沒有牆擋住的節點。</summary>
    public NodeData GetNodeFoemPostsition(Vector3 pos, int iFloor)
    {
        NodeData rnode = null;
        NodeData node;
        int iC = m_NodeList.Count;
        float max = float.MaxValue;
        int wallMask = 1 << LayerMask.NameToLayer("Wall");
        for (int i = 0; i < iC; i++)
        {
            node = m_NodeList[i];
            if (node.Floor != iFloor)
            {
                continue;
            }
            if (Physics.Linecast(pos, node.Position, wallMask)) continue; //偵測路徑上有沒有"Wall"Layer阻擋
            Vector3 vec = node.Position - pos;
            vec.y = 0.0f;               // 只比水平距離
            float mag = vec.magnitude;  // magnitude = 向量的長度，也就是兩點之間的距離
            if (mag < max)
            {
                max = mag;
                rnode = node;
            }
        }

        return rnode;
    }
}
