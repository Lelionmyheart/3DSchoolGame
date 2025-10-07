using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class PopupManager1 : MonoBehaviour
{
    public GameObject popupPanel;    // 弹窗面板
    public Button yesButton;         // "是"按钮
    public Button noButton;          // "否"按钮
    public Button closeButton;       // "关闭"按钮 (X)
    public Button enterButton;       // "Enter"按钮
    public VideoPlayer videoPlayer;  // 视频播放器

    private void Start()
    {
        // 初始化时隐藏弹窗
        popupPanel.SetActive(false);

        // 按钮点击事件绑定
        yesButton.onClick.AddListener(OnYesClicked);
        noButton.onClick.AddListener(OnNoClicked);
        closeButton.onClick.AddListener(OnCloseClicked);
        enterButton.onClick.AddListener(OnEnterClicked);  // 为Enter按钮绑定事件
    }

    // 鼠标点击幕布时显示弹窗
    public void ShowPopup()
    {
        popupPanel.SetActive(true);
    }

    // 点击"是"按钮时播放视频
    private void OnYesClicked()
    {
        popupPanel.SetActive(false);  // 隐藏弹窗
        videoPlayer.Play();           // 播放视频
    }

    // 点击"否"按钮时关闭弹窗并不播放视频
    private void OnNoClicked()
    {
        popupPanel.SetActive(false);  // 隐藏弹窗
    }

    // 点击"X"按钮时关闭弹窗并不播放视频
    private void OnCloseClicked()
    {
        popupPanel.SetActive(false);  // 隐藏弹窗
    }

    // 点击"Enter"按钮时关闭弹窗
    private void OnEnterClicked()
    {
        popupPanel.SetActive(false);  // 隐藏弹窗
    }
}
