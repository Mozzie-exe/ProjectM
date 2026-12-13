using UnityEngine;

// Kilitli kapıyı doğru anahtar envanterdeyse otomatik açar. Door ile aynı objeye eklenir.
[RequireComponent(typeof(Door))]
public class KeyLock : MonoBehaviour, IDoorLock
{
    public string requiredKey = ItemIds.KeyShed;
    public bool consumeKey = false;

    [Header("Yazılar")]
    public string unlockMessage = "Anahtar uydu.";
    public string wrongKeyMessage = "Bu anahtar uymuyor.";
    [Tooltip("Hiç anahtar yokken gösterilir. Boşsa kapının lockedText'i kullanılır.")]
    public string noKeyMessage = "";
    [Tooltip("Anahtarın nerede aranacağı. Yanlış anahtarla denenince de gösterilir.")]
    public string hint = "";
    [Tooltip("Bu ipucu bulunduysa hint yerine clueHint gösterilir.")]
    public string hintClue = "";
    public string clueHint = "";

    [Header("Kilit açılınca")]
    public GameObject[] hideOnUnlock;  // asma kilit, zincir...
    public AudioClip unlockSound;

    public bool TryUnlock(Transform interactor)
    {
        var inv = PlayerInventory.Instance;
        if (inv != null && inv.Has(requiredKey))
        {
            if (consumeKey) inv.Remove(requiredKey);
            HideLocks();
            if (unlockSound == null) unlockSound = Resources.Load<AudioClip>("Locks/Kilit_Acma");
            if (unlockSound != null) GameAudio.PlayAt(unlockSound, transform.position, 1f, AudioChannel.SFX, 20f, 1.5f, false);
            HudMessage.Show(unlockMessage);
            SaveGame.Request();
            return true;
        }

        HudMessage.Show(LockedLine(inv != null && inv.HasAnyKey(), !string.IsNullOrEmpty(hintClue) && Progress.Has(hintClue)));
        return false;
    }

    public void HideLocks()
    {
        foreach (var go in hideOnUnlock)
            if (go != null) go.SetActive(false);
    }

    // Kilitli kapının yazısı, çevrilmiş: ne olduğu + nerede aranacağı
    public string LockedLine(bool hasAnyKey, bool hasClue)
    {
        string first = hasAnyKey ? wrongKeyMessage : string.IsNullOrEmpty(noKeyMessage) ? GetComponent<Door>().lockedText : noKeyMessage;
        string second = hasClue && !string.IsNullOrEmpty(clueHint) ? clueHint : hint;
        return string.IsNullOrEmpty(second) ? Loc.T(first) : Loc.T(first) + " " + Loc.T(second);
    }
}
