# YMH219 · OpenCV ile Yüz Algılama ve Tanıma

Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi (7. Ödev) kapsamında
geliştirilmiş, **OpenCvSharp** tabanlı bir Windows Forms uygulamasıdır. Kameradan
veya dosyadan alınan görüntüde yüzler algılanır, dikdörtgenle işaretlenir ve yerel
bir örnek küme üzerinde eğitilen LBPH modeliyle temel tanıma/etiketleme yapılır.

## ⚠️ Kapsam ve Güvenlik Sınırı

Bu çalışma yalnızca **ders kapsamında, yerel ve gönüllü örneklerle** yapılır.
Kamuya açık alanlarda izinsiz kimlik takibi, gizli görüntü toplama veya kişileri
uzaktan izleme amacıyla kullanılmamalıdır.

## Kullanılan Teknoloji / NuGet Paketleri

- C# / .NET 8 (`net8.0-windows`)
- Windows Forms
- **OpenCvSharp4** (`OpenCvSharp4`, `OpenCvSharp4.runtime.win`, `OpenCvSharp4.Extensions`)
  - Yüz algılama: Haar cascade (`CascadeClassifier`)
  - Yüz tanıma: `LBPHFaceRecognizer` (OpenCvSharp.Face)
  - `BitmapConverter` ile `Mat` → `Bitmap` dönüşümü
- Model dosyası: `models/haarcascade_frontalface_default.xml` (proje ile birlikte gelir)

## Kurulum ve Çalıştırma Adımları

1. `YMH219-FaceRecognition.csproj` dosyasını Visual Studio 2022 ile açın (.NET 8 SDK gerekir).
2. İlk derlemede OpenCvSharp paketleri NuGet'ten geri yüklenir. `models/` klasöründeki
   cascade dosyası otomatik olarak çıktı klasörüne kopyalanır.
3. `F5` ile çalıştırın.

```bash
dotnet run --project YMH219-FaceRecognition.csproj
```

## Nasıl Kullanılır?

1. **Kamera Başlat** ile canlı görüntüyü açın (veya **Görüntü Seç** ile dosyadan bir resim seçin).
2. Algılanan yüzler yeşil dikdörtgenle işaretlenir.
3. Tanıma için örnek toplayın:
   - "Kişi adı" alanına bir isim yazın ve **Yüzü Örnek Olarak Ekle** deyin.
   - En az **iki farklı kişi/etiket** için birkaç örnek ekleyin (ya da kendi
     yüzünüzün farklı örneklerini kullanın).
4. **Modeli Eğit** butonuna basın.
5. Bundan sonra algılanan yüzlerin üzerinde tahmin edilen **etiket ve güven skoru** gösterilir.

> Alternatif olarak `dataset/<KişiAdı>/` klasörlerine yüz görüntülerini elle
> kopyalayıp doğrudan "Modeli Eğit" diyebilirsiniz. Ayrıntı için `dataset/README.txt`.

## Uygulamanın Temel Özellikleri

- Kamera görüntüsü veya seçilen resim uygulamada gösterilir (`PictureBox`).
- Algılanan her yüz dikdörtgenle işaretlenir.
- En az iki yerel/gönüllü etiketle temel tanıma gösterimi yapılır.
- Tahmin edilen etiket ve güven skoru (LBPH confidence) arayüzde gösterilir.
- **Kamera Başlat/Durdur** ve **Görüntü Seç** işlevleri bulunur.
- Kamera veya model dosyası bulunamadığında hata kullanıcıya bildirilir.

### İsteğe Bağlı Geliştirmeler (eklendi)

- Basit örnek ekleme ekranı ("Yüzü Örnek Olarak Ekle").
- Aynı karede birden fazla yüz işaretlenir.
- **Algılanan yüzleri ayrı klasöre kaydetme:** "Algılanan Yüzleri Kaydet" butonu,
  son karedeki tüm yüzleri kırpıp `detected_faces/` klasörüne ayrı PNG dosyaları
  olarak kaydeder.

## Sınıf / Mimari Tasarımı

| Sınıf | Sorumluluk |
|-------|------------|
| `CameraService` | `VideoCapture` ile kamera erişimi |
| `FaceDetector` | Haar cascade ile yüz algılama |
| `FaceRecognizerService` | LBPH ile eğitim ve tahmin |
| `FaceDataset` | Yerel veri kümesinin (etiket/örnek) yönetimi |
| `FaceVisionService` | Yukarıdakileri birleştiren facade; `Mat`→`Bitmap` |
| `AnalysisResult` / `TrainResult` | Arayüze taşınan sade sonuç nesneleri |
| `MainForm` | Arayüz, olay yönetimi ve kullanıcı geri bildirimi |

> Tasarım notu: Tüm OpenCvSharp tipleri `FaceVisionService` ve çekirdek sınıfların
> arkasında kalır; form yalnızca `Bitmap` ve metinle çalışır. `LBPHFaceRecognizer`
> için **düşük güven (confidence) değeri daha iyi eşleşme** anlamına gelir; eşik
> `80` olarak ayarlanmıştır.

## Ekran Görüntüleri

| Yüz algılama | Yüz tanıma |
|---|---|
| ![Yüz algılama](screenshots/algilama.png) | ![Yüz tanıma](screenshots/tanima.png) |

## Bilinen Sınırlamalar / Geliştirme Notları

- OpenCvSharp yerel çalıştırma paketi nedeniyle uygulama **yalnızca Windows (x64)** üzerinde çalışır.
- LBPH tanıma, az sayıda örnekle sınırlı doğruluk sağlar; daha iyi sonuç için
  her kişi için aydınlatması farklı birden çok örnek ekleyin.
- Veri kümesi çalıştırılabilir dosyanın yanındaki `dataset/` klasöründe tutulur.
- Kaydedilen yüzler de çalıştırılabilir dosyanın yanındaki `detected_faces/` klasörüne yazılır.

## Öğrenci Bilgileri

- **Ad Soyad:** Muhammet Sefa Kozan
- **Öğrenci No:** 250541057
