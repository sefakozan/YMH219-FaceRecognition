# FaceVision — OpenCV ile Yüz Algılama ve Tanıma

**YMH219 Nesne Tabanlı Programlama  ·  5. Ödev  ·  C# / .NET 8  ·  Windows Forms**

Nesne Tabanlı Programlama (YMH 219) dersi ek uygulama ödevi (5. Ödev) kapsamında
geliştirilmiş, **OpenCvSharp** tabanlı bir Windows Forms uygulamasıdır. Kameradan
veya dosyadan alınan görüntüde yüzler algılanır, işaretlenir ve yerel bir örnek küme
üzerinde eğitilen LBPH modeliyle tanınarak benzerlik yüzdesiyle birlikte gösterilir.

## ⚠️ Kapsam ve Güvenlik Sınırı

Bu çalışma yalnızca **ders kapsamında, yerel ve gönüllü örneklerle** yapılır.
Kamuya açık alanlarda izinsiz kimlik takibi, gizli görüntü toplama veya kişileri
uzaktan izleme amacıyla kullanılmamalıdır.

## Kullanılan Teknolojiler ve NuGet Paketleri

- C# / .NET 8 (`net8.0-windows`)
- Windows Forms
- **OpenCvSharp4** (`OpenCvSharp4`, `OpenCvSharp4.runtime.win`, `OpenCvSharp4.Extensions`)
  - Yüz algılama: Haar cascade (`CascadeClassifier`)
  - Yüz tanıma: `LBPHFaceRecognizer` (OpenCvSharp.Face)
  - `BitmapConverter` ile `Mat` → `Bitmap` dönüşümü
- Model dosyası: `models/haarcascade_frontalface_default.xml` (proje ile birlikte gelir)

## Kurulum ve Çalıştırma

1. `YMH219-FaceRecognition.csproj` dosyasını Visual Studio 2022 ile açın (.NET 8 SDK gerekir).
2. İlk derlemede OpenCvSharp paketleri NuGet'ten geri yüklenir. `models/` klasöründeki
   cascade dosyası otomatik olarak çıktı klasörüne kopyalanır.
3. `F5` ile çalıştırın.

```bash
dotnet run --project YMH219-FaceRecognition.csproj
```

## Kullanım

1. Sol menüden **Fotoğraf Aç** ile bir resim seçin veya **Kamerayı Başlat** ile canlı görüntüyü açın.
2. Algılanan yüzler köşe çerçeveleriyle işaretlenir.
3. Tanıma için örnek toplayın:
   - **Kişi Kaydı** bölümüne bir isim yazın ve **Yüzü Örnek Ekle** deyin.
   - En az **iki farklı kişi** için birkaç fotoğraftan örnek ekleyin.
4. **Modeli Eğit** butonuna basın. (Uygulama sonraki açılışlarda kayıtlı örneklerle modeli kendiliğinden eğitir.)
5. Artık her yüzün üzerinde **kişinin adı ve benzerlik yüzdesi** gösterilir; sağdaki kartta en yakın
   yüzün sonucu büyük gösterge ile, altta tanıma geçmişi listelenir.

> Alternatif olarak `dataset/<KişiAdı>/` klasörlerine yüz görüntülerini elle
> kopyalayıp doğrudan "Modeli Eğit" diyebilirsiniz. Ayrıntı için `dataset/README.txt`.

## Temel Özellikler

- Kamera görüntüsü veya seçilen resim uygulamada gösterilir.
- Algılanan her yüz işaretlenir; aynı karede birden fazla yüz desteklenir.
- Yerel ve gönüllü örneklerle eğitilen LBPH modeliyle kişi tanıma yapılır.
- Sonuç, anlaşılır bir **benzerlik yüzdesi** olarak gösterilir (bkz. aşağıdaki not).
- Kamera başlatma/durdurma ve dosyadan görüntü seçme işlevleri bulunur.
- Kamera veya model dosyası bulunamadığında hata kullanıcıya bildirilir.

### İsteğe Bağlı Geliştirmeler

- **Örnek ekleme ekranı:** her örneğin yatay aynalanmış kopyası da kaydedilir (veri çoğaltma),
  böylece az fotoğrafla daha iyi tanıma sağlanır.
