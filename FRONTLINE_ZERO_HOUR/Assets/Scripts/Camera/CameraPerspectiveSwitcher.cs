using UnityEngine;

public class CameraPerspectiveSwitcher : MonoBehaviour
{
    [Header("Camera Rig")]
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private Vector3 firstPersonLocalPosition = new Vector3(0f, 1.65f, 0.08f);
    [SerializeField] private Vector3 thirdPersonLocalPosition = new Vector3(0f, 1.8f, -3.2f);
    [SerializeField] private float positionSmooth = 12f;
    [SerializeField] private bool startInFirstPerson = true;

    public bool IsFirstPerson { get; private set; }

    private void Awake()
    {
        IsFirstPerson = startInFirstPerson;
        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;
    }

    private void LateUpdate()
    {
        if (cameraTransform == null) return;

        Vector3 target = IsFirstPerson ? firstPersonLocalPosition : thirdPersonLocalPosition;
        cameraTransform.localPosition = Vector3.Lerp(
            cameraTransform.localPosition,
            target,
            positionSmooth * Time.deltaTime
        );
    }

    public void TogglePerspective() => SetFirstPerson(!IsFirstPerson);

    public void SetFirstPerson(bool enabled)
    {
        IsFirstPerson = enabled;
        if (cameraTransform != null)
            cameraTransform.localPosition = enabled ? firstPersonLocalPosition : thirdPersonLocalPosition;
    }
}
