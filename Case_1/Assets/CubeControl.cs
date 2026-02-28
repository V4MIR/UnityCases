using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class CubeControl : MonoBehaviour
{
    public Material newMaterial;

    // Start is called before the first frame update
    void Start()
    {
        print("HelloWorld");
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            GetComponent<Renderer>().material = newMaterial;
        }
    }
}
