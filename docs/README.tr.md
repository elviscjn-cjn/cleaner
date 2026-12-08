<p align="center">
  <a href="../README.md">简体中文</a> ·
  <a href="README.en.md">English</a> ·
  <a href="README.zh-TW.md">繁體中文</a> ·
  <a href="README.ja.md">日本語</a> ·
  <a href="README.ko.md">한국어</a> ·
  <a href="README.es.md">Español</a> ·
  <a href="README.fr.md">Français</a> ·
  <a href="README.de.md">Deutsch</a> ·
  <a href="README.ru.md">Русский</a> ·
  <a href="README.pt.md">Português</a> ·
  <a href="README.it.md">Italiano</a> ·
  <a href="README.ar.md">العربية</a> ·
  <a href="README.hi.md">हिन्दी</a> ·
  <a href="README.id.md">Bahasa Indonesia</a> ·
  <a href="README.vi.md">Tiếng Việt</a> ·
  <a href="README.th.md">ไทย</a> ·
  <strong>Türkçe</strong> ·
  <a href="README.pl.md">Polski</a> ·
  <a href="README.nl.md">Nederlands</a> ·
  <a href="README.uk.md">Українська</a>
</p>

# cleaner

**Sürekli çalışan yazılımları temizledikten sonra tek tıkla geri getirebilen hafif bir Windows görev yöneticisi.**

cleaner, C# ve WPF ile yazılmış hafif bir Windows görev yöneticisidir. İşlemleri görüntüleme ve sonlandırmanın yanı sıra, beyaz listeye göre gereksiz yazılımları tek tıkla kapatabilir, bilgisayarı kapatmadan önce ortamı tamamen temizleyebilir ve temizlik sonrasında sistem tepsisinde sürekli çalışan araçlarınızı (giriş yöntemleri, ekran görüntüsü, çeviri, ses kontrolü vb.) tek seferde yeniden başlatarak hepsini tek tek elle açma zahmetinden kurtarır.

## Arayüz Önizlemesi

| Ana Pencere (Koyu) | Ana Pencere (Açık) |
| :---: | :---: |
| ![Ana Pencere Koyu](images/main-dark.png) | ![Ana Pencere Açık](images/main-light.png) |

| İngilizce Arayüz | Güç ve Temizlik İletişim Kutusu | Sistem Tepsisi Kısayol Menüsü |
| :---: | :---: | :---: |
| ![İngilizce Arayüz](images/main-en.png) | ![Güç İletişim Kutusu](images/power-dialog.png) | ![Sistem Tepsisi Menüsü](images/tray-menu.png) |

## Özellikler

- **Çalışma İzleyici**: Geçerli oturumdaki çalışan işlemleri yazılım adına göre gruplanmış biçimde (genişletilebilir/daraltılabilir), pencere başlığı, PID, CPU yüzdesi, fiziksel bellek kullanımı ve koruma durumu ile birlikte gösterir; sütun başlıklarına tıklayarak bellek, CPU, PID veya duruma göre sıralama yapılabilir. Gerçek zamanlı arama (`Ctrl+F`), durum filtreleme, sol tıkla sürükleyerek çoklu seçim, çift tıklayarak beyaz listeye hızlı ekleme veya çıkarma, sağ tık menüsü (sonlandır, beyaz liste / derin koruma / sistem koruması ekle veya çıkar, işlem bilgisini kopyala, dosya konumunu aç), seçili öğeleri `Delete` ile sonlandırma (sonlandırma sonrasında bildirim çubuğundan hızlıca yeniden başlatarak geri almayı destekler) ve `F5` ile yenileme özelliklerini destekler.
- **Tek Tıkla Temizlik**: Beyaz listede ve sistem koruma listesinde yer almayan tüm yazılımları tek tıkla kapatır. "Önce nazikçe kapat → zaman aşımında zorla sonlandır" (500–4000 ms arasında ayarlanabilir bekleme sınırı) ile "Anında zorla sonlandır" modları arasında geçiş yapılabilir; ayrıca görev çubuğunu yeniden başlatmadan tüm Dosya Gezgini klasör pencerelerini kapatmayı ve temizlik öncesinde önizleme/onay penceresi göstermeyi destekler; temizlik tamamlandığında serbest bırakılan toplam bellek miktarını gösterir.
- **Derin Temizlik**: Yalnızca derin koruma listesindeki yazılımları ve çekirdek sistem koruma işlemlerini açık bırakır (istenirse normal beyaz listeyi kullanacak şekilde değiştirilebilir). Bellek boşaltmak veya bilgisayarı kapatmadan önce kapsamlı temizlik yapmak için idealdir.
- **Sürekli Çalışan Yazılımları Geri Yükleme**: Sürekli çalışan uygulamalar geri yükleme listesine göre etkinleştirilmiş ancak o an çalışmayan araçları sırayla ve sessizce yeniden başlatır; geri yükleme sırasını yukarı/aşağı taşımayı ve kademeli başlatma gecikmesi (0 / 300 / 800 / 1500 ms) ayarlamayı destekler, başlatma başarısız olduğunda ilgili yazılımı ve nedenini açıkça bildirir. Hem normal `.exe` dosyalarını (başlatma parametreleriyle birlikte) hem de UWP uygulamalarını (`shell:AppsFolder\...`) destekler.
- **Temizlik ve Güç İletişim Kutusu**: Seçilen politikaya göre temizlik yaptıktan sonra bilgisayarı kapatma veya yeniden başlatma seçeneklerinin yanı sıra, temizlik yapmadan doğrudan kapatma/yeniden başlatma imkânı da sunar. Kapatma öncesi temizlik modu (Derin Temizlik / Tek Tıkla Temizlik / Yalnızca Klasörleri Kapat / Temizleme), geri sayım tamponu (0 / 3 / 5 / 10 saniye; bu süre içinde istendiğinde iptal edilebilir veya hemen çalıştırılabilir), temizlik sonrası diske yazma bekleme süresi (0 / 450 / 1000 / 2000 ms) ve `/f` zorlama parametresinin eklenip eklenmeyeceği özelleştirilebilir.
- **Beyaz Liste ve Yanlışlıkla Kapatma Koruması**:
  - Beyaz liste, derin koruma listesi ve çekirdek sistem koruması `*` ve `?` joker karakterlerini destekler; tek tek kural etkinleştirme/devre dışı bırakma, `.exe` dosyasına göz atarak içe aktarma, çift tıklayarak düzenleme, toplu silme ve varsayılanlara geri dönme imkânı sunar. Değişiklikler aynı dizindeki `.txt` dosyalarıyla gerçek zamanlı olarak eşitlenir.
  - Mavi ekranı (BSOD) önleyen 11 temel çekirdek işlem (`system`, `idle`, `registry`, `smss`, `csrss`, `wininit`, `winlogon`, `services`, `lsass`, `dwm` ve `cleaner` uygulamasının kendisi) sabit çekirdek kilidiyle korunur ve hiçbir modda sonlandırılmaz.
