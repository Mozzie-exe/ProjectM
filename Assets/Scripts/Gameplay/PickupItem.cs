using UnityEngine;
using UnityEngine.Events;

// Alınabilir eşya (anahtar, kürek...). İstenirse bir şart sağlanana kadar alınamaz (korkuluğun cebi gibi).
public class PickupItem : MonoBehaviour, IInteractable, ISaveState
{
    public string itemId = ItemIds.KeyShed;
    public string displayName = "Kulübe anahtarı";
    public string prompt = "Al";
    [TextArea] public string pickupMessage = "";

    [Header("Şart (opsiyonel)")]
    [Tooltip("Bu eşya/ipucu bulunmadan alınamaz.")]
    public string requiredId = "";
    public string gatedPrompt = "İncele";
    [TextArea] public string gatedMessage = "";

    [Header("Alınınca")]
    public GameObject hideObject;      // boşsa bu obje gizlenir
    public AudioClip pickupSound;
    public UnityEvent onPickedUp;

    bool taken;

    bool Allowed => Progress.Has(requiredId);

    public string GetPrompt()
    {
        if (taken) return null;
        return Allowed ? PromptText(prompt, displayName) : gatedPrompt;
    }

    // Parça parça çevrilir: "Al: Bodrum anahtarı" → "Take: Basement key"
    public static string PromptText(string prompt, string displayName) => Loc.T(prompt) + ": " + Loc.T(displayName);

    public static string TakenText(string pickupMessage, string displayName)
        => string.IsNullOrEmpty(pickupMessage) ? Loc.F("{0} alındı.", Loc.T(displayName)) : Loc.T(pickupMessage);

    public void Interact(Transform interactor)
    {
        if (taken) return;
        if (!Allowed)
        {
            HudMessage.Show(gatedMessage);
            return;
        }

        taken = true;
        if (PlayerInventory.Instance != null) PlayerInventory.Instance.Add(itemId, displayName);
        HudMessage.Show(TakenText(pickupMessage, displayName));
        if (pickupSound == null && itemId.StartsWith("key_"))
        {
            var keys = Resources.LoadAll<AudioClip>("Keys");   // sahnede ses atanmamış anahtarlar
            if (keys.Length > 0) pickupSound = keys[Random.Range(0, keys.Length)];
        }
        if (pickupSound == null)   // anahtar dışı eşyalar: çakmak kendi kapak sesi, diğerleri ele alma
            pickupSound = Resources.Load<AudioClip>(itemId == "cakmak" ? "Lighter/Cakmak_Kapak" : "Pickup/Esya_Alma");
        if (pickupSound != null) GameAudio.PlayAt(pickupSound, transform.position, 1f, AudioChannel.SFX, 15f, 1f);
        onPickedUp?.Invoke();
        (hideObject != null ? hideObject : gameObject).SetActive(false);
    }

    public string SaveState() => taken ? "1" : null;
    public void LoadState(string state)
    {
        taken = true;
        (hideObject != null ? hideObject : gameObject).SetActive(false);
    }
}
