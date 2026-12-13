using UnityEngine;

public class testingtime : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Tile"))
        {

            Debug.Log($"Key pressed while touching tile at {Time.time:F2}s");        }
    }
    // Update is called once per frame
    void Update()
    {
        
    }
}
