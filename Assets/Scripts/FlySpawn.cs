using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class FlySpawn : MonoBehaviour
{
    [SerializeField] GameObject FlyPrefab;
    public int spawnFlies = 2;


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

    [ContextMenu("spawn flies")]
    void SpawnFlies()
    {
        List<BasicNode> AllNodes =
            FindObjectsByType<BasicNode>(FindObjectsSortMode.None).Where(n => !n.HasFly && (n is LilyPadNode or MiteNode)).ToList();

        // List<BasicNode> AllNodes =
        //     FindObjectsByType<BasicNode>(FindObjectsSortMode.None).Where(n => !n.IsFlishOnly && (n is LilyPadNode or MiteNode)).ToList();
        for (int i = 0; i < spawnFlies; i++)
        {
            int pick = Random.Range(0, AllNodes.Count);
            GameObject fly = Instantiate(FlyPrefab,
                AllNodes[pick].transform.position, AllNodes[pick].transform.rotation, AllNodes[pick].transform);
            AllNodes.RemoveAt(pick);
        }
    }

}
