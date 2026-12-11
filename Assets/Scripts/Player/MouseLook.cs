using UnityEngine;

public class MouseLook : MonoBehaviour
{
    [Range(0.1f, 10f)]
    public float sens = 2f;

    public Transform playerBody;

    [Tooltip("Fare yukarı → aşağı bakış (Ayarlar > Y ters)")]
    public bool invertY;

    float xRot = 0f;

    // Dikey bakış sınırı (9 Aralık: 90 → 85, tam dikeye inmesin)
    public const float MaxPitch = 85f;

    // Bir karede dikey bakış açısından düşülecek miktar
    public static float PitchDelta(float mouseY, float sens, bool invert) => mouseY * sens * (invert ? -1f : 1f);

    // Dikey bakış açısı. Kamerayı dışarıdan çeviren olaylar (ahır) bittiğinde bununla senkronlanır,
    // yoksa MouseLook açıldığında eski açıya sıçrar.
    public float Pitch
    {
        get => xRot;
        set => xRot = Mathf.Clamp(value, -MaxPitch, MaxPitch);
    }

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void Update()
    {
        // Esc artık duraklatma menüsünü açar (PauseMenu); imleci o yönetir.
        // Pencere odağı kaybolup imleç serbest kalırsa tıklayınca geri kilitlenir.
        if (Input.GetMouseButtonDown(0) && Cursor.lockState != CursorLockMode.Locked && !PauseMenu.IsPaused)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        // Skip look input while the cursor is unlocked
        if (Cursor.lockState != CursorLockMode.Locked) return;

        // No Time.deltaTime: mouse delta is already per-frame
        float rotX = Input.GetAxisRaw("Mouse X") * sens;
        xRot -= PitchDelta(Input.GetAxisRaw("Mouse Y"), sens, invertY);
        xRot = Mathf.Clamp(xRot, -MaxPitch, MaxPitch);
        transform.localRotation = Quaternion.Euler(xRot, 0f, 0f);

        playerBody.Rotate(Vector3.up * rotX);
    }
}