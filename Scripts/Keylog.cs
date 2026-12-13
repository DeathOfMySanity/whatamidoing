using UnityEngine;
using UnityEngine.InputSystem;

public class Keylog : MonoBehaviour
{
    public Key triggerKey = Key.A; 
    public ParticleSystem sparks1;
    public int emitcount = 10;




    void Update()
    {
        if (Keyboard.current[triggerKey].wasPressedThisFrame)
        {
                        
            sparks1.Emit(emitcount);
            Debug.Log($"Key pressed while touching tile at {Time.time:F2}s");
        }
    }
}
