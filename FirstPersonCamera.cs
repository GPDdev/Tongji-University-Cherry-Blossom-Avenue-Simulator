using UnityEngine;

[RequireComponent(typeof(Camera))]
public class FirstPersonCamera : MonoBehaviour
{
    [Header("移动速度")]
    public float moveSpeed = 5f;

    [Header("上升/下降速度")]
    public float upDownSpeed = 3f;

    [Header("鼠标灵敏度")]
    public float mouseSensitivity = 2f;

    [Header("视角上下限制")]
    public float minYAngle = -80f;
    public float maxYAngle = 80f;

    private float xRotation = 0f;
    private float yRotation = 0f;

    void Start()
    {
        // 隐藏并锁定鼠标
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        // 1. 鼠标控制视角
        MouseLook();

        // 2. WSAD 移动 + QE 升降
        MoveControl();
    }

    // 鼠标视角控制
    void MouseLook()
    {
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        yRotation += mouseX;
        xRotation -= mouseY;

        // 限制上下视角
        xRotation = Mathf.Clamp(xRotation, minYAngle, maxYAngle);

        // 应用旋转
        transform.rotation = Quaternion.Euler(xRotation, yRotation, 0);
    }

    // 移动控制
    void MoveControl()
    {
        // 获取水平/垂直输入
        float h = Input.GetAxisRaw("Horizontal"); // A/D
        float v = Input.GetAxisRaw("Vertical");   // W/S

        // 前后左右方向
        Vector3 dir = transform.right * h + transform.forward * v;
        dir.y = 0; // 保持水平移动
        dir.Normalize();

        // 水平移动
        transform.Translate(dir * moveSpeed * Time.deltaTime, Space.World);

        // Q 下降 E 上升
        if (Input.GetKey(KeyCode.E))
        {
            transform.Translate(Vector3.up * upDownSpeed * Time.deltaTime, Space.World);
        }
        if (Input.GetKey(KeyCode.Q))
        {
            transform.Translate(Vector3.down * upDownSpeed * Time.deltaTime, Space.World);
        }
    }
}