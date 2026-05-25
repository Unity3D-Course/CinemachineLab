using UnityEngine;
using UnityEngine.InputSystem;

// This class will be attached to the camera target game object.
// That way the code manipulates the cinemachine camera will be 
// located in the same place for all cameras' transformations.
public class KeyboardPanning : MonoBehaviour {

    [SerializeField] private float m_panSpeed = 20f;

    // Update is called once per frame
    void Update() {
        if (Keyboard.current.leftArrowKey.isPressed) {
            transform.position += Vector3.left * m_panSpeed * Time.deltaTime;
        }
        else if (Keyboard.current.rightArrowKey.isPressed) {
            transform.position += Vector3.right * m_panSpeed * Time.deltaTime;
        }

        if (Keyboard.current.downArrowKey.isPressed) {
            transform.position += Vector3.back * m_panSpeed * Time.deltaTime;
        }
        else if (Keyboard.current.upArrowKey.isPressed) {
            transform.position += Vector3.forward * m_panSpeed * Time.deltaTime;
        }
    }
}