- **Kişi yönetimi:** kayıtlı kişiler örnek sayılarıyla listelenir; kişi silinebilir, veri kümesi klasörü açılabilir.
- **Ayarlanabilir tanıma eşiği** (varsayılan %65): eşiğin altındaki eşleşmeler "Tanınmadı" olarak işaretlenir.
- **Gizlilik modu:** tanınmayan yüzler Gauss bulanıklığıyla örtülür.
- **Tanıma geçmişi:** saat, kişi, benzerlik ve kaynak bilgisiyle listelenir.
- **Sonucu kaydetme:** çerçeve ve etiketlerle birlikte ekrandaki görüntü PNG olarak kaydedilir.
- **Algılanan yüzleri ayrı klasöre kaydetme:** son karedeki tüm yüzler kırpılıp `detected_faces/` klasörüne yazılır.
- Koyu temalı arayüz: yuvarlatılmış, simgeli butonlar ve dairesel benzerlik göstergesi.

### Benzerlik Yüzdesinin Hesaplanması

LBPH tanıyıcısı bir **uzaklık** değeri döndürür; bu değer **küçüldükçe eşleşme daha iyidir**
(0 = birebir aynı). Bu sayı yaş ya da yüzde değildir. Kullanıcıya anlaşılır olması için uzaklık şu
formülle 0–100 arası bir benzerliğe çevrilir:

```
benzerlik = 100 · e^(−uzaklık / 120)      (ör. uzaklık 30 → %78, 60 → %61)
```

Ham uzaklık değeri de sağdaki sonuç kartında ayrıca gösterilir.

## Sınıf ve Mimari Tasarımı

| Sınıf | Sorumluluk |
|-------|------------|
| `CameraService` | `VideoCapture` ile kamera erişimi |
| `FaceDetector` | Haar cascade ile yüz algılama (yüzler büyükten küçüğe sıralı) |
| `FaceRecognizerService` | LBPH ile eğitim ve tahmin |
| `FaceDataset` | Yerel veri kümesinin (kişi/örnek) yönetimi, listeleme ve silme |
| `FaceVisionService` | Yukarıdakileri birleştiren facade; benzerlik hesabı, eşik ve gizlilik bulanıklaştırma |
| `FaceMatch` | Tek bir yüzün sonucu: konum, kişi adı, benzerlik ve uzaklık |
| `AnalysisResult` / `TrainResult` | Arayüze taşınan sade sonuç nesneleri |
| `FaceOverlay` | Görüntü üzerine çerçeve ve etiketleri GDI+ ile çizer (Türkçe karakter desteği) |
| `ModernButton`, `CardPanel`, `SimilarityGauge`, `DarkListView` | Koyu tema için özel çizilen arayüz kontrolleri |
| `MainForm` | Arayüz, olay yönetimi ve kullanıcı geri bildirimi |

> Tasarım notu: Tüm OpenCvSharp tipleri `FaceVisionService` ve çekirdek sınıfların
> arkasında kalır; form yalnızca `Bitmap`, `FaceMatch` ve metinle çalışır.

## Ekran Görüntüleri

Ekran görüntülerinde gerçek kişiler yerine **yapay zekâ ile üretilmiş** (gerçekte var olmayan) yüzler kullanılmıştır.

| Yüz algılama (model eğitilmeden) | Yüz tanıma (2 kayıtlı kişi, 1 kayıtsız kişi) |
|---|---|
| ![Yüz algılama](screenshots/algilama.png) | ![Yüz tanıma](screenshots/tanima.png) |

| Gizlilik modu (tanınmayan yüz bulanıklaştırılır) |
|---|
| ![Gizlilik modu](screenshots/gizlilik.png) |

## Bilinen Sınırlamalar ve Geliştirme Notları

- OpenCvSharp yerel çalıştırma paketi nedeniyle uygulama **yalnızca Windows (x64)** üzerinde çalışır.
- LBPH tanıma, az sayıda örnekle sınırlı doğruluk sağlar; daha iyi sonuç için
  her kişi için aydınlatması ve açısı farklı birden çok örnek ekleyin.
- Benzer görünen kişiler düşük eşikte karışabilir; eşik yükseltilerek daha seçici tanıma yapılabilir.
- Veri kümesi çalıştırılabilir dosyanın yanındaki `dataset/` klasöründe tutulur.
- Kaydedilen yüzler de çalıştırılabilir dosyanın yanındaki `detected_faces/` klasörüne yazılır.

## Öğrenci Bilgileri

- **Ad Soyad:** Muhammet Sefa Kozan
- **Öğrenci No:** 250541057
