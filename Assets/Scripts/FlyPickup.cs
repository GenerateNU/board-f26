using UnityEngine;

public class FlyPickup : MonoBehaviour
{
    private const int FlyScore = 20;

    [SerializeField] private GameObject flyVisual;
    [SerializeField]
    private Material flyOrangeMaterial;
    [SerializeField]
    private Material flyPurpleMaterial;
    [SerializeField]
    private SkinnedMeshRenderer flyObject;    
    public bool IsCollected { get; private set; } = false;

    public BasicNode flyNode { get; private set; }
    public void setFlyNode(BasicNode set)
    {
        flyNode = set;
    }

    void Start()
    {
        flyNode = GetComponentInParent<BasicNode>();
        Material[] materials = flyObject.materials;
        int num = Random.Range(0, 2);
        materials[0] = 0 == num ? flyOrangeMaterial : flyPurpleMaterial;
        flyObject.materials = materials;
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