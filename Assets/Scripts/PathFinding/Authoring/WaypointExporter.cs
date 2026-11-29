using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 編輯用工具：掛在場景中任一個空物件上。
/// 在 Inspector 對這個元件按右鍵（或右上角 ⋮）可以選：
///   Export Waypoints  → 存檔
///   Load Waypoints    → 讀檔，並用黃色 Gizmos 畫出「檔案裡」的路徑圖
///   Verify Save       → 存檔 + 讀檔 + 和場景比對，Console 告訴你有沒有錯
/// </summary>
public class WaypointExporter : MonoBehaviour
{
    public bool m_bShowFileGizmos = true;   // 要不要畫出檔案內容
    private GraphFileIO m_IO = new GraphFileIO();

    [ContextMenu("Export Waypoints")]
    public void Export()
    {
        m_IO.Save();
        Debug.Log("已存檔到 " + GraphFileIO.FilePath);
#if UNITY_EDITOR
        UnityEditor.AssetDatabase.Refresh();     // 讓 Project 視窗馬上看到檔案
#endif
    }

    [ContextMenu("Load Waypoints")]
    public void Load()
    {
        if (!m_IO.LoadWP()) return;
        Debug.Log("讀到 " + m_IO.m_NodeList.Count + " 個節點");
        foreach (NodeData n in m_IO.m_NodeList)
            Debug.Log(n.ToString());
    }

    /// <summary>存檔 → 讀檔 → 把讀回來的資料和場景物件逐一比對。</summary>
    [ContextMenu("Verify Save")]
    public void Verify()
    {
        Export();
        if (!m_IO.LoadWP()) return;

        GameObject[] gos = GameObject.FindGameObjectsWithTag("WP");
        List<GameObject> goList = new List<GameObject>(gos);
        List<NodeData> nodes = m_IO.m_NodeList;
        int nError = 0;

        if (nodes.Count != gos.Length)
        {
            Debug.LogError("節點數量不同：場景 " + gos.Length + " 個，檔案 " + nodes.Count + " 個");
            return;
        }

        for (int i = 0; i < gos.Length; i++)
        {
            Waypoint wp = gos[i].GetComponent<Waypoint>();
            NodeData n = nodes[i];

            if (Vector3.Distance(n.Position, gos[i].transform.position) > 0.001f)
            { nError++; Debug.LogError(gos[i].name + " 座標不同", gos[i]); }
            if (n.Floor != wp.inFloor)
            { nError++; Debug.LogError(gos[i].name + " 樓層不同", gos[i]); }
            if (n.m_bLink != wp.bLink)
            { nError++; Debug.LogError(gos[i].name + " Link 不同", gos[i]); }

            // 場景中每一個鄰居，檔案裡都要有
            int nExpect = 0;
            foreach (GameObject nei in wp.m_Neibores)
            {
                if (nei == null) continue;
                int neiId = goList.IndexOf(nei);
                if (neiId < 0)
                { Debug.LogWarning(gos[i].name + " 的鄰居 " + nei.name + " 沒有 WP Tag", gos[i]); continue; }
                if (!n.IsNeighbor(neiId))
                { nError++; Debug.LogError(gos[i].name + " 少了鄰居 " + nei.name, gos[i]); }
                nExpect++;
            }
            if (n.NeighborCount != nExpect)
            { nError++; Debug.LogError(gos[i].name + " 鄰居數不同：場景 " + nExpect + "，檔案 " + n.NeighborCount, gos[i]); }
        }

        if (nError == 0) Debug.Log("<color=green>存檔驗證通過：" + nodes.Count + " 個節點全部正確</color>");
        else Debug.LogError("存檔驗證失敗，共 " + nError + " 個錯誤");
    }

    // 畫出「檔案裡」的路徑圖：黃色圓圈 = 有存進檔案的路徑點（Link 點為紫色），黃線 = 檔案裡的連線。
    // 線往上抬一點，才不會和 Waypoint 的綠線疊在一起。
    // 沒有黃圈的路徑點 = 還沒存檔（例如新加的或移動過的）。
    private void OnDrawGizmos()
    {
        if (!m_bShowFileGizmos || m_IO.m_NodeList == null) return;

        Vector3 vUp = Vector3.up * 0.1f;
        foreach (NodeData n in m_IO.m_NodeList)
        {
            Gizmos.color = n.m_bLink ? Color.magenta : Color.yellow;
            Gizmos.DrawWireSphere(n.Position, 0.3f);

            Gizmos.color = Color.yellow;
            foreach (int id in n.NeighborIds)
                Gizmos.DrawLine(n.Position + vUp, m_IO.m_NodeList[id].Position + vUp);
        }
    }
}