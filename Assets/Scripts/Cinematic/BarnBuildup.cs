// Ahır olayından önceki bekleyiş: kapı açıkken ve oyuncu ahırın içindeyken samanlıkta adım öbekleri çalar
// (oyuncu yürüdükçe ya da uzun süre durduğunda), en az MinBuildup sn ve MinClusters öbekten sonra en az Silence sn
// tam sessizlik olur ve olay, oyuncu ahırın ön bölümündeyken bir kez tetiklenir. Oyuncu ahırdan çıkarsa bekleyiş
// baştan başlar.
public class BarnBuildup
{
    public const float MinBuildup = 8f, Silence = 2f, StepMove = 1.5f, StepCooldown = 1.2f, StepIdle = 4f;
    public const int MinClusters = 2;
    const float Eps = 1e-4f;

    public enum Event { None, Steps, Fire }

    public bool Fired { get; private set; }
    public int Clusters { get; private set; }
    public float Elapsed => elapsed;      // ahırda geçen süre (uğultu buna göre yükselir)
    public bool IsSilent => silent;       // bekleyiş bitti, patlamadan önceki sessizlik

    float elapsed, moved, sinceStep, cooldown, silence;
    bool silent;

    // inBarn: oyuncu ahırın içinde (çıkarsa her şey sıfırlanır). inView: ahırın ön bölümünde, balyaların ve
    // korkuluğun göründüğü yerde. Bekleyiş ahırın her yerinde sayar; sessizlik bitince olay oyuncu ön bölüme
    // gelene kadar bekler (o sırada ses yok).
    public Event Tick(float dt, bool doorOpen, bool inBarn, bool inView, float movedThisFrame)
    {
        if (!doorOpen || Fired) return Event.None;
        if (!inBarn) { Reset(); return Event.None; }

        elapsed += dt;
        if (silent)
        {
            silence += dt;
            if (silence < Silence - Eps || !inView) return Event.None;
            Fired = true;
            return Event.Fire;
        }
        if (elapsed >= MinBuildup - Eps && Clusters >= MinClusters)
        {
            silent = true;
            silence = 0f;
            return Event.None;
        }

        sinceStep += dt;
        cooldown -= dt;
        moved += movedThisFrame;
        if (cooldown <= Eps && (moved >= StepMove - Eps || sinceStep >= StepIdle - Eps))
        {
            Clusters++;
            moved = 0f;
            sinceStep = 0f;
            cooldown = StepCooldown;
            return Event.Steps;
        }
        return Event.None;
    }

    void Reset()
    {
        elapsed = moved = sinceStep = cooldown = silence = 0f;
        silent = false;
        Clusters = 0;
    }
}
