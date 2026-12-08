using System;
using System.Collections.Generic; // List<T> instead of System.Collections.Generic.List<T>
using UnityEngine;

public abstract class BasicNode : MonoBehaviour
{
    [Tooltip("Fields which change per node.")]
    [SerializeField] private List<BasicNode> neighbors = new();
    public virtual IReadOnlyList<BasicNode> Neighbors => neighbors;
    [Tooltip("Only required for Nodes which do not inherit from LilyPadNode.")]
    [SerializeField] protected GameObject lilyPadAnimation;
    public bool IsOccupied { get { return MaxFrogsOnPad == CurrentFrogsOnPad; } }
    public abstract bool IsTraversable { get; }
    public abstract NodeHazard NodeType { get; }
    public virtual int MaxFrogsOnPad { get { return 1; } }
    [SerializeField]
    protected virtual int currentFrogsOnPad;
    public virtual int CurrentFrogsOnPad { get; set; }

    [field: SerializeField] public bool HasFly { get; private set; } = false;

    [field: SerializeField] public bool isStartOrEnd { get; private set; } = false;

    public void setHasFly(bool set) => HasFly = set;

    [SerializeField] protected bool isFishOnlyNode = false;

    public bool IsFlishOnly
    {
        get
        {
            return isFishOnlyNode;
        }
    }

    public bool Equals(BasicNode other)
    {
        if (other == null) return false;
        return this.transform == other.transform;
    }

    protected virtual void Awake()
    {
        CurrentFrogsOnPad = 0;
    }

    protected virtual void Start() { }

    // if node is walkable by current frog, highlight/vfx/etc. glows only for this node
    // Can make overrides for this if we want different vfx for different node types
    public void Highlight(bool enable)
    {
        if (!lilyPadAnimation) { Debug.Log("no lilypad anim attached"); return; }
        lilyPadAnimation.SetActive(enable);
    }

    // Called by FrogUnit: true at the start of its turn, false when it hops or its turn ends.
    public void HighlightNeighbors(bool enable)
    {
        for (int i = 0; i < Neighbors.Count; i++)
        {
            if (Neighbors[i] == null) { continue; }

            // Only light up pads the frog can actually move to,
            // but always turn them all off so nothing gets stuck glowing.
            if (!enable || Neighbors[i].IsTraversable)
            {
                Neighbors[i].Highlight(enable);
            }
        }
    }

    public virtual void CroakUsedOnPad() { }

    public virtual void FrogCroakedOnPad(FrogUnit frog)
    {
        CroakUsedOnPad();
    }

    public virtual bool CanBeEnteredFrom(BasicNode source) => true;

    public void SpawnObjectOnPad(GameObject obj)
    {
        GameObject worldObj = Instantiate(obj, transform.position, Quaternion.identity);
        worldObj.transform.SetParent(gameObject.transform, true);
    }

    void OnDrawGizmos()
    {
        Gizmos.color = Color.black;
        foreach (BasicNode node in Neighbors)
        {
            // to help with in scene editing not throwing errors at you upon deleting
            if (node == null) { return; }
            if (isFishOnlyNode)
            {
                Gizmos.color = Color.green;
            }
            else
            {
                Gizmos.color = Color.black;
            }
            Gizmos.DrawLine(gameObject.transform.position, node.transform.position);
        }
    }
}
