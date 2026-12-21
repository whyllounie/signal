using UnityEngine;

public class CameraLook : MonoBehaviour
{
    private Transform cameraTransform;
    public float sensitivity = 100f;

    //внутреннее состояние ориентации (в градусах)
    private float pitch = 0f; //угол вокруг оси X
    private float yaw = 0f;   //угол вокруг оси Y
    
    void Start()
    {
        GameObject camObj = GameObject.FindGameObjectWithTag("MainCamera");
        cameraTransform = camObj.transform;

        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        //перемещениe мыши за кадр
        float mouseX = Input.GetAxis("Mouse X") * sensitivity * Time.deltaTime;
        float mouseY = Input.GetAxis("Mouse Y") * sensitivity * Time.deltaTime;

        // координаты мыши в переменные для расчета
        yaw += mouseX;
        pitch -= mouseY; //инверсия знака из за левосторонней системы координат

        //ограничение поворота, чтобы избежать инверсии координат (когда -1 может считаться как 359)
        pitch = Mathf.Clamp(pitch, -90f, 90f);

        //итоговый кватернион ориентации и перезапись localRotation
        cameraTransform.localRotation = Quaternion.Euler(pitch, yaw, 0f); 
    }
}