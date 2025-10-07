using UnityEngine;

public class SpotlightToggle : MonoBehaviour
{
    public GameObject spotlight;  // 聚光灯对象
    private Light spotlightLight;  // 聚光灯组件

    void Start()
    {
        // 获取聚光灯的 Light 组件
        if (spotlight != null)
        {
            spotlightLight = spotlight.GetComponent<Light>();
            if (spotlightLight == null || spotlightLight.type != LightType.Spot)
            {
                Debug.LogError("指定的物体必须是一个聚光灯！");
            }
        }
        else
        {
            Debug.LogError("未指定聚光灯对象！");
        }
    }

    void Update()
    {
        // 检测鼠标点击
        if (Input.GetMouseButtonDown(0))  // 0是鼠标左键
        {
            RaycastHit hit;
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);  // 获取从鼠标位置发出的射线

            if (Physics.Raycast(ray, out hit))
            {
                // 判断射线是否点击到Cube对象
                if (hit.transform.CompareTag("InteractiveCube"))
                {
                    ToggleSpotlight();
                }
            }
        }
    }

    void ToggleSpotlight()
    {
        // 切换聚光灯的开关状态
        if (spotlightLight != null)
        {
            spotlightLight.enabled = !spotlightLight.enabled;
        }
    }
}
