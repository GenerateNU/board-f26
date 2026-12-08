using UnityEngine;

public class CrownUI : MonoBehaviour
{
    [SerializeField] ScoreRender[] playerIcons;

    Transform currentParent = null;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {

    }

    [ContextMenu("go to leading")]
    public void GoToLeadingPlayer()
    {
        float max = 0;
        currentParent = null; // re-pick every time, so a since-hidden icon isn't kept
        foreach (ScoreRender icon in playerIcons)
        {
            if (icon == null || !icon.gameObject.activeInHierarchy) continue; // player not in this game
            if (icon.scoreValue > max)
            {
                max = icon.scoreValue;
                currentParent = icon.transform;
            }
        }

        if (currentParent) transform.SetParent(currentParent, false);
    }
}
