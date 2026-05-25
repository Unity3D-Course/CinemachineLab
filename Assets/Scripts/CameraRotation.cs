using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.InputSystem;

public class CameraRotation : MonoBehaviour {
    [SerializeField] private CinemachineCamera m_cinemachineCamera;
    private CinemachineFollow m_cinemachineFollow;

    private float m_rotationSpeed = 1f;
    [SerializeField] private float m_MinorAxisB=5f;
    [SerializeField] private float m_MajorAxisA=15f;
    float m_angleInRadians = 0;
    [SerializeField] float m_radius;
    private float m_sqr_recipr_a;
    private float m_sqr_recipr_b;
    private float m_diff_sr_ab;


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
    
    void Start() {
        m_sqr_recipr_a = 1 / Mathf.Pow(m_MajorAxisA, 2);
        m_sqr_recipr_b = 1 / Mathf.Pow(m_MinorAxisB, 2);
        m_diff_sr_ab = m_sqr_recipr_a - m_sqr_recipr_b;
    }
    
    // Update is called once per frame
    void Update() {
        if (Keyboard.current.pageDownKey.isPressed) {
            m_radius = Mathf.Sqrt(1f / (m_sqr_recipr_a - Mathf.Pow(Mathf.Cos(m_angleInRadians),2) * m_diff_sr_ab));
            m_angleInRadians += m_rotationSpeed * Time.deltaTime;
            m_cinemachineFollow.FollowOffset.z = -Mathf.Cos(m_angleInRadians) *m_radius;
            m_cinemachineFollow.FollowOffset.x = + Mathf.Sin(m_angleInRadians) *m_radius;
        }
    }
}
