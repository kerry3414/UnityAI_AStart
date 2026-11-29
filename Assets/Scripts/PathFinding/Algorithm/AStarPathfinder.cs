using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum ePathNodeState
{
    NODE_NONE = -1,
    NODE_OPENED,
    NODE_CLOSED
};
public class AStarNode
{
    public NodeData data;
    public AStarNode parent;
    public float g, h, f;
    public ePathNodeState state;
    public List<AStarNode> neighbors; 
}
public class AStarPathfinder
{
    WaypointGraph m_Terrain;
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
    }

    //獲取路徑
    public List<Vector3> GetPath() 
    {
        return m_PathList;
    }

    private bool CheackCloseList(AStarNode node) 
    {
        foreach (AStarNode n in m_ClossList) 
        {
            if (n == node) return true;
        }
        return false;
    }

    private AStarNode GetBeatNode() 
    {
        AStarNode rn = null;

        float fMax = 10000.0f;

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

    public bool PerformAStart(Vector3 sPos, Vector3 ePos) 
    {
        int iSF = 0;
        int iEF = 0;
        if(sPos.y > 4) iSF = 1;
        if(ePos.y > 4) iEF = 1;

        NodeData sNode = m_Terrain.GetNodeFoemPostsition(sPos, iSF);
        NodeData eNode = m_Terrain.GetNodeFoemPostsition(ePos, iEF);
        if (sNode == null || eNode == null)
        {
            Debug.Log("Can not find node in AStar map");
            return false;
        } else if (sNode == eNode) 
        {
            return true;
        }

        m_OpenList.Clear();
        m_ClossList.Clear();
        m_Terrain.ClearAstartInfo(); //為何他的清除特別不一樣?
        NodeData nNode;
        NodeData cNode;
        m_OpenList.Add(sNode);

        while (m_OpenList.Count > 0)
        {
            Debug.Log("AAA");

        }
    }
}
