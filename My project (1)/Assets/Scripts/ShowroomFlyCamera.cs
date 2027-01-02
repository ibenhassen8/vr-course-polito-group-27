using UnityEngine;

public class ShowroomFlyCamera : MonoBehaviour
{
    public float moveSpeed = 8f;
    public float fastMultiplier = 2.5f;
    public float arrowLookSpeed = 90f;
    public float lookSensitivity = 2f;
    public bool invertArrowY = false;

    float yaw;
    float pitch;

    void Start()
    {
        Vector3 angles = transform.eulerAngles;
        yaw = angles.y;
        pitch = angles.x > 180f ? angles.x - 360f : angles.x;
    }

    void Update()
    {
        // Rotazione con le frecce
        float yawInput = (Input.GetKey(KeyCode.RightArrow) ? 1f : 0f) - (Input.GetKey(KeyCode.LeftArrow) ? 1f : 0f);
        float pitchInput = (Input.GetKey(KeyCode.UpArrow) ? 1f : 0f) - (Input.GetKey(KeyCode.DownArrow) ? 1f : 0f);
        if (invertArrowY) pitchInput = -pitchInput;

        yaw += yawInput * arrowLookSpeed * Time.deltaTime;
        pitch -= pitchInput * arrowLookSpeed * Time.deltaTime;

        // Rotazione opzionale anche con tasto destro + mouse
        if (Input.GetMouseButton(1))
        {
            yaw += Input.GetAxis("Mouse X") * lookSensitivity;
            pitch -= Input.GetAxis("Mouse Y") * lookSensitivity;
        }

        pitch = Mathf.Clamp(pitch, -89f, 89f);
        transform.eulerAngles = new Vector3(pitch, yaw, 0f);

        // Movimento separato su WASD e Q/E
        float speed = moveSpeed * (Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift) ? fastMultiplier : 1f);
        float forwardInput = (Input.GetKey(KeyCode.W) ? 1f : 0f) - (Input.GetKey(KeyCode.S) ? 1f : 0f);
        float rightInput = (Input.GetKey(KeyCode.D) ? 1f : 0f) - (Input.GetKey(KeyCode.A) ? 1f : 0f);
        float upInput = (Input.GetKey(KeyCode.E) ? 1f : 0f) - (Input.GetKey(KeyCode.Q) ? 1f : 0f);

        Vector3 dir = transform.forward * forwardInput + transform.right * rightInput + Vector3.up * upInput;
        if (dir.sqrMagnitude > 1f) dir.Normalize();

        transform.position += dir * speed * Time.deltaTime;
    }
}