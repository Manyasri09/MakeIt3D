using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Rotate : MonoBehaviour
{
    [SerializeField] float speed = 30f;   
    [SerializeField] Vector3 rotateAxis = new Vector3(0, 1, 0);

    void Update()
    {
        transform.Rotate(rotateAxis * speed * Time.deltaTime);
    }
}
