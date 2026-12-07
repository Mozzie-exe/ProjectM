// Not defterinin açılıp kapanma akışı; Unity'den bağımsız (testlenebilir). T açılışın saniyesidir:
// açılırken ileri, kapanırken OpenTime/CloseTime hızıyla geri akar. Yarıda yön değişince olduğu yerden döner.
public class NotebookFlow
{
    public enum State { Hidden, Opening, Open, Closing }
    public enum Cue { None, OpenSound, Hidden }

    public State Current { get; private set; } = State.Hidden;
    public float T { get; private set; }

    public bool Open()
    {
        if (Current == State.Opening || Current == State.Open) return false;
        Current = State.Opening;
        return true;
    }

    public bool Close()
    {
        if (Current == State.Hidden || Current == State.Closing) return false;
        Current = State.Closing;
        return true;
    }

    public Cue Tick(float dt)
    {
        if (Current == State.Opening)
        {
            float before = T;
            T += dt;
            var cue = before < NotebookOpenMath.SoundAt && T >= NotebookOpenMath.SoundAt ? Cue.OpenSound : Cue.None;
            if (T >= NotebookOpenMath.OpenTime) { T = NotebookOpenMath.OpenTime; Current = State.Open; }
            return cue;
        }
        if (Current == State.Closing)
        {
            T -= dt * (NotebookOpenMath.OpenTime / NotebookOpenMath.CloseTime);
            if (T <= 0f) { T = 0f; Current = State.Hidden; return Cue.Hidden; }
        }
        return Cue.None;
    }
}
