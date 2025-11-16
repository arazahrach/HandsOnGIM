using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public GameObject PipesHolder;
    public GameObject[] Pipes;
    [SerializeField]
    int totalPipes = 0;
    // Start is called before the first frame update
    void Start()
    {
        totalPipes = PipesHolder.transform.childCount;
        Pipes = new GameObject[totalPipes];
        for(int i = 0; i < Pipes.Length; i++)
        {
            Pipes[i] = PipesHolder.transform.GetChild(i).gameObject;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (IsPuzzleSolved())
                Debug.Log("Solved!");
            else
                Debug.Log("Not solved.");
        }
    }
    public bool IsPuzzleSolved()
    {
        foreach (GameObject o in Pipes)
        {
            Debug.Log(o);
            Pipescript pipe = o.GetComponent<Pipescript>();
            if (pipe == null) continue;

            bool[] chamber = pipe.Chamber;

            for (int dir = 0; dir < 4; dir++)
            {
                bool hasPort = chamber[dir];
                Pipescript neigh = pipe.neighbor[dir];

                // If pipe has no port here → skip
                if (!hasPort)
                    continue;

                // If pipe has a port but no neighbor → not solved
                if (neigh == null)
                    return false;
                Debug.Log("Still Good");
                bool[] neighChamber = neigh.Chamber;

                // Opposite direction
                int opposite = (dir + 2) % 4;

                // Check if neighbor has the opposite port
                if (!neighChamber[opposite])
                    return false;
            }
        }

        return true; // All connections valid!
    }

}
