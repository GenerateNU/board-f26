using UnityEngine;

public class EndTurnButton : MonoBehaviour
{
    [SerializeField]
    private Transform button;
    [SerializeField]
    private Vector3[] buttonLocations;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        TurnManager.Instance.OnTurnChanged += UpdateButtonLocation;
        TurnManager.Instance.OnGameStart += UpdateButtonLocation;
    }

    private void UpdateButtonLocation()
    {
        SetButtonLocation(TurnManager.Instance.CurrentPlayerNumber);
    }

    private void SetButtonLocation(int player)
    {
        //Enemy turn
        if (player - 1 < 0)
        {
            button.gameObject.SetActive(false);
            return;
        }
        else
        {
            button.gameObject.SetActive(true);
        }

        if (buttonLocations.Length <= player - 1)
        {
            Debug.Log($"No end turn button location for {player}");
            return;
        }

        button.localPosition = buttonLocations[player - 1];
    }

    // Update is called once per frame
    void Update()
    {

    }
}
