using System.CodeDom.Compiler;
using System.Collections.Generic;
using UnityEngine;


public class ForeverMoveH2 : MonoBehaviour
{

    public float speed = 1;
    // Update is called once per frame
    void Update()
    {
        transform.Translate(speed * Time.deltaTime, 0, 0);
    }
}
