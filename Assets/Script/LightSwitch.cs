using UnityEngine;

public class LightSwitch : MonoBehaviour
{
    public Light targetLight;  // 用于控制的灯光对象
    public Camera playerCamera; // 手动指定玩家摄像机
    public float rayDistance = 50f; // 射线检测的最大距离

    void Start()
    {
        if (playerCamera == null)
        {
            playerCamera = Camera.main;
        }
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = playerCamera.ScreenPointToRay(Input.mousePosition);  // 从鼠标位置发射射线
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, rayDistance))
            {
                Debug.Log("Ray hit: " + hit.collider.name);

                if (hit.collider.CompareTag("Lightswitch"))
                {
                    if (targetLight != null)
                    {
                        Debug.Log("Target Light: " + targetLight.name);
                        Debug.Log("Light Enabled: " + targetLight.enabled);

                        targetLight.enabled = !targetLight.enabled;
                        Debug.Log("Light toggled: " + targetLight.enabled);
                    }
                    else
                    {
                        Debug.LogWarning("Target Light is not assigned!");
                    }
                }
            }
        }
    }
}
