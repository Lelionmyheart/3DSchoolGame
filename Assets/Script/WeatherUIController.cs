using UnityEngine;
using UnityEngine.UI;

public class WeatherUIController : MonoBehaviour
{
    public GameObject weatherPanel; // 弹窗
    public Button weatherButton;    // 用于打开弹窗的按钮
    public Button sundayButton;     // Sunday按钮
    public Button nightButton;      // Night按钮
    public Button closeButtonX;     // X 按钮
    public Button enterButton;      // Enter 按钮
    public Material sundaySkybox;   // 晴天的天空盒
    public Material nightSkybox;    // 夜晚的天空盒

    void Start()
    {
        // 隐藏弹窗
        weatherPanel.SetActive(false);

        // 按钮事件绑定
        weatherButton.onClick.AddListener(OpenWeatherPanel);  // 点击天气按钮时打开弹窗
        sundayButton.onClick.AddListener(SetSundayWeather);  // 点击Sunday按钮时设置晴天
        nightButton.onClick.AddListener(SetNightWeather);    // 点击Night按钮时设置夜晚
        closeButtonX.onClick.AddListener(CloseWeatherPanel); // 点击 X 按钮时关闭弹窗
        enterButton.onClick.AddListener(CloseWeatherPanel);  // 点击 Enter 按钮时关闭弹窗
    }

    // 打开弹窗
    void OpenWeatherPanel()
    {
        weatherPanel.SetActive(true);  // 弹窗显示
    }

    // 关闭弹窗
    void CloseWeatherPanel()
    {
        weatherPanel.SetActive(false);  // 弹窗隐藏
    }

    // 切换到晴天（Sunday）
    void SetSundayWeather()
    {
        RenderSettings.skybox = sundaySkybox;  // 设置晴天的天空盒
        CloseWeatherPanel();  // 关闭弹窗
    }

    // 切换到夜晚（Night）
    void SetNightWeather()
    {
        RenderSettings.skybox = nightSkybox;  // 设置夜晚的天空盒
        CloseWeatherPanel();  // 关闭弹窗
    }
}

