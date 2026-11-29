# YMH219-SpeechApp

Metni sesli okuyan (Text-to-Speech) ve mikrofondan alınan konuşmayı metne çeviren (Speech-to-Text) bir Windows Forms uygulaması. Nesne Tabanlı Programlama (YMH 219) dersi uygulama ödevidir.

## Kullanılan Teknolojiler

- C#
- .NET (Windows Forms)
- NuGet paketi: `System.Speech` (SpeechSynthesizer, SpeechRecognitionEngine)
- Visual Studio
- Git / GitHub

## Kurulum ve Çalıştırma

1. Depoyu klonlayın:

   ```
   git clone https://github.com/250541132-cloud/YMH219-SpeechApp.git
   ```

2. `YMH219-SpeechApp.slnx` (veya `.sln`) dosyasını Visual Studio ile açın.
3. NuGet paketleri otomatik geri yüklenir. Gerekirse `Install-Package System.Speech` komutunu çalıştırın.
4. **F5** tuşuyla projeyi çalıştırın.

Gereksinimler: Windows, .NET SDK, Speech-to-Text için mikrofon ve Windows'ta yüklü bir konuşma tanıma dili (Ayarlar > Zaman ve dil > Dil ve bölge).

## Nasıl Kullanılır

**Text-to-Speech**

1. Üstteki metin kutusuna okutmak istediğiniz yazıyı girin.
2. **Başlat** ile okumayı başlatın, **Duraklat / Devam Et** ve **Durdur** ile kontrol edin.
3. Hız çubuğuyla okuma hızını değiştirin, **Temizle** ile metni silin.

**Speech-to-Text**

1. **Dinlemeyi Başlat** düğmesine basın ve mikrofona konuşun.
2. Tanınan konuşma, zaman damgasıyla alttaki kutuya eklenir.
3. **Dinlemeyi Durdur** ile dinlemeyi bitirin, **Temizle** ile kutuyu boşaltın.

## Temel Özellikler

- Metin alanındaki yazıyı sesli okuma
- Başlat, Duraklat / Devam Et, Durdur ve Temizle işlevleri
- Okuma hızı ayarı
- Mikrofondan alınan konuşmayı metin alanına aktarma
- Tanınan metinlerin zaman damgasıyla listelenmesi
- Mikrofon veya konuşma servisine erişilemediğinde anlaşılır hata mesajı
- Durum çubuğunda aktif işlemin renkli gösterimi
- Nesne tabanlı yapı: `SpeechService` (konuşma işlemleri), `Form1` (arayüz)

## Ekran Görüntüleri

### Text-to-Speech

![Text-to-Speech](screenshots/tts.png)

### Speech-to-Text

![Speech-to-Text](screenshots/stt.png)

## Bilinen Sınırlamalar / Geliştirme Notları

- Konuşma tanıma için Windows'ta İngilizce (ABD) tanıma dili yüklü olmalıdır. Türkçe tanıma desteklenmemektedir.
- Tanıma doğruluğu mikrofon kalitesine ve telaffuza bağlıdır.
- Ses seçimi ve tanınan metni .txt dosyasına kaydetme henüz yoktur.

## Öğrenci

Esmanur Ulu - 250541132
