using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;   // 專案設定是「新版 Input System」，舊的 Input.mousePosition 會直接報錯

/// <summary>
/// 滑鼠點擊地面 → 向 Manager 要路徑 → 交給 PathRenderer 畫出來。
/// （對應老師 CMain 的 Update() 裡 GetMouseButtonDown 那一段）
/// 這支腳本只負責「輸入」，不建立地圖、不跑 A*、不畫線。
/// </summary>
public class ClickToPathInput : MonoBehaviour
{
    [Tooltip("路線的起點（場景中的任一物件，例如一個 Capsule）")]
    public Transform m_StartPoint;

    [Tooltip("可以不拖，留空會自動在場景中尋找")]
    public PathFindingManager m_Manager;

    [Tooltip("可以不拖，留空會自動在場景中尋找")]
    public PathRenderer m_Renderer;

    private int m_GroundMask;

    void Start()
    {
        if (m_Manager == null) m_Manager = FindFirstObjectByType<PathFindingManager>();
        if (m_Renderer == null) m_Renderer = FindFirstObjectByType<PathRenderer>();

        if (m_StartPoint == null) Debug.LogError("ClickToPathInput：請在 Inspector 指定起點 m_StartPoint", this);
        if (m_Manager == null) Debug.LogError("ClickToPathInput：場景中找不到 PathFindingManager", this);
        if (m_Renderer == null) Debug.LogError("ClickToPathInput：場景中找不到 PathRenderer", this);

        m_GroundMask = 1 << LayerMask.NameToLayer("Terrain");
    }

    void Update()
    {
        // Mouse.current 在沒有接滑鼠的裝置上會是 null
        if (Mouse.current == null) return;

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            ClickMouse();
        }
    }

    public void ClickMouse()
    {
        if (m_StartPoint == null || m_Manager == null || m_Renderer == null) return;

        Vector2 mousePos = Mouse.current.position.ReadValue();
        Ray r = Camera.main.ScreenPointToRay(mousePos);
        RaycastHit rh;
        if (!Physics.Raycast(r, out rh, 1000.0f, m_GroundMask))
        {
            return;     // 沒有點到地面
        }

        List<Vector3> path = m_Manager.FindPath(m_StartPoint.position, rh.point);
        if (path == null)
        {
            Debug.Log("找不到路徑");
            m_Renderer.Clear();
            return;
        }

        m_Renderer.DrawPath(path);
    }
}
