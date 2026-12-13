using UnityEngine;
using System.Collections.Generic;

public class BrickSpawner1 : MonoBehaviour
{
    public GameObject tile;

    public float ft = 1.4f;

    public List<float> st = new List<float> { 1.6f, 2.1f, 2.4f };

    private int curI = 0;
    private float timer = 0f;

    void Update()
    {
        timer += Time.deltaTime;

        while (curI < st.Count && timer >= st[curI] - ft)
        {
            Instantiate(tile, transform.position, Quaternion.identity);
            curI++;
        }
    }
}

