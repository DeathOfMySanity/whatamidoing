using UnityEngine;
using UnityEngine.InputSystem;

public class PressKey : MonoBehaviour
{
    public Key triggerKey = Key.A; 
    public ParticleSystem sparks1;
    public int emitcount = 10;

    private bool isTouchingTile = false;
    private GameObject currentTile;
public GameObject gameover;
    private void OnTriggerEnter2D(Collider2D other)
    
    {
        if (other.CompareTag("Tile"))
        {
            isTouchingTile = true;
            currentTile = other.gameObject;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.gameObject == currentTile)
        {
            isTouchingTile = false;
            currentTile = null;
        }
    }

    void Update()
    {
        if (isTouchingTile && Keyboard.current[triggerKey].wasPressedThisFrame)
        {
                        Destroy(currentTile);
 isTouchingTile = false;
            currentTile = null;
            sparks1.Emit(emitcount);
            Debug.Log($"Key pressed while touching tile at {Time.time:F2}s");
        }else if(Keyboard.current[triggerKey].wasPressedThisFrame){
            gameover.SetActive(true);
            AudioListener.pause=true;
            Time.timeScale=0f;
        }
    }
}
