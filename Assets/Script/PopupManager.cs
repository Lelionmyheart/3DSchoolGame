using UnityEngine;
using UnityEngine.UI;

public class PopupManager : MonoBehaviour
{
    public GameObject popupPanel;  // 弹窗面板
    public Button xButton;         // X按钮
    public Button enterButton;     // Enter按钮
    public string targetTag = "saoba";  // 扫把的标签（修改为 saoba）

    private bool popupActive = false;  // 弹窗是否激活

    void Start()
    {
        // 初始状态下，弹窗是隐藏的
        popupPanel.SetActive(false);

        // 为按钮添加点击事件监听
        xButton.onClick.AddListener(ClosePopup);
        enterButton.onClick.AddListener(ClosePopup);
    }

    void Update()
    {
        // 检测鼠标左键点击
        if (Input.GetMouseButtonDown(0))  // 0表示鼠标左键点击
        {
            // 发射射线从摄像机到鼠标点击的位置
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            // 如果射线碰到物体
            if (Physics.Raycast(ray, out hit))
            {
                // 判断射线碰到的物体的标签是否为"saoba"（扫把）
                if (hit.transform.CompareTag(targetTag))
                {
                    // 如果是扫把，显示弹窗
                    if (!popupActive)
                    {
                        popupPanel.SetActive(true);
                        popupActive = true;
                    }
                }
            }
        }
    }

    // 关闭弹窗的函数
    void ClosePopup()
    {
        // 关闭弹窗
        popupPanel.SetActive(false);
        popupActive = false;
    }
}
