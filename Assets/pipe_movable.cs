using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class pipe_immovable : MonoBehaviour
{
    public bool n,e,s,w;
    private void OnMouseDown()
    {
        transform.Rotate(new Vector3(0,0,90));
        bool temp = n;
        n = w;
        w = s;
        w = e;
        e = temp;
    }
}
