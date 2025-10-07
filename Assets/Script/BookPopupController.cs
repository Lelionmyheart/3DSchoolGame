using UnityEngine;
using UnityEngine.UI;

public class BookPopupController : MonoBehaviour
{
    // 公有变量：弹窗、关闭按钮
    public GameObject bookPopup;  // 名为“books”的弹窗
    public Button closeButtonX;  // 关闭按钮（"X"按钮）
    public Button closeButtonEnter;  // 关闭按钮（"Enter"按钮）

    private Camera mainCamera;

    void Start()
    {
        // 获取主摄像头
        mainCamera = Camera.main;

        // 初始状态隐藏弹窗
        bookPopup.SetActive(false);

        // 为关闭按钮添加事件
        closeButtonX.onClick.AddListener(ClosePopup);
        closeButtonEnter.onClick.AddListener(ClosePopup);
    }

    void Update()
    {
        // 检测鼠标点击
        if (Input.GetMouseButtonDown(0))  // 0 表示鼠标左键点击
        {
            RaycastHit hit;
            Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);

            if (Physics.Raycast(ray, out hit))
            {
                // 检查是否点击了Tag为 "books" 的物体
                if (hit.collider.CompareTag("books"))
                {
                    ShowPopup();  // 显示弹窗
                }
            }
        }
    }

    // 显示弹窗
    void ShowPopup()
    {
        bookPopup.SetActive(true);  // 显示弹窗
    }

    // 关闭弹窗
    void ClosePopup()
    {
        bookPopup.SetActive(false);  // 隐藏弹窗
    }
}
