// Tarladaki hışırtı ne zaman çalar: oyuncu bir süre yürüyünce başlar, durunca biraz gecikerek susar.
// En çok MaxBouts kez, aralarında en az MinGap sn.
public class RustleGate
{
    public const int MaxBouts = 3;
    public const float MinGap = 25f;
    public const float StopDelay = 0.6f;      // oyuncu durduktan sonra
    public const float MaxBoutTime = 8f;
    public const float WalkBefore = 2f;       // başlamadan önce kesintisiz yürüme

    public int Bouts { get; private set; }

    bool on;
    float walked, still, boutTime;
    float silent = MinGap;

    public bool Tick(float dt, bool allowed, bool moving)
    {
        walked = allowed && moving ? walked + dt : 0f;
        still = moving ? 0f : still + dt;

        if (on)
        {
            boutTime += dt;
            if (!allowed || still >= StopDelay || boutTime >= MaxBoutTime)
            {
                on = false;
                silent = 0f;
            }
            return on;
        }

        silent += dt;
        if (Bouts < MaxBouts && silent >= MinGap && walked >= WalkBefore)
        {
            on = true;
            boutTime = 0f;
            Bouts++;
        }
        return on;
    }
}
