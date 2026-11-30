using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 尋路系統的「對外窗口」。
/// 負責：遊戲開始時讀檔建圖、建立 A*；之後任何人要找路都只呼叫 FindPath()。
/// （對應老師 CMain 的 Start()：建立 WayPointTerrain 和 AStar）
/// 之後 AI 課的 NPC 也只要找這支腳本拿路徑，不用知道 txt 和 A* 的細節。
/// </summary>
public class PathFindingManager : MonoBehaviour
{
    public static PathFindingManager Instance { get; private set; }

    private WaypointGraph m_Graph;
    private AStarPathfinder m_AStar;

    /// <summary>讀檔成功、可以開始找路了嗎？</summary>
    public bool IsReady { get; private set; }

    // 用 Awake 而不是 Start：確保其他腳本在 Start() 裡用到 Manager 時，圖已經建好了
    void Awake()
    {
        Instance = this;

        m_Graph = new WaypointGraph();
        if (!m_Graph.Init())
        {
            Debug.LogError("PathFindingManager：讀不到路徑檔 " + GraphFileIO.FilePath + "，請先用 WaypointExporter 匯出");
            return;
        }

        m_AStar = new AStarPathfinder();
        m_AStar.Init(m_Graph);

        IsReady = true;
        Debug.Log("PathFindingManager：已讀入 " + m_Graph.m_NodeList.Count + " 個節點");
    }

    /// <summary>
    /// 找出從 start 到 end 的路徑。
    /// 成功回傳座標列表（起點 → 路徑點們 → 終點），失敗回傳 null。
    /// </summary>
    public List<Vector3> FindPath(Vector3 start, Vector3 end)
    {
        if (!IsReady) return null;

        if (!m_AStar.PerformAStart(start, end)) return null;

        // 回傳一份「複本」：A* 下次找路會清空自己的列表，
        // 如果直接把同一個列表交出去，拿到的人手上的路徑會突然被改掉。
        return new List<Vector3>(m_AStar.GetPath());
    }
}
