using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class Temp : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }

    [ContextMenu("Delete All Fish Only Node")]
    void DeleteAllFishOnly()
    {
        List<BasicNode> AllNodes =
            FindObjectsByType<BasicNode>(FindObjectsSortMode.None).Where(n => n.IsFlishOnly).ToList();

        foreach (BasicNode node in AllNodes)
        {
            DestroyImmediate(node.transform.gameObject);
        }

    }
}
