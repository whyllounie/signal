using UnityEngine;
using UnityEngine.InputSystem;

public class Zoom : MonoBehaviour
{
    [SerializeField] private Camera targetCamera;
    [SerializeField] private float normalFov = 60f;
    [SerializeField] private float zoomFov = 30f;
    [SerializeField] private float zoomSpeed = 10f;
    void Awake()
    {
        if (targetCamera == null)
            Debug.LogWarning("No target camera assigned!");
        
        if (targetCamera != null)
            targetCamera.fieldOfView = normalFov;
    }

    void Update()
    {
        bool isZoom = Mouse.current.rightButton.isPressed;
        float desiredFov = isZoom ? zoomFov : normalFov; //если да - zoomFov, если нет - normalFov

        targetCamera.fieldOfView = Mathf.Lerp(
            targetCamera.fieldOfView,
            desiredFov,
            Time.deltaTime * zoomSpeed
            );
    }
}
