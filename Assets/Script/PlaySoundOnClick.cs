using UnityEngine;

public class PlaySoundOnClick : MonoBehaviour
{
    // 获取扫把物体的 AudioSource 组件
    private AudioSource audioSource;

    void Start()
    {
        // 确保获取到当前物体上的 AudioSource 组件
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        // 判断玩家是否点击了鼠标左键
        if (Input.GetMouseButtonDown(0))  // 0表示鼠标左键点击
        {
            // 从摄像机的当前位置发射射线，方向是摄像机的前方
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            // 发射射线并检查是否击中物体
            if (Physics.Raycast(ray, out hit))
            {
                // 输出击中的物体名称，检查射线是否击中正确的物体
                Debug.Log("Ray hit: " + hit.collider.name);

                // 判断射线是否击中了有 "saoba" 标签的物体
                if (hit.collider.CompareTag("saoba"))
                {
                    // 获取扫把上的 AudioSource 组件
                    audioSource = hit.collider.GetComponent<AudioSource>();

                    // 确保 AudioSource 存在并播放爆炸声
                    if (audioSource != null)
                    {
                        audioSource.Play();  // 播放爆炸声
                        Debug.Log("劳动者得到金币！");
                    }
                    else
                    {
                        Debug.LogWarning("扫把上没有 AudioSource 组件！");
                    }
                }
            }
        }
    }
}
