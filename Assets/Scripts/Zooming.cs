using System;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

public class Zooming : MonoBehaviour {
    [SerializeField] private float m_zoomPeriod = 1f; // Speed of zooming in seconds
    [SerializeField] private float m_maxZoomDistance = 15f; // Maximum distance the camera can zoom out
    [SerializeField] private float m_minZoomDistance = 5f; // Minimum distance the camera can zoom in
    [SerializeField] private CinemachineCamera m_cinemachineCamera;
    private CinemachineFollow m_cinemachineFollow;

    private float m_zoomStartTime;
    private float m_StartZoomOffset;
    private float m_targetZoomOffset;
    private bool m_zooming;
    private float m_currentZoomOffset;

    private void Awake() {
        if (m_cinemachineCamera == null) {
            Debug.Log($"This script requires cinemachine camera to be attached");
            enabled = false; // Disable the script if cinemachine camera is not attached
        } else {
            if (!m_cinemachineCamera.TryGetComponent(out m_cinemachineFollow)) {
                Debug.Log($"This script requires cinemachine follow component to be attached to the cinemachine camera");
                enabled = false; // Disable the script if cinemachine follow component is not attached
            }
        }
    }

    // Update is called once per frame
    void Update() {
        if (Keyboard.current.endKey.wasPressedThisFrame) {
            m_zoomStartTime = Time.time;
            m_StartZoomOffset = m_cinemachineFollow.FollowOffset.y;
            m_targetZoomOffset = m_minZoomDistance;
        } else if (Keyboard.current.endKey.wasReleasedThisFrame) {
            m_zoomStartTime = Time.time;
            m_StartZoomOffset = m_cinemachineFollow.FollowOffset.y;
            m_targetZoomOffset = m_maxZoomDistance;
            if (m_currentZoomOffset != m_targetZoomOffset) {
                m_zooming = true;
            }
        }

        if ( Keyboard.current.endKey.isPressed ||
             m_zooming ) {
            float elapsedTime = Time.time - m_zoomStartTime;
            float dt = Mathf.Clamp01(elapsedTime / m_zoomPeriod);
            m_currentZoomOffset = Mathf.Lerp(m_StartZoomOffset, m_targetZoomOffset, dt);
            m_cinemachineFollow.FollowOffset.y = m_currentZoomOffset;
            if (m_currentZoomOffset == m_targetZoomOffset) {
                m_zooming=false;
            }
        }

    }
}
