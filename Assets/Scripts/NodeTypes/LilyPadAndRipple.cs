using UnityEngine;

// This class is for positioning of ripples, flowers, and other lilypad visuals.
// This is since most of these objects have offsets or we want to randomize between 
// a few different choices so we can't just do an active/inactive switch.
public class LilyPadAndRipple : MonoBehaviour
{
    public Transform LilyPad;
    public Transform[] RippleOffsets;
    public Transform FlowerPosition;
    public bool IsRock;
    public bool FlowerSpawned = false;
}
