using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PathRenderer
{
    private LineRenderer pathLine;

    public void DrawPath() 
    {
        List<Vector3> path = AStarPathfinder.m_Instance.GetPath();
        pathLine.SetColors(Color.red, Color.blue);
        int iCount = path.Count - 1;
        int i;
        for (i = 0; i < iCount; i++)
        {
            Vector3 sPos = path[i];
            sPos.y += 1.0f;
            Vector3 ePos = path[i + 1];
            ePos.y += 1.0f;
        }
    }
}
