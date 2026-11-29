using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaypointGraph
{
    public List<NodeData> m_NodeList;
    public GameObject[] m_Walls;
    public GraphFileIO Load;

    public void Init() 
    {
        m_Walls = GameObject.FindGameObjectsWithTag("Wall");
        m_NodeList = new List<NodeData>();

        Load.LoadWP();
    }

    public void ClearAstartInfo() 
    {
        foreach (NodeData node in m_NodeList)
        {
        
        }
    }
    public NodeData GetNodeFoemPostsition(Vector3 pos, int iFloor) 
    {
        NodeData rnode = null;
        NodeData node;
        int iC = m_NodeList.Count;
        float max = 100000.0f;
        for (int i = 0; i < iC; i++)
        {
            node = m_NodeList[i];
            if (node.Floor != iFloor)
            {
                continue;
            }
            if (Physics.Linecast(pos, node.Position, 1 << LayerMask.NameToLayer("Wall"))) continue; //偵測路徑上有沒有"wall"Layer阻擋
            Vector3 vec = node.Position - pos;
            vec.y = 0.0f;
            float mag = vec.magnitude; //magnitude是什麼?
            if (mag < max) 
            {
                max = mag;
                rnode = node; 
            }
        }

        return rnode;
    }
}
