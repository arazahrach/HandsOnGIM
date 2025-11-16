using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Pipescript : MonoBehaviour
{
    public bool n,e,s,w;
    public bool movable;
    public Pipescript[] neighbor = new Pipescript[4];
    public bool[] Chamber
    {
        get
        {
            return new bool[] {n, e, s, w};
        }
    }
    private void OnMouseDown()
    {
        if (movable)
        {
            transform.Rotate(new Vector3(0,0,-90));
            bool temp = n;
            n = w;
            w = s;
            s = e;
            e = temp;
        }
    }
}
