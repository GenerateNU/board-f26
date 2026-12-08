using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class FlySpawn : MonoBehaviour
{
    [SerializeField] GameObject FlyPrefab;
    public int spawnFlies = 2;

    private List<GameObject> temp = new List<GameObject>();



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (FlyPrefab)
        {
            SpawnFlies();
        }
        else
        {
            Debug.LogWarning("Fly Prefab Field is Empty");
        }
    }

    [ContextMenu("log temp")]
    void logTemp()
    {
        Debug.Log(temp.Count);
    }

    [ContextMenu("clear")]
    void clear()
    {
        temp.Clear();
    }

    [ContextMenu("spawn flies")]
    void SpawnFlies()
    {

        List<BasicNode> AllNodes =
            FindObjectsByType<BasicNode>(FindObjectsSortMode.None).Where(n => !n.HasFly && !n.isStartOrEnd && (n is LilyPadNode or MiteNode)).ToList();
        // List<BasicNode> AllNodes =
        //     FindObjectsByType<BasicNode>(FindObjectsSortMode.None).Where(n => !n.IsFlishOnly && (n is LilyPadNode or MiteNode)).ToList();
        for (int i = 0; i < spawnFlies; i++)
        {
            int pick = Random.Range(0, AllNodes.Count);
            GameObject fly = Instantiate(FlyPrefab,
                AllNodes[pick].transform.position, AllNodes[pick].transform.rotation, AllNodes[pick].transform);
            FlyPickup pickup;
            fly.TryGetComponent<FlyPickup>(out pickup);
            if (pickup)
            {
                pickup.setFlyNode(AllNodes[pick]);
            }
            AllNodes[pick].setHasFly(true);
            temp.Add(fly);
            AllNodes.RemoveAt(pick);
        }
    }

    [ContextMenu("delete temp")]
    void deleteTemp()
    {
        foreach (GameObject fly in temp)
        {
            fly.GetComponentInParent<BasicNode>().setHasFly(false);
            DestroyImmediate(fly);
            //temp.Remove(fly);
        }
        temp.Clear();
    }

}
