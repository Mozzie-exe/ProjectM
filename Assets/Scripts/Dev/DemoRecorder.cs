using System.Collections;
using System.IO;
using UnityEngine;

// Geliştirme aracı: şömine demosunu otomatik oynatıp her kareyi tek bir MJPEG dosyasına kaydeder.
// Oyunda kendiliğinden çalışmaz; Play modunda bir objeye eklenince başlar.
public class DemoRecorder : MonoBehaviour
{
    public string outputPath = "Recordings/fireplace_demo.mjpeg";
    public int fps = 30;
    public int width = 1280;
    [Range(1, 100)] public int jpgQuality = 88;

    public bool Done { get; private set; }
    public string Status { get; private set; } = "başlıyor";
    public int Frames { get; private set; }

    bool recording;
    FileStream file;
    RenderTexture rt;
    Texture2D readTex;
    Transform player, camHolder, cam;
    Component mouseLook;
    bool prevRunInBg;

    IEnumerator Start()
    {
        prevRunInBg = Application.runInBackground;
        Application.runInBackground = true;

        SaveGame.Disabled = true;   // oyuncunun kaydına dokunma
        // 1) menü + sinematik atla
        Status = "menü geçiliyor";
        var intro = FindAnyObjectByType<IntroCinematic>(FindObjectsInactive.Include);
        if (intro) intro.autoSkipInEditor = true;
        PlayerPrefs.SetInt("IntroCinematic.Seen", 1);
        var menu = FindAnyObjectByType<MainMenu>();
        if (menu)
        {
            var m = typeof(MainMenu).GetMethod("OnStart", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            m.Invoke(menu, null);
            float t0 = Time.realtimeSinceStartup;
            while (MainMenu.IsOpen && Time.realtimeSinceStartup - t0 < 15f) yield return null;
        }
        if (intro)
        {
            var hf = typeof(IntroCinematic).GetField("handedOff", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            float t0 = Time.realtimeSinceStartup;
            while (hf != null && !(bool)hf.GetValue(intro) && Time.realtimeSinceStartup - t0 < 20f)
            {
                // ilk izleyişse atlama tuşu yerine doğrudan atla
                var sk = typeof(IntroCinematic).GetField("skipClock", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
                if (sk != null && (float)sk.GetValue(intro) < 0f) sk.SetValue(intro, 0f);
                yield return null;
            }
        }
        yield return new WaitForSecondsRealtime(3f);

        var pgo = GameObject.Find("Player");
        player = pgo.transform;
        camHolder = player.Find("CamHolder");
        cam = camHolder.Find("Camera");
        mouseLook = camHolder.GetComponent("MouseLook");

        // 2) salona yerleş
        Status = "salona yerleşiliyor";
        var cc = player.GetComponent<CharacterController>();
        cc.enabled = false;
        player.position = new Vector3(-101.4f, 12.2f, 189.6f);
        player.rotation = Quaternion.Euler(0f, -8f, 0f);
        cc.enabled = true;
        SetPitch(4f);
        var fl = cam.GetComponent<Flashlight>();
        if (fl) fl.SetOn(true, false);
        Cursor.lockState = CursorLockMode.Locked;
        yield return new WaitForSecondsRealtime(1f);

        // 3) kayıt başlar
        BeginRecording();
        Status = "kaydediliyor";

        yield return Wait(1.0f);
        // şömineye doğru yürü
        yield return Walk(new Vector3(-102.2f, 0f, 193.0f), 3.2f);
        yield return Wait(0.4f);

        // çakmağa bak
        var lighter = GameObject.Find("Somine/Cakmak");
        yield return LookAt(lighter.transform.position + Vector3.up * 0.08f, 1.0f);
        yield return Wait(1.6f);
        var pick = lighter.GetComponent<PickupItem>();
        pick.Interact(cam);
        yield return Wait(3.4f);

        // eldeki eşya değiştir: çakmak, sonra fener
        var hands = cam.GetComponent<HeldItems>();
        yield return LookAt(new Vector3(-102.2f, 12.6f, 197f), 0.9f);
        yield return Wait(1.6f);   // ipucu yazısı
        if (hands) { yield return StartCoroutine(hands.SwitchTo(HeldItems.Item.Lighter)); }
        yield return Wait(2.2f);
        if (hands) { yield return StartCoroutine(hands.SwitchTo(HeldItems.Item.Flashlight)); }
        yield return Wait(1.0f);

        // ocağa bak ve yak
        yield return LookAt(new Vector3(-102.2f, 11.7f, 196.4f), 0.9f);
        yield return Wait(1.5f);
        var fpGo = GameObject.Find("Somine/Somine_Etkilesim");
        var fp = fpGo.GetComponent<Fireplace>();
        fp.Interact(cam);
        var busyF = typeof(Fireplace).GetField("busy", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
        yield return null;
        while ((bool)busyF.GetValue(fp)) { Cursor.lockState = CursorLockMode.Locked; yield return null; }
        yield return Wait(1.5f);
        // biraz geri çekil, ateşi izle
        SyncPitchFromCamera();
        yield return Walk(new Vector3(-102.2f, 0f, 190.4f), 2.0f, true);
        yield return LookAt(new Vector3(-102.2f, 12.0f, 196.4f), 0.8f);
        yield return Wait(4.0f);

        EndRecording();
        Status = "bitti";
        Done = true;
        Application.runInBackground = prevRunInBg;
    }

    // ---------------- hareket / bakış ----------------

    IEnumerator Wait(float s)
    {
        float t = 0f;
        while (t < s) { t += Time.deltaTime; Cursor.lockState = CursorLockMode.Locked; yield return null; }
    }

    IEnumerator Walk(Vector3 target, float time, bool backwards = false)
    {
        var cc = player.GetComponent<CharacterController>();
        Vector3 start = player.position;
        Vector3 flat = new Vector3(target.x - start.x, 0f, target.z - start.z);
        float yaw0 = player.eulerAngles.y;
        float yaw1 = backwards ? yaw0 : Mathf.Atan2(flat.x, flat.z) * Mathf.Rad2Deg;
        float t = 0f;
        Vector3 moved = Vector3.zero;
        while (t < time)
        {
            t += Time.deltaTime;
            float k = Mathf.Clamp01(t / time);
            float e = k * k * (3f - 2f * k);
            player.rotation = Quaternion.Euler(0f, Mathf.LerpAngle(yaw0, yaw1, Mathf.Clamp01(k * 3f)), 0f);
            Vector3 want = flat * e;
            Vector3 step = want - moved;
            cc.Move(step + Vector3.down * 2f * Time.deltaTime);
            moved = want;
            Cursor.lockState = CursorLockMode.Locked;
            yield return null;
        }
    }

    IEnumerator LookAt(Vector3 point, float time)
    {
        Vector3 d = point - cam.position;
        float yaw1 = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg;
        float pitch1 = -Mathf.Atan2(d.y, new Vector2(d.x, d.z).magnitude) * Mathf.Rad2Deg;
        float yaw0 = player.eulerAngles.y;
        float pitch0 = GetPitch();
        float t = 0f;
        while (t < time)
        {
            t += Time.deltaTime;
            float k = Mathf.Clamp01(t / time);
            float e = k * k * (3f - 2f * k);
            player.rotation = Quaternion.Euler(0f, Mathf.LerpAngle(yaw0, yaw1, e), 0f);
            SetPitch(Mathf.Lerp(pitch0, pitch1, e));
            Cursor.lockState = CursorLockMode.Locked;
            yield return null;
        }
    }

    float GetPitch() => (float)mouseLook.GetType().GetProperty("Pitch").GetValue(mouseLook, null);

    void SetPitch(float p)
    {
        mouseLook.GetType().GetProperty("Pitch").SetValue(mouseLook, p, null);
        camHolder.localRotation = Quaternion.Euler(p, 0f, 0f);
    }

    void SyncPitchFromCamera()
    {
        float p = camHolder.localEulerAngles.x;
        if (p > 180f) p -= 360f;
        SetPitch(p);
    }

    // ---------------- kayıt ----------------

    void BeginRecording()
    {
        Time.captureFramerate = fps;
        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
        file = new FileStream(outputPath, FileMode.Create, FileAccess.Write);
        recording = true;
        StartCoroutine(CaptureLoop());
    }

    void EndRecording()
    {
        recording = false;
        Time.captureFramerate = 0;
        if (file != null) { file.Flush(); file.Dispose(); file = null; }
    }

    IEnumerator CaptureLoop()
    {
        var eof = new WaitForEndOfFrame();
        while (recording)
        {
            yield return eof;
            if (!recording) break;
            var shot = ScreenCapture.CaptureScreenshotAsTexture();
            int w = width;
            int h = Mathf.RoundToInt(width * (float)shot.height / shot.width / 2f) * 2;
            if (rt == null || rt.width != w || rt.height != h)
            {
                if (rt) rt.Release();
                rt = new RenderTexture(w, h, 0);
                readTex = new Texture2D(w, h, TextureFormat.RGB24, false);
            }
            Graphics.Blit(shot, rt);
            var prev = RenderTexture.active;
            RenderTexture.active = rt;
            readTex.ReadPixels(new Rect(0, 0, w, h), 0, 0);
            readTex.Apply();
            RenderTexture.active = prev;
            Destroy(shot);
            var jpg = readTex.EncodeToJPG(jpgQuality);
            file.Write(jpg, 0, jpg.Length);
            Frames++;
        }
    }

    void OnDestroy()
    {
        EndRecording();
        Application.runInBackground = prevRunInBg;
    }
}
