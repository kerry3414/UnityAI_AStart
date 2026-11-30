using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ClickToPathInput : MonoBehaviour
{
    public GameObject m_Control;
    private bool m_bAStart = false;
    private WaypointGraph m_wayPoint;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        m_wayPoint = new WaypointGraph();
        m_wayPoint.Init();

        AStarPathfinder aStart = new AStarPathfinder();
        aStart.Init(m_wayPoint);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ClickMouse() 
    {
        Ray r = Camera.main.ScreenPointToRay( Input.mousePosition );
        RaycastHit rh;
        if (Physics.Raycast(r, out rh, 1000.0f,1 << LayerMask.NameToLayer("Terrain"))) 
        {
            m_bAStart = AStarPathfinder.m_Instance.PerformAStart(m_Control.transform.position, rh.point);
            Debug.Log(m_bAStart);
        }
    }
}
