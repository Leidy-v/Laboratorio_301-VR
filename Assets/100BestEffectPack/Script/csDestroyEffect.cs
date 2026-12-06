using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class csDestroyEffect : MonoBehaviour {
	
	void Update () {
        if (Keyboard.current != null && Keyboard.current.xKey.wasPressedThisFrame || Keyboard.current != null && Keyboard.current.zKey.wasPressedThisFrame || Keyboard.current != null && Keyboard.current.cKey.wasPressedThisFrame)
        {
            Destroy(gameObject);
        }
    }
}
