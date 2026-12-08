using UnityEngine;

public class PlayerLook : MonoBehaviour
{
    [SerializeField] private Transform pitchPivot;
    [SerializeField] private float sensitivity = 2.2f;
    [SerializeField] private float minPitch = -65f;
    [SerializeField] private float maxPitch = 75f;

    private float pitch;
    private Vector2 lookInput;

    public void SetLookInput(Vector2 value) => lookInput = value;
    public void SetSensitivity(float value) => sensitivity = Mathf.Clamp(value, 0.2f, 8f);

    private void Update()
    {
#if UNITY_EDITOR || UNITY_STANDALONE
        Vector2 mouse = new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y"));
        if (mouse.sqrMagnitude > 0.0001f) lookInput = mouse;
#endif
        transform.Rotate(Vector3.up, lookInput.x * sensitivity, Space.World);
        pitch = Mathf.Clamp(pitch - lookInput.y * sensitivity, minPitch, maxPitch);

        if (pitchPivot != null)
            pitchPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);

        lookInput = Vector2.zero;
    }
}
