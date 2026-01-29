using UnityEngine;
using UnityEngine.Video;

public class VideoController : MonoBehaviour
{
    private VideoPlayer videoPlayer;

    public GameObject endPanel; // kéo EndPanel vào đây

    void Awake()
    {
        videoPlayer = GetComponent<VideoPlayer>();

        // Đăng ký event
        videoPlayer.prepareCompleted += OnVideoPrepared;
        videoPlayer.loopPointReached += OnVideoFinished;
    }

    void Start()
    {
        endPanel.SetActive(false); // đảm bảo tắt lúc đầu
        videoPlayer.Prepare();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.V))
        {
            if (videoPlayer.isPlaying)
                videoPlayer.Pause();
            else
                videoPlayer.Play();
        }
    }

    void OnVideoPrepared(VideoPlayer vp)
    {
        Debug.Log("Video đã chuẩn bị xong");
    }

    void OnVideoFinished(VideoPlayer vp)
    {
        Debug.Log("Video đã kết thúc");
        endPanel.SetActive(true); // HIỆN EndPanel
    }
}
