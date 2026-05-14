using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoveForward : MonoBehaviour
{
    public float maxSpeed = 5f;

    void Update()
    {
        // Vector3.up adalah singkatan dari new Vector3(0, 1, 0)
        // Bergerak ke atas searah sumbu Y
        transform.Translate(Vector3.up * maxSpeed * Time.deltaTime);
    }
}