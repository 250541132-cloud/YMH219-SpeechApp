using System.Speech.Recognition;
using System.Speech.Synthesis;

namespace YMH219_SpeechApp;

public class SpeechService : IDisposable
{
    private readonly SpeechSynthesizer _synth = new();
    private SpeechRecognitionEngine? _engine;

    public bool IsSpeaking { get; private set; }
    public bool IsPaused { get; private set; }
    public bool IsListening { get; private set; }
    public string RecognizerName { get; private set; } = "-";

    public event EventHandler? SpeakFinished;
    public event EventHandler<string>? TextRecognized;

    public SpeechService()
    {
        _synth.SpeakCompleted += (s, e) =>
        {
            IsSpeaking = false;
            IsPaused = false;
            SpeakFinished?.Invoke(this, EventArgs.Empty);
        };
    }

    public void SetRate(int rate) => _synth.Rate = rate;

    // ---------- Text-to-Speech ----------

    public void Speak(string text)
    {
        if (IsSpeaking)
        {
            return;
        }

        IsSpeaking = true;
        IsPaused = false;
        _synth.SpeakAsync(text);
    }

    public void Pause()
    {
        if (IsSpeaking && !IsPaused)
        {
            _synth.Pause();
            IsPaused = true;
        }
    }

    public void Resume()
    {
        if (IsPaused)
        {
            _synth.Resume();
            IsPaused = false;
        }
    }

    public void StopSpeaking()
    {
        if (!IsSpeaking)
        {
            return;
        }

        Resume();
        _synth.SpeakAsyncCancelAll();
    }

    // ---------- Speech-to-Text ----------

    // Türkçe tanıyıcıyı tercih eder, yoksa İngilizce, o da yoksa ilk bulunanı kullanır
    private static RecognizerInfo? PickRecognizer()
    {
        var all = SpeechRecognitionEngine.InstalledRecognizers();

        return all.FirstOrDefault(r => r.Culture.Name == "tr-TR")
            ?? all.FirstOrDefault(r => r.Culture.TwoLetterISOLanguageName == "en")
            ?? all.FirstOrDefault();
    }

    public void StartListening()
    {
        if (IsListening)
        {
            return;
        }

        RecognizerInfo? info = PickRecognizer();
        if (info == null)
        {
            throw new InvalidOperationException(
                "Bilgisayarda yüklü bir konuşma tanıma dili bulunamadı. " +
                "Windows Ayarları > Zaman ve dil > Konuşma bölümünden bir dil ekleyin.");
        }

        try
        {
            _engine = new SpeechRecognitionEngine(info);
            _engine.LoadGrammar(new DictationGrammar());
            _engine.SetInputToDefaultAudioDevice();   // Mikrofon yoksa hata fırlatır
            _engine.SpeechRecognized += (s, e) => TextRecognized?.Invoke(this, e.Result.Text);
            _engine.RecognizeAsync(RecognizeMode.Multiple);

            RecognizerName = info.Culture.DisplayName;
            IsListening = true;
        }
        catch
        {
            _engine?.Dispose();
            _engine = null;
            throw;
        }
    }

    public void StopListening()
    {
        if (!IsListening || _engine == null)
        {
            return;
        }

        _engine.RecognizeAsyncCancel();
        _engine.Dispose();
        _engine = null;
        IsListening = false;
    }

    public void Dispose()
    {
        StopListening();
        _synth.Dispose();
    }
}