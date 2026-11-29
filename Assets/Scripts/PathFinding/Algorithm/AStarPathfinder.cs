using System.Collections.Generic;
using UnityEngine;

public enum ePathNodeState
{
    NODE_NONE = -1,
    NODE_OPENED,
    NODE_CLOSED
};

/// <summary>
/// A* 計算用的「計算卡」：包住一個 NodeData，再加上 A* 需要的暫存資料。
/// 地圖資料（位置、樓層、鄰居 ID）看 data；G/H/F/Parent 只在這裡。
/// </summary>
public class AStarNode
{
    public NodeData data;                                   // 對應的地圖節點
    public AStarNode parent;                                // 從哪個節點走過來的
    public float g, h, f;                                   // G = 已走距離，H = 估計剩餘距離，F = G + H
    public ePathNodeState state = ePathNodeState.NODE_NONE;
    public List<AStarNode> neighbors = new List<AStarNode>(); // 由 data.NeighborIds 轉換而來
}

public class AStarPathfinder
{
    WaypointGraph m_Terrain;
    List<AStarNode> m_Nodes;        // ★ 所有計算卡，m_Nodes[i] 對應 m_Terrain.m_NodeList[i]
    List<AStarNode> m_OpenList;
    List<AStarNode> m_ClossList;

    List<Vector3> m_PathList;

    static public AStarPathfinder m_Instance;

    //初始化
    public void Init(WaypointGraph terrain)
    {
        m_Terrain = terrain;
        m_OpenList = new List<AStarNode>();
        m_ClossList = new List<AStarNode>();
        m_PathList = new List<Vector3>();
        m_Instance = this;
        BuildAStarNodes();
    }

    /// <summary>
    /// ★ 這就是原本缺少的「銜接」：
    /// 1. 每個 NodeData 做一張 AStarNode 計算卡（index 相同）
    /// 2. 把鄰居從「ID 數字」換成「AStarNode 參照」，之後 A* 迴圈就能像老師的寫法一樣直接用 neighbors
    /// 路徑圖重新讀檔後要再呼叫一次 Init。
    /// </summary>
    private void BuildAStarNodes()
    {
        m_Nodes = new List<AStarNode>();
        foreach (NodeData d in m_Terrain.m_NodeList)
        {
            AStarNode n = new AStarNode();
            n.data = d;
            m_Nodes.Add(n);
        }

        foreach (AStarNode n in m_Nodes)
        {
            foreach (int id in n.data.NeighborIds)
            {
                if (id >= 0 && id < m_Nodes.Count)
                {
                    n.neighbors.Add(m_Nodes[id]);
                }
            }
        }
    }

    /// <summary>NodeData → 它的計算卡。</summary>
    private AStarNode ToAStarNode(NodeData d)
    {
        if (d == null || d.Id < 0 || d.Id >= m_Nodes.Count) return null;
        return m_Nodes[d.Id];
    }

    /// <summary>清掉上一次尋路留下的 G/H/F/Parent（對應老師 WayPointTerrain.ClearAStarInfo）。</summary>
    private void ClearAStarInfo()
    {
        foreach (AStarNode n in m_Nodes)
        {
            n.parent = null;
            n.g = 0.0f;
            n.h = 0.0f;
            n.f = 0.0f;
            n.state = ePathNodeState.NODE_NONE;
        }
    }

    //獲取路徑
    public List<Vector3> GetPath()
    {
        return m_PathList;
    }

    private AStarNode GetBeatNode()
    {
        AStarNode rn = null;

        float fMax = float.MaxValue;    // 原本 10000，路徑很長時會找不到節點

        foreach (AStarNode n in m_OpenList)
        {
            if (n.f < fMax)
            {
                fMax = n.f;
                rn = n;
            }
        }
        m_OpenList.Remove(rn);

        return rn;
    }

    /// <summary>路徑 = 起點座標 → 節點們 → 終點座標。</summary>
    private void BuildPath(Vector3 sPos, Vector3 ePos, AStarNode sNode, AStarNode eNode)
    {
        m_PathList.Clear();

        m_PathList.Add(sPos);

        if (sNode == eNode)
        {
            m_PathList.Add(sNode.data.Position);
        }
        else
        {
            AStarNode pNode = eNode;
            while (pNode != null)
            {
                m_PathList.Insert(1, pNode.data.Position);
                pNode = pNode.parent;
            }
        }

        m_PathList.Add(ePos);
    }

    public bool PerformAStart(Vector3 sPos, Vector3 ePos)
    {
        int iSF = 0;
        int iEF = 0;
        if (sPos.y > 4) iSF = 1;
        if (ePos.y > 4) iEF = 1;

        // ★ 地圖回傳的是 NodeData，要換成計算卡才能放進 Open List
        AStarNode sNode = ToAStarNode(m_Terrain.GetNodeFoemPostsition(sPos, iSF));
        AStarNode eNode = ToAStarNode(m_Terrain.GetNodeFoemPostsition(ePos, iEF));
        if (sNode == null || eNode == null)
        {
            Debug.Log("Can not find node in AStar map");
            return false;
        }
        else if (sNode == eNode)
        {
            BuildPath(sPos, ePos, sNode, eNode);   // 原本直接 return true，路徑沒有建立
            return true;
        }

        m_OpenList.Clear();
        m_ClossList.Clear();
        ClearAStarInfo();
        AStarNode nNode;
        AStarNode cNode;
        m_OpenList.Add(sNode);

        while (m_OpenList.Count > 0)
        {
            cNode = GetBeatNode();
            if (cNode == null)
            {
                Debug.Log("Get Best Node error.");
                return false;
            }
            else if (cNode == eNode)
            {
                BuildPath(sPos, ePos, sNode, eNode);
                return true;
            }

            int inNei = cNode.neighbors.Count;
            Vector3 vDist;
            for (int i = 0; i < inNei; i++)
            {
                nNode = cNode.neighbors[i];
                if (nNode.state == ePathNodeState.NODE_CLOSED)
                {
                    continue;
                }
                else if (nNode.state == ePathNodeState.NODE_OPENED)
                {
                    // 已經在 Open List：如果從 cNode 走過去比較近，就更新
                    vDist = cNode.data.Position - nNode.data.Position;
                    float fNewG = cNode.g + vDist.magnitude;
                    if (fNewG < nNode.g)
                    {
                        nNode.g = fNewG;
                        nNode.f = nNode.g + nNode.h;
                        nNode.parent = cNode;
                    }
                    continue;
                }
                // 第一次碰到：算 G/H/F，放進 Open List
                nNode.state = ePathNodeState.NODE_OPENED;
                vDist = cNode.data.Position - nNode.data.Position;
                nNode.g = cNode.g + vDist.magnitude;
                vDist = eNode.data.Position - nNode.data.Position;
                nNode.h = vDist.magnitude;
                nNode.f = nNode.g + nNode.h;
                nNode.parent = cNode;
                m_OpenList.Add(nNode);
            }

            cNode.state = ePathNodeState.NODE_CLOSED;
            m_ClossList.Add(cNode);
        }

        // Open List 用完還沒碰到終點 = 兩點之間沒有連通的路
        return false;
    }
}
