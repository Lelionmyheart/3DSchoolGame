using UnityEngine;

public class CubeClick : MonoBehaviour
{
    public PopupManager1 popupManager1; // 引用 PopupManager 脚本

    void Update()
    {
        if (Input.GetMouseButtonDown(0)) // 左键点击
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit))
            {
                Debug.Log("Ray hit: " + hit.collider.name); // 打印被点击的物体名称

                if (hit.collider.name == "幕布") // 确保点击的物体是幕布
                {
                    Debug.Log("点击了幕布，显示弹窗");
                    popupManager1.ShowPopup(); // 显示弹窗
                }
            }
        }
    }
}
