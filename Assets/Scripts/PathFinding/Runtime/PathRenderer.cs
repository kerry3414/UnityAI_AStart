using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 用 LineRenderer 把路徑畫在遊戲畫面上（作業規定不能用 Gizmo）。
/// （對應老師 CMain 的 OnDrawGizmos() 畫藍線那一段）
/// 只負責「畫」：給它一串座標就畫，不知道路徑是怎麼來的。
/// </summary>
[RequireComponent(typeof(LineRenderer))]   // 掛這支腳本時，Unity 會自動確保物件上有 LineRenderer
public class PathRenderer : MonoBehaviour
{
    [Tooltip("線往上抬多高，避免和地板重疊閃爍")]
    public float m_HeightOffset = 0.2f;

    public float m_Width = 0.15f;
    public Color m_StartColor = Color.red;
    public Color m_EndColor = Color.blue;

    private LineRenderer m_Line;

    void Awake()
    {
        m_Line = GetComponent<LineRenderer>();

        m_Line.useWorldSpace = true;        // 座標用世界座標，不受這個物件的位置影響
        m_Line.startWidth = m_Width;
        m_Line.endWidth = m_Width;
        m_Line.startColor = m_StartColor;   // SetColors() 已經淘汰，改用 startColor / endColor
        m_Line.endColor = m_EndColor;

        // 沒有材質的 LineRenderer 會畫成粉紅色或看不見。
        // Sprites/Default 支援頂點顏色，上面設的紅到藍漸層才會出現。
        if (m_Line.sharedMaterial == null)
        {
            m_Line.material = new Material(Shader.Find("Sprites/Default"));
        }

        Clear();
    }

    /// <summary>畫出路徑。</summary>
    public void DrawPath(List<Vector3> path)
    {
        if (path == null || path.Count < 2)
        {
            Clear();
            return;
        }

        // 老師的 Gizmo 版本是一段一段畫線（DrawLine(i, i+1)）；
        // LineRenderer 的做法不同：先告訴它有幾個點，再把每個點放進去，它會自動連起來。
        m_Line.positionCount = path.Count;
        for (int i = 0; i < path.Count; i++)
        {
            Vector3 p = path[i];
            p.y += m_HeightOffset;
            m_Line.SetPosition(i, p);
        }
    }

    /// <summary>清掉目前的線。</summary>
    public void Clear()
    {
        m_Line.positionCount = 0;
    }
}
