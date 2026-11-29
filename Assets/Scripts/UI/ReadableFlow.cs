// Okuma ekranının saf durum makinesi: açılış → bekleme ⇄ çevirme → kapanış. Süreler PaperFoldMath'ten.
public class ReadableFlow
{
    public enum State { Hidden, Opening, Idle, Flipping, Closing }

    public State Current { get; private set; } = State.Hidden;
    public float Clock { get; private set; }        // içinde bulunulan durumun süresi (sn)
    public bool ShowingBack { get; private set; }
    public int Folds { get; private set; }

    // Yorum yazısı ve tuş satırı yalnızca kağıt açıkken
    public bool CaptionVisible => Current == State.Idle || Current == State.Flipping;

    public void Open(int folds)
    {
        Folds = folds < 0 ? 0 : folds;
        ShowingBack = false;
        Enter(State.Opening);
    }

    public void Tick(float dt)
    {
        if (Current == State.Hidden || Current == State.Idle) { Clock += dt; return; }
        Clock += dt;
        switch (Current)
        {
            case State.Opening:
                if (Clock >= PaperFoldMath.OpenDuration(Folds)) Enter(State.Idle);
                break;
            case State.Flipping:
                if (Clock >= PaperFoldMath.Flip) { ShowingBack = !ShowingBack; Enter(State.Idle); }
                break;
            case State.Closing:
                if (Clock >= PaperFoldMath.Close) Enter(State.Hidden);
                break;
        }
    }

    public bool PressFlip()
    {
        if (Current != State.Idle) return false;
        Enter(State.Flipping);
        return true;
    }

    public bool PressClose()
    {
        if (Current == State.Hidden || Current == State.Closing) return false;
        Enter(State.Closing);
        return true;
    }

    void Enter(State s) { Current = s; Clock = 0f; }
}
