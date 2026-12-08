using UnityEngine;

public class FlyPickup : MonoBehaviour
{
    private const int FlyScore = 20;

    [SerializeField] private GameObject flyVisual;
    public bool IsCollected { get; private set; } = false;

    public BasicNode flyNode { get; private set; }
    public void setFlyNode(BasicNode set)
    {
        flyNode = set;
    }

    void Start()
    {
        flyNode = GetComponentInParent<BasicNode>();
    }

    public void Collect(FrogUnit frog)
    {
        Debug.Log($"is collected {IsCollected}");
        Debug.Log($"frog == null {frog == null}");
        Debug.Log($"not on basic nodem {frog.GetLilyPadFrogOn() != GetComponent<BasicNode>()}");

        if (IsCollected || frog == null || frog.GetLilyPadFrogOn() != flyNode) return;
        Debug.Log("fly eaten");
        AudioManager.Instance?.PlayFlyCollect();
        frog.AddScore(FlyScore);
        RemoveFly();
    }

    public void RemoveFly()
    {
        IsCollected = true;
        if (flyVisual != null)
        {
            flyVisual.SetActive(false);
        }
    }
}