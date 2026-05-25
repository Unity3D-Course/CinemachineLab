using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class MousePanning : MonoBehaviour {
    // panSpeed is the speed at which the camera will pan when
    // the mouse is near the edge of the screen.
    [SerializeField] private float m_panSpeed = 20f;
    // panBorderThickness is the distance from the edge of the screen
    // where the panning will start.
    [SerializeField] private float m_panBorderThickness = 20f;
    // mousePanEnabled is a boolean that determines whether the mouse panning
    // is enabled or not.It is enabled when mouse hovers from game view to 
    // boarder and disabled when mouse hovers from outside to game window.
    private bool m_mousePanEnabled=false;
    // mainCamera is a reference to the main camera in the scene.
    // It is used to get the game screen dimensions 
    [SerializeField] private Camera m_mainCamera;

    private void Awake() {
        if (m_mainCamera == null) {
            m_mainCamera = Camera.main;
        }
    }


    // Update is called once per frame
    void Update() {
        Vector2 mousePosition = Mouse.current.position.ReadValue();
        Rect gameScreenRect = m_mainCamera.pixelRect;
        Rect nonPanningArea = new Rect(m_panBorderThickness,
                                       m_panBorderThickness,
                                       Screen.width-2*m_panBorderThickness,
                                       Screen.height-2*m_panBorderThickness);
        
        if (nonPanningArea.Contains(mousePosition)) {
            m_mousePanEnabled = true;
        } else if (!gameScreenRect.Contains(mousePosition)) {
            m_mousePanEnabled = false;
        }
        
        if (m_mousePanEnabled) {
            Vector3 panDirection = Vector3.zero;

            if (mousePosition.x < m_panBorderThickness) {
                panDirection = Vector3.left * m_panSpeed * Time.deltaTime;
            }
            else if (mousePosition.x > Screen.width - m_panBorderThickness) {
                panDirection = Vector3.right * m_panSpeed * Time.deltaTime;
            }

            if (mousePosition.y < m_panBorderThickness) {
                panDirection = Vector3.back * m_panSpeed * Time.deltaTime;
            }
            else if (mousePosition.y > Screen.height - m_panBorderThickness) {
                panDirection = Vector3.forward * m_panSpeed * Time.deltaTime;
            }

            transform.position += panDirection;
        }
    }
}
