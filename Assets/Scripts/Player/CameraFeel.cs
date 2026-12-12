using UnityEngine;
using UnityEngine.Rendering;

// Oyuncu kamerasına eklenir (11 Aralık, K1/K4):
// - koşarken görüş açısı hafifçe genişler,
// - ani olaylarda (CameraFeel.Shake) kısa sarsıntı.
// Kaymalar yalnızca bu kamera çizilirken eklenir ve çizimden sonra geri alınır. Böylece kameranın açısını
// ve görüş açısını yazan diğer kodlar (MouseLook, sinematikler, şömine, sandalye, Ayarlar) bundan etkilenmez;
// etkileşim ışını da sarsıntıdan bağımsız kalır.
[RequireComponent(typeof(Camera))]
public class CameraFeel : MonoBehaviour
{
    static CameraFeelMath.ShakeState shake;

    // Domain reload kapalı: önceki Play'den kalan sarsıntı taşınmasın
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetState() => shake = new CameraFeelMath.ShakeState();

    // Ani olay sarsıntısı: amplitude derece, duration saniye. Zayıf olan güçlüyü kesmez.
    public static void Shake(float amplitude, float duration) => shake.Add(amplitude, duration, Time.time);

    Camera cam;
    PlayerMovement player;
    HeadBob bob;
    float fovKick;
    Vector3 shakeAngles;

    bool applied;
    Quaternion savedRot;
    float savedFov;

    void Awake()
    {
        cam = GetComponent<Camera>();
        player = GetComponentInParent<PlayerMovement>();
        bob = GetComponentInParent<HeadBob>();
    }

    void OnEnable()
    {
        RenderPipelineManager.beginCameraRendering += BeginRender;
        RenderPipelineManager.endCameraRendering += EndRender;
    }

    void OnDisable()
    {
        RenderPipelineManager.beginCameraRendering -= BeginRender;
        RenderPipelineManager.endCameraRendering -= EndRender;
        Restore();
    }

    void LateUpdate()
    {
        // Oyuncu kilitliyken (okuma, sinematik) koşma genişlemesi sıfıra döner; sarsıntı sürer
        bool active = player != null && player.isActiveAndEnabled;
        float intensity = bob != null ? bob.intensity : 1f;
        bool sprinting = active && player.IsSprinting;

        float dt = Time.deltaTime;
        fovKick = Mathf.Lerp(fovKick, CameraFeelMath.TargetFov(0f, sprinting, intensity), 1f - Mathf.Exp(-CameraFeelMath.FovBlend * dt));
        shakeAngles = CameraFeelMath.ShakeAngles(Time.time, shake.Amplitude(Time.time));
    }

    void BeginRender(ScriptableRenderContext ctx, Camera c)
    {
        if (c != cam) return;
        Restore();   // önceki çizim bitmeden yenisi gelirse üst üste binmesin
        savedRot = transform.localRotation;
        savedFov = cam.fieldOfView;
        applied = true;
        transform.localRotation = savedRot * Quaternion.Euler(shakeAngles);
        cam.fieldOfView = savedFov + fovKick;
    }

    void EndRender(ScriptableRenderContext ctx, Camera c)
    {
        if (c == cam) Restore();
    }

    void Restore()
    {
        if (!applied) return;
        applied = false;
        transform.localRotation = savedRot;
        cam.fieldOfView = savedFov;
    }
}
