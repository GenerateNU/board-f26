using UnityEngine;
using System.Threading.Tasks;

public class VideoPlayer : MonoBehaviour
{
    public static VideoPlayer Instance;
    public enum VideoType { EatenFish, EatenAlligator, FishStart, GameLoss }
    public bool isVideoOpen { get; private set; }
    public bool videoCancelled { get; private set; }
    [SerializeField] private UnityEngine.Video.VideoClip eatenFishVideo;
    [SerializeField] private UnityEngine.Video.VideoClip eatenAlligatorVideo;
    [SerializeField] private UnityEngine.Video.VideoClip fishStartVideo;
    [SerializeField] private UnityEngine.Video.VideoClip gameLossVideo;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(Instance && Instance != this)
        {
            Debug.Log("already has an instance of Video Player");
            Destroy(this.gameObject);
            return;
        }

        Instance = this;
        GetComponent<UnityEngine.UI.Button>().onClick.AddListener(() => StopVideo());
    }

    public async Task WaitForCurrentVideoToEnd()
    {
        var videoPlayer = GetComponent<UnityEngine.Video.VideoPlayer>();
        while(videoPlayer.isPlaying && !videoCancelled)
        { 
            await Awaitable.WaitForSecondsAsync(0.1f);
        }
    }

    public async Task PlayVideo(VideoType type)
    {
        var videoPlayer = GetComponent<UnityEngine.Video.VideoPlayer>();
        videoPlayer.frame = 0;
        switch(type)
        {
            case VideoType.EatenFish:
                videoPlayer.clip = eatenFishVideo;
                break;
            case VideoType.EatenAlligator:
                videoPlayer.clip = eatenAlligatorVideo;
                break;
            case VideoType.FishStart:
                videoPlayer.clip = fishStartVideo;
                break;
            case VideoType.GameLoss:
                videoPlayer.clip = gameLossVideo;
                break;
        }
        gameObject.GetComponent<UnityEngine.UI.RawImage>().enabled = true;
        videoPlayer.Play();
        videoCancelled = false;
        isVideoOpen = true;
        while((videoPlayer.isPlaying || !videoPlayer.isPrepared) && !videoCancelled)
        {
            await Awaitable.WaitForSecondsAsync(0.1f);
        }   

        if (!videoCancelled)
        {
            switch(type)
            {
            case VideoType.FishStart:
                StopVideo();
                videoCancelled = true;
                break;
            case VideoType.GameLoss:
                StopVideo();
                videoCancelled = true;
                break;
            }
        }
    }

    private void StopVideo()
    {
        var videoPlayer = GetComponent<UnityEngine.Video.VideoPlayer>();
        videoPlayer.Stop();
        isVideoOpen = false;
        gameObject.GetComponent<UnityEngine.UI.RawImage>().enabled = false;
        RenderTexture rt = videoPlayer.targetTexture;
        RenderTexture.active = rt;
        GL.Clear(true, true, Color.clear); // or Color.clear for transparency
        RenderTexture.active = null;
        videoPlayer.frame = 0;
        Debug.Log("Stopping video");
        videoCancelled = true;
    }
}
