using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Test : MonoBehaviour
{
    private void Update()
    {
        //transform.position += new Vector3(0.01f, 0f);
        transform.localScale += new Vector3(0.01f, 0.01f);
    }
}
