using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LoginController : MonoBehaviour
{
    public InputField usernameInputField;  // 用户名输入框
    public InputField passwordInputField;  // 密码输入框
    public Button enterButton;             // 按钮
    public Text errorMessageText;          // 错误提示文本

    private const string correctUsername = "abc";  // 正确的用户名
    private const string correctPassword = "123";  // 正确的密码

    void Start()
    {
        // 给按钮添加点击事件
        enterButton.onClick.AddListener(OnLoginButtonClick);

        // 初始化错误信息文本为隐藏
        errorMessageText.gameObject.SetActive(false);
    }

    // 登录按钮点击事件
    void OnLoginButtonClick()
    {
        string username = usernameInputField.text;   // 获取输入的用户名
        string password = passwordInputField.text;   // 获取输入的密码

        // 检查用户名和密码是否正确
        if (username == correctUsername && password == correctPassword)
        {
            // 如果登录成功，跳转到另一个场景
            SceneManager.LoadScene("Scenes/Chentiantian_Sec01");

        }
        else
        {
            // 如果用户名或密码不正确，显示错误信息
            errorMessageText.text = "Try it again!";
            errorMessageText.gameObject.SetActive(true);
        }
    }
}
