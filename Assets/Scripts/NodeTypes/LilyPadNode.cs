using System.Collections.Generic;
using UnityEngine;

public enum NodeHazard { None, Mites, Alligator, Winning }

[System.Serializable]
public struct LilyPadVisual
{
    public GameObject[] visualOptions;
    public GameObject[] rippleOptions;
    [Tooltip("Assuming we will generate a random number from 0-100, how many times out of 100 do we want this to show up?")]
    public float chance;
}

public class LilyPadNode : BasicNode
{
    public override bool IsTraversable => !IsOccupied && !isFishOnlyNode;
    public override NodeHazard NodeType => NodeHazard.None;
    [Header("Visual Variety")]
    [Tooltip("Randomize rotation, size and look when the game starts.")]
    [SerializeField] protected bool randomizeLook = true;
    [SerializeField] protected LilyPadVisual[] visualOptions;
    [SerializeField] protected GameObject lilyPadForEditor;
    [SerializeField] protected GameObject[] flowerObjects;
    [Tooltip("Assuming we will generate a random number from 0-100, how many times out of 100 do we want this to show up?")]
    [SerializeField] protected float chanceOfFlower;
    [SerializeField] protected bool isStartingPad;
    private Transform padTransform;

    protected override void Awake()
    {
        base.Start();
        if (randomizeLook) { RandomizeLook(visualOptions); }
        if (flowerObjects.Length > 0 && chanceOfFlower > 0) { AddFlower(); }
    }

    public override void CroakUsedOnPad()
    {
        if (TryGetComponent<FlyPickup>(out var flyPickup))
        {
            flyPickup.RemoveFly();
        }
    }

    protected void AddFlower()
    {
        if (Random.Range(0, 100) > chanceOfFlower) { return; }
        LilyPadAndRipple flowerOffset = padTransform.GetComponentInChildren<LilyPadAndRipple>();
        if (flowerOffset.IsRock) { return; }
        GameObject newObject = Instantiate(flowerObjects[Random.Range(0, flowerObjects.Length)], flowerOffset.FlowerPosition);
        flowerOffset.FlowerSpawned = true;
    }

    // Makes each pad look a little different: notch direction, size and leaf art.
    protected void RandomizeLook(LilyPadVisual[] visualOptions, bool keepScale = false)
    {
        if (visualOptions.Length < 1) { return; }
        int randomLilyPadNum = Random.Range(0, 100);
        float probabilitySoFar = 0f;
        foreach (LilyPadVisual visual in visualOptions)
        {
            probabilitySoFar += visual.chance;
            if (randomLilyPadNum < probabilitySoFar)
            {
                // Get random lilypad and ripple and instantiate
                RandomizeLilypad(visual.visualOptions, visual.rippleOptions, keepScale);
                break;
            }
        }
    }
    protected void RandomizeLilypad(GameObject[] visualOptions, GameObject[] animOptions, bool keepScale)
    {
        if (visualOptions.Length < 1) { return; }
        int randomLilyPad = Random.Range(0, visualOptions.Length);
        int randomAnimation = Random.Range(0, animOptions.Length);
        GameObject newObject = Instantiate(visualOptions[randomLilyPad], this.gameObject.transform);

        // Keep flower if we already made the lilypad
        LilyPadAndRipple oldObjects = lilyPadForEditor.GetComponent<LilyPadAndRipple>();
        Vector3 originalScale = lilyPadForEditor.transform.localScale;
        if (oldObjects)
        {
            oldObjects.FlowerPosition.SetParent(null, true);
        }

        Destroy(lilyPadForEditor);
        lilyPadForEditor = newObject;
        LilyPadAndRipple objectOffset = newObject.GetComponent<LilyPadAndRipple>();
        GameObject animObject = Instantiate(animOptions[randomAnimation], objectOffset.RippleOffsets[randomAnimation]);
        lilyPadAnimation = animObject;
        animObject.SetActive(false);

        Transform animTransform;
        animTransform = objectOffset.RippleOffsets[randomAnimation];
        if (!animTransform) { Debug.Log("Couldn't get ripple animation transform"); }

        padTransform = objectOffset.LilyPad;
        if (padTransform == null)
        {
            padTransform = lilyPadForEditor.gameObject.GetComponent<Transform>();
            if (!padTransform) { Debug.Log("Couldn't get pad transform"); }
        }

        float randomRotation = Random.Range(0f, 360f);
        // x and z are already set up in the child object, rotate y
        padTransform.localEulerAngles = new Vector3(padTransform.localEulerAngles.x, randomRotation, padTransform.localEulerAngles.z);

        // +-10% size, relative to the current size.
        if (keepScale)
        {
            padTransform.localScale = originalScale;
            if (objectOffset.FlowerSpawned)
            {
                // Mite pads tend to be a bit larger than normal ones
                // Enlarge lilypad slightly to make sure flower does not fall off
                padTransform.localScale *= 1.05f;
            }
        }
        else
        {
            float size = Random.Range(0.9f, 1.1f);
            padTransform.localScale *= size;
        }
    }
}