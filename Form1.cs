namespace YMH219_SpeechApp;

public partial class Form1 : Form
{
    private readonly SpeechService _speech = new();

    private readonly TextBox txtSpeak = new();
    private readonly Button btnSpeak = new();
    private readonly Button btnPause = new();
    private readonly Button btnStopSpeak = new();
    private readonly Button btnClearSpeak = new();
    private readonly TrackBar trbRate = new();
    private readonly Label lblRate = new();

    private readonly TextBox txtRecognized = new();
    private readonly Button btnListen = new();
    private readonly Button btnStopListen = new();
    private readonly Button btnClearRecognized = new();

    private readonly Label lblStatus = new();

    public Form1()
    {
        InitializeComponent();
        BuildUi();

        _speech.SpeakFinished += (s, e) => RunOnUi(UpdateUi);
        _speech.TextRecognized += (s, text) => RunOnUi(() => OnTextRecognized(text));
        FormClosing += (s, e) => _speech.Dispose();

        UpdateUi();
    }

    // Arayüzü kodla oluşturur
    private void BuildUi()
    {
        Text = "Speech-to-Text / Text-to-Speech";
        ClientSize = new Size(760, 600);
        MinimumSize = new Size(640, 520);
        StartPosition = FormStartPosition.CenterScreen;

        // ----- Text-to-Speech bölümü -----
        var grpTts = new GroupBox
        {
            Text = "Text-to-Speech (Yazıyı sesli oku)",
            Dock = DockStyle.Fill,
            Padding = new Padding(8)
        };

        txtSpeak.Multiline = true;
        txtSpeak.ScrollBars = ScrollBars.Vertical;
        txtSpeak.Dock = DockStyle.Fill;
        txtSpeak.Font = new Font("Segoe UI", 11);

        var ttsButtons = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            Height = 50,
            WrapContents = false
        };

        ConfigureButton(btnSpeak, "Başlat", BtnSpeak_Click);
        ConfigureButton(btnPause, "Duraklat", BtnPause_Click);
        ConfigureButton(btnStopSpeak, "Durdur", BtnStopSpeak_Click);
        ConfigureButton(btnClearSpeak, "Temizle", (s, e) => txtSpeak.Clear());

        lblRate.AutoSize = true;
        lblRate.Margin = new Padding(15, 10, 0, 0);
        lblRate.Text = "Hız: 0";

        trbRate.Minimum = -5;
        trbRate.Maximum = 5;
        trbRate.Value = 0;
        trbRate.Width = 140;
        trbRate.TickFrequency = 1;
        trbRate.TabStop = false;
        trbRate.ValueChanged += (s, e) =>
        {
            _speech.SetRate(trbRate.Value);
            lblRate.Text = $"Hız: {trbRate.Value}";
        };

        ttsButtons.Controls.AddRange(new Control[]
        {
            btnSpeak, btnPause, btnStopSpeak, btnClearSpeak, lblRate, trbRate
        });

        // Sıra önemli: önce Fill, sonra Bottom
        grpTts.Controls.Add(txtSpeak);
        grpTts.Controls.Add(ttsButtons);

        // ----- Speech-to-Text bölümü -----
        var grpStt = new GroupBox
        {
            Text = "Speech-to-Text (Konuşmayı yazıya çevir)",
            Dock = DockStyle.Fill,
            Padding = new Padding(8)
        };

        txtRecognized.Multiline = true;
        txtRecognized.ScrollBars = ScrollBars.Vertical;
        txtRecognized.ReadOnly = true;
        txtRecognized.Dock = DockStyle.Fill;
        txtRecognized.Font = new Font("Segoe UI", 11);

        var sttButtons = new FlowLayoutPanel
        {
            Dock = DockStyle.Bottom,
            Height = 50,
            WrapContents = false
        };

        ConfigureButton(btnListen, "Dinlemeyi Başlat", BtnListen_Click);
        ConfigureButton(btnStopListen, "Dinlemeyi Durdur", BtnStopListen_Click);
        ConfigureButton(btnClearRecognized, "Temizle", (s, e) => txtRecognized.Clear());
        btnListen.Width = 150;
        btnStopListen.Width = 150;

        sttButtons.Controls.AddRange(new Control[] { btnListen, btnStopListen, btnClearRecognized });

        grpStt.Controls.Add(txtRecognized);
        grpStt.Controls.Add(sttButtons);

        // ----- Yerleşim -----
        var table = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 2
        };
        table.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        table.RowStyles.Add(new RowStyle(SizeType.Percent, 50));
        table.Controls.Add(grpTts, 0, 0);
        table.Controls.Add(grpStt, 0, 1);

        // Aktif işlemi gösteren durum çubuğu
        lblStatus.Dock = DockStyle.Bottom;
        lblStatus.Height = 36;
        lblStatus.TextAlign = ContentAlignment.MiddleCenter;
        lblStatus.ForeColor = Color.White;
        lblStatus.Font = new Font("Segoe UI", 11, FontStyle.Bold);

        Controls.Add(table);
        Controls.Add(lblStatus);
    }

    private void ConfigureButton(Button button, string text, EventHandler onClick)
    {
        button.Text = text;
        button.Size = new Size(110, 32);
        button.TabStop = false;
        button.Click += onClick;
    }

    // Arka plan iş parçacığından gelen olayları arayüz iş parçacığına taşır
    private void RunOnUi(Action action)
    {
        if (IsDisposed || !IsHandleCreated)
        {
            return;
        }

        if (InvokeRequired)
        {
            BeginInvoke(action);
        }
        else
        {
            action();
        }
    }

    private void BtnSpeak_Click(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtSpeak.Text))
        {
            MessageBox.Show("Lütfen okutmak için bir metin yazın.", "Uyarı",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            _speech.Speak(txtSpeak.Text);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Metin okunamadı: {ex.Message}", "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        UpdateUi();
    }

    private void BtnPause_Click(object? sender, EventArgs e)
    {
        if (_speech.IsPaused)
        {
            _speech.Resume();
        }
        else
        {
            _speech.Pause();
        }

        UpdateUi();
    }

    private void BtnStopSpeak_Click(object? sender, EventArgs e)
    {
        _speech.StopSpeaking();
        UpdateUi();
    }

    private void BtnListen_Click(object? sender, EventArgs e)
    {
        try
        {
            _speech.StartListening();
        }
        catch (InvalidOperationException ex)
        {
            MessageBox.Show(
                $"Mikrofona veya konuşma tanıma servisine erişilemedi.\n\n{ex.Message}",
                "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Konuşma tanıma başlatılamadı: {ex.Message}", "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        UpdateUi();
    }

    private void BtnStopListen_Click(object? sender, EventArgs e)
    {
        _speech.StopListening();
        UpdateUi();
    }

    // Tanınan metni zaman damgasıyla listeler
    private void OnTextRecognized(string text)
    {
        txtRecognized.AppendText($"[{DateTime.Now:HH:mm:ss}] {text}{Environment.NewLine}");
    }

    // Buton durumlarını ve aktif işlem göstergesini günceller
    private void UpdateUi()
    {
        bool speaking = _speech.IsSpeaking;

        btnSpeak.Enabled = !speaking;
        btnPause.Enabled = speaking;
        btnStopSpeak.Enabled = speaking;
        btnPause.Text = _speech.IsPaused ? "Devam Et" : "Duraklat";

        btnListen.Enabled = !_speech.IsListening;
        btnStopListen.Enabled = _speech.IsListening;

        if (_speech.IsPaused)
        {
            lblStatus.Text = "● Okuma duraklatıldı";
            lblStatus.BackColor = Color.DarkOrange;
        }
        else if (speaking)
        {
            lblStatus.Text = "● Metin sesli okunuyor...";
            lblStatus.BackColor = Color.SeaGreen;
        }
        else if (_speech.IsListening)
        {
            lblStatus.Text = $"● Dinleniyor ({_speech.RecognizerName})...";
            lblStatus.BackColor = Color.Firebrick;
        }
        else
        {
            lblStatus.Text = "● Hazır";
            lblStatus.BackColor = Color.SteelBlue;
        }
    }
}