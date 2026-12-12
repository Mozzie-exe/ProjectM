using UnityEngine;
using UnityEngine.Rendering.Universal;

// Oynanışta feneri / çakmağı tutan sağ kol. HeldItems her karede, eşya yerine oturduktan sonra Hold çağırır.
// El eşyaya sabittir; ön kol ve üst kol ekranın sağ altındaki omuza iki kemik IK ile bağlanır.
// Kameranın çocuğu değil: oyuncu y'de 1.5 ölçekli, çocuk olsa kol ezilirdi.
public class HeldArm : MonoBehaviour
{
    public const string ResourcePath = "Arms/OyuncuKolu";   // Tools > Level > Refresh Arms kurar
    public const float LighterScale = 0.6f;                  // el bu boydaki çakmağa göre modellendi (6 x 2.4 cm)

    public enum Grip { Flashlight, Lighter }

    // Kamera yerelinde omuz ve dirseğin açıldığı yön
    static readonly Vector3 Shoulder = new Vector3(0.33f, -0.54f, 0.08f);
    static readonly Vector3 LighterPole = new Vector3(1f, 0.3f, -0.25f);
    static readonly Vector3 FlashlightPole = new Vector3(0.6f, -0.8f, 0f);   // dirsek aşağıda, ön kol alttan gelir

    // Elin eşya yerelindeki duruşu. Fener elin (-0.018, 0, -0.032) noktasından geçer; polis tutuşu: ön kol alttan gelir,
    // avuç sola bakar, mercek serçe parmak tarafındadır. El feneri hafif çapraz kavrar, bilek düz kalır.
    static readonly Quaternion FlashlightRot = Quaternion.LookRotation(new Vector3(-0.43f, 0.85f, 0.33f), Vector3.back);
    static readonly Vector3 FlashlightPos = new Vector3(0f, 0f, -0.035f) - FlashlightRot * new Vector3(-0.018f, 0f, -0.032f);
    // Çakmağın eni elin z'si, kalınlığı x'i boyunca; parmaklar arkadan sarar, başparmak öndedir.
    static readonly Quaternion LighterRot = Quaternion.LookRotation(Vector3.left, Vector3.up);
    static readonly Vector3 LighterPos = LighterRot * new Vector3(0.012f, 0.018f, 0.008f);

    // Kolun kendi ışığı: yalnızca ArmLayer'daki yüzeyleri aydınlatır, dünyaya değmez.
    //  - Fener yanarken yerden/duvardan dönen ışığın eldeki karşılığı.
    //  - Çakmak yanarken alevin karşılığı. Alevin asıl ışığı odaya göre ayarlı ve ele 5 cm'den vurup patlatıyor;
    //    bu yüzden o sırada el ve çakmak yalnızca bu ışığı alır.
    public const uint ArmLayer = 1u << 7;                    // "Light Layer 7"
    const uint WorldLayer = 1u;
    static readonly Vector3 BouncePos = new Vector3(0.08f, 0f, 0.22f);
    const float BounceRange = 0.9f, BounceIntensity = 0.1f;
    const float FlameRange = 0.9f, FlameIntensity = 0.08f;
    static readonly Color BounceColor = new Color(1f, 0.86f, 0.7f);

    Light fill;
    Transform upper, fore, flashlightHand, lighterHand;
    Renderer[] renderers;

    public static HeldArm Create()
    {
        var prefab = Resources.Load<GameObject>(ResourcePath);
        if (prefab == null) { Debug.LogWarning("Oyuncu kolu yok: Tools > Level > Refresh Arms"); return null; }
        var go = Instantiate(prefab);
        go.name = "OyuncuKolu";
        var arm = go.AddComponent<HeldArm>();
        arm.upper = go.transform.Find("Upper");
        arm.fore = go.transform.Find("Fore");
        arm.flashlightHand = go.transform.Find("Fener");
        arm.lighterHand = go.transform.Find("Cakmak");
        var lg = new GameObject("KolIsigi");
        lg.transform.SetParent(go.transform, false);
        arm.fill = lg.AddComponent<Light>();
        arm.fill.type = LightType.Point;
        arm.fill.shadows = LightShadows.None;
        arm.fill.GetUniversalAdditionalLightData().renderingLayers = ArmLayer;
        arm.renderers = go.GetComponentsInChildren<Renderer>(true);
        arm.Hide();
        return arm;
    }

    public void Hide()
    {
        if (gameObject.activeSelf) gameObject.SetActive(false);
    }

    public static void SetLayers(Renderer[] renderers, bool onlyArmLight)
    {
        uint mask = onlyArmLight ? ArmLayer : WorldLayer | ArmLayer;
        foreach (var r in renderers)
            if (r != null && r.renderingLayerMask != mask) r.renderingLayerMask = mask;
    }

    // flame: yanan çakmağın ışığı (titremesi ve rengi ele de yansır); yanmıyorsa null
    public void Hold(Grip grip, Transform item, Transform cam, bool flashlightOn, Light flame = null)
    {
        if (!gameObject.activeSelf) gameObject.SetActive(true);
        bool flash = grip == Grip.Flashlight;
        if (flashlightHand.gameObject.activeSelf != flash) flashlightHand.gameObject.SetActive(flash);
        if (lighterHand.gameObject.activeSelf == flash) lighterHand.gameObject.SetActive(!flash);

        bool lit = !flash && flame != null && flame.enabled;
        SetLayers(renderers, lit);
        fill.enabled = lit || (flash && flashlightOn);
        fill.range = lit ? FlameRange : BounceRange;
        fill.color = lit ? flame.color : BounceColor;
        fill.intensity = lit ? FlameIntensity * flame.intensity * 0.5f : BounceIntensity;
        // alevin ışığı, alevle göz arasında: elin oyuncuya bakan yüzü de aydınlansın
        fill.transform.position = lit
            ? flame.transform.position + (cam.position - flame.transform.position).normalized * 0.12f + Vector3.up * 0.04f
            : cam.position + cam.rotation * BouncePos;

        var p = Solve(grip, item.position, item.rotation, cam.position, cam.rotation);
        (flash ? flashlightHand : lighterHand).SetPositionAndRotation(p.handPos, p.hand);
        fore.SetPositionAndRotation(p.elbow, p.fore);
        upper.SetPositionAndRotation(p.shoulder, p.upper);
    }

    public static ArmRig.Pose Solve(Grip grip, Vector3 itemPos, Quaternion itemRot, Vector3 camPos, Quaternion camRot)
    {
        bool flash = grip == Grip.Flashlight;
        Quaternion hand = itemRot * (flash ? FlashlightRot : LighterRot);
        Vector3 pos = itemPos + itemRot * (flash ? FlashlightPos : LighterPos);
        Vector3 wrist = pos + hand * ArmRig.WristLocal(false);
        Vector3 elbow = ArmRig.Elbow(camPos + camRot * Shoulder, wrist, camRot * (flash ? FlashlightPole : LighterPole), 0f, out var shoulder);
        return new ArmRig.Pose
        {
            hand = hand, handPos = pos, elbow = elbow, shoulder = shoulder,
            fore = ArmRig.Fore((wrist - elbow).normalized, hand),
            upper = Quaternion.LookRotation(elbow - shoulder, camRot * Vector3.up)
        };
    }
}
