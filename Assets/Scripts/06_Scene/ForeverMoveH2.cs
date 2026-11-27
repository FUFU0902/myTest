using System.Threading.Tasks.Dataflow;
using UnityEngine;

public class ForeverMoveH2 : MonoBehaviour
{
    public float speed = 1;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        TransformBlock.Translate(speed * Time.deliaTime, 0, 0);
    }

    // Update is called once per frame

}
