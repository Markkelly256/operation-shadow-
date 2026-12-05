using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class ShadowStrikePlayer : MonoBehaviour
{
    public Transform cameraTransform;
    public Camera viewCamera;
    public float walkSpeed = 5.2f, sprintSpeed = 7.5f, sensitivity = .12f, gravity = -22f;
    public int magazine = 30, reserve = 120;
    public float health = 100f;
    CharacterController controller;
    float yVelocity, pitch, nextShot;
    bool sprint;
    Vector2 move, look;
    public int Ammo => magazine;

    void Awake() { controller = GetComponent<CharacterController>(); }

    void Update()
    {
        ReadTouch();
#if UNITY_EDITOR || UNITY_STANDALONE
        move = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        look = new Vector2(Input.GetAxis("Mouse X") * 8f, Input.GetAxis("Mouse Y") * 8f);
        if (Input.GetMouseButton(0)) Shoot();
        if (Input.GetKeyDown(KeyCode.R)) Reload();
        sprint = Input.GetKey(KeyCode.LeftShift);
#endif
        Vector3 direction = transform.right * move.x + transform.forward * move.y;
        if (controller.isGrounded && yVelocity < 0f) yVelocity = -2f;
        yVelocity += gravity * Time.deltaTime;
        controller.Move((direction.normalized * (sprint ? sprintSpeed : walkSpeed) + Vector3.up * yVelocity) * Time.deltaTime);
        transform.Rotate(0f, look.x * sensitivity, 0f);
        pitch = Mathf.Clamp(pitch - look.y * sensitivity, -78f, 78f);
        cameraTransform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        look = Vector2.zero;
    }

    void ReadTouch()
    {
        if (Input.touchCount == 0) return;
        foreach (Touch touch in Input.touches)
        {
            if (touch.position.x < Screen.width * .45f)
            {
                Vector2 center = new Vector2(Screen.width * .20f, Screen.height * .25f);
                move = Vector2.ClampMagnitude((touch.position - center) / 100f, 1f);
            }
            else if (touch.position.x > Screen.width * .5f && touch.position.y > Screen.height * .22f)
            {
                if (touch.phase == TouchPhase.Moved) look += touch.deltaPosition;
            }
        }
    }

    public void SetMove(Vector2 value) { move = Vector2.ClampMagnitude(value, 1f); }
    public void SetLook(Vector2 value) { look = value; }
    public void SetSprint(bool value) { sprint = value; }

    public void Shoot()
    {
        if (Time.time < nextShot || magazine <= 0) return;
        nextShot = Time.time + .105f;
        magazine--;
        if (Physics.Raycast(viewCamera.transform.position, viewCamera.transform.forward, out RaycastHit hit, 110f))
        {
            var enemy = hit.collider.GetComponentInParent<ShadowStrikeEnemy>();
            if (enemy) enemy.Damage(34f);
        }
    }

    public void Reload()
    {
        if (magazine >= 30 || reserve <= 0) return;
        int amount = Mathf.Min(30 - magazine, reserve);
        magazine += amount;
        reserve -= amount;
    }

    public void TakeDamage(float amount) { health = Mathf.Max(0f, health - amount); }
}
