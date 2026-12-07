using UnityEngine;
using UnityEngine.UI;

// Removes the transparent part of the image as part of a button's hitbox.
public class FixButtonHitbox : MonoBehaviour
{
    [SerializeField]
    private Image buttonImage;
    [SerializeField]
    private float alphaHitValue = 0.5f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        buttonImage.alphaHitTestMinimumThreshold = alphaHitValue;
    }
}