- **Sistem Tepsisi, Genel Kısayol Tuşları ve Masaüstü Menüsü**: Kapatıldığında sistem tepsisine küçültme, sistem başlangıcında sessizce tepsiye açılma, 5 farklı seçilebilir genel tek tıkla temizlik kısayolu ve Windows masaüstündeki boş alana sağ tıklandığında açılan menüye "Derin Temizlik" kısayolu ekleme özelliklerini destekler.
- **Hafiflik ve Animasyonlar**: Pencere simge durumuna küçültüldüğünde veya sistem tepsisine gizlendiğinde yenileme ve animasyonları otomatik olarak duraklatır ve kullanılmayan belleği geri kazanır; yerleşik koyu ve açık temalar (`Ctrl+T` ile akıcı geçiş, varsayılan olarak sistem temasını izler) ile Basitleştirilmiş Çince / İngilizce iki dilli arayüz içerir (varsayılan olarak sistem dilini izler, ayarlardan değiştirilip `cleaner.ini` dosyasına kaydedilebilir).

### Komut Satırı Parametreleri

| Parametre | İşlev |
| --- | --- |
| `--clean` / `-s` | Arayüz göstermeden tek tıkla temizlik yapar ve tamamlandığında sistem tepsisi bildirimi gösterir |
| `--deepclean` / `--deep` | Arayüz göstermeden derin temizlik yapar |
| `--autostart` / `--tray` | Başlatıldıktan sonra doğrudan sistem tepsisine sessizce yerleşir |
| `--theme Light\|Dark` | Geçici olarak açık veya koyu temayı belirler |
| `--lang zh\|en` | Geçici olarak Çince veya İngilizce arayüzü belirler |

## Derleme

Çalıştırma ve derleme ortamı: Windows 10 / 11 ve sistemde yerleşik olarak bulunan .NET Framework 4.x yeterlidir; Visual Studio kurulumu gerekmez.

```powershell
powershell -ExecutionPolicy Bypass -File src\build.ps1
```

Betik, `C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe` derleyicisini çağırarak depo kök dizininde `cleaner.exe` dosyasını oluşturur. `src\app.ico` simge dosyası eksikse önce otomatik olarak `src\generate_logo.ps1` betiğini çalıştırıp simgeyi üretir.

## Veri Dosyaları

cleaner, yürütülebilir dosyanın bulunduğu dizinde aşağıdaki kişisel yapılandırma dosyalarını okur ve yazar (bu dosyalar `.gitignore` içine eklenmiştir ve depoya gönderilmez):

| Dosya | Kullanım Amacı |
| --- | --- |
| `cleaner.ini` | Yazılım ayarları (tema, dil, kısayol tuşları, temizlik ve kapatma politikaları vb.) |
| `白名单.txt` | Tek tıkla temizlik sırasında korunacak yazılım kuralları |
| `深度保留名单.txt` | Derin temizlik sırasında korunacak yazılım kuralları |
| `系统保护名单.txt` | Özelleştirilebilir sistem koruma kuralları |
| `常驻恢复清单.txt` | Geri yüklenecek sürekli çalışan yazılımların listesi; biçim örneği için bkz. [examples/常驻恢复清单.example.txt](../examples/常驻恢复清单.example.txt) |
| `cleaner-error.log` | Başlatma başarısız olduğunda kaydedilen hata günlüğü |

İlk çalıştırmada liste dosyaları yerleşik varsayılan şablonlara göre otomatik olarak oluşturulur.

> Eski "进程与软件清理管家" sürümünden yükseltme: İlk çalıştırmada eski `清理管家配置.ini` dosyası otomatik olarak `cleaner.ini` olarak kopyalanır (eski dosya korunur); liste dosyaları mevcut adlarını kullanmaya devam ettiğinden ek bir taşıma gerekmez. Yeni sürümde "Başlangıçta otomatik başlat" veya "Masaüstü sağ tık menüsü" seçenekleri değiştirildiğinde eski sürümden kalan kayıt defteri girdileri de otomatik olarak temizlenir.

## Lisans

Copyright (C) 2026 Elvis

Bu proje [GNU General Public License v3.0 (GPL-3.0)](../LICENSE) lisansı altında açık kaynak olarak sunulmaktadır: özgürce kullanabilir, değiştirebilir ve yeniden dağıtabilirsiniz; ancak değiştirilmiş sürümleri yayınlarken tüm kaynak kodunu da aynı şekilde GPL-3.0 altında açık kaynak olarak paylaşmanız gerekir.
