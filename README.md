# Potion Please!

Unity 6 ile geliştirilen, karanlık fantastik atmosfere sahip 2D simya dükkânı simülasyonu. Oyuncu bir müşterinin siparişini alır, tarif kitabını inceler, malzemeleri toplar, iksir hazırlar ve müşteriye teslim eder.

Bu proje bir yazılım dersi kapsamında veri yapılarının oyun mekaniklerine uygulanmasını göstermek amacıyla hazırlanmıştır.

## Oyun döngüsü

1. Karşılama odasında müşterinin siparişini al.
2. Tarif kitabını incele.
3. Malzeme odasından malzemeleri topla.
4. Havan ve kazandaki işlemleri tarifte belirtilen sıraya göre yap.
5. İksiri şişele ve müşteriye teslim et.

Başarılı teslimatlar 10 altın kazandırır; yanlış iksirde müşteri ödeme yapmaz. Normal müşteriler döngüsel sırayla gelir. Her dört normal siparişten sonra acil müşteriler önceliklerine göre seçilir.

## Veri yapıları ve kullanım gerekçeleri

| Veri yapısı | Sınıf | Kullanım | Gerekçe |
|---|---|---|---|
| Array (dizi) | `EnvanterYoneticisi`, `OdaYoneticisi` | Altı envanter kutucuğu ve üç oda | Sabit kapasiteli ve indeksle erişilebilen elemanlar |
| Array Stack (dizi tabanlı yığın) | `DiziYigini<T>` | Kazan ve havandaki malzemeler | Son eklenen malzemenin ilk geri alınması (LIFO) |
| Circular Queue (dairesel kuyruk) | `DaireselKuyruk<T>` | Normal müşterilerin sıralanması | İlk gelen müşterinin önce servis edilmesi (FIFO); diziyi kaydırmadan dolaşma |
| Doubly Linked List (çift bağlı liste) | `CiftBagliTarifListesi`, `TarifDugumu` | Tarif kitabının sayfaları | Önceki ve sonraki sayfalara doğrudan referansla geçiş |
| Singly Linked List (tek bağlı liste) | `IksirAdimlari` | Beklenen ve yapılan iksir işlemlerinin sırası | Sadece ileri yönde adımları izleme ve iki işlem dizisini karşılaştırma |
| Priority Queue / Min-Heap (öncelik kuyruğu) | `OncelikKuyrugu<T>` | Acil müşterilerin seçimi | En küçük öncelik sayısına sahip müşteriyi önce seçme; eşit öncelikte geliş sırasını koruma |

Temel koleksiyonlar hazır C# koleksiyonları yerine diziler ve düğüm bağlantıları kullanılarak yazılmıştır. Normal müşterilerin döngüsünde dairesel kuyruk, acil müşteriler için ise ayrı bir minimum yığın bulunur.

## Big-O karmaşıklık analizi

Big-O, işlem maliyetinin eleman sayısıyla nasıl büyüdüğünü ifade eder. Burada **n**, ilgili koleksiyondaki eleman sayısını gösterir. **Amortize**, arada bir pahalı kapasite büyütme işlemi gerçekleşse de uzun işlem dizisi boyunca işlem başına düşen maliyeti ifade eder. Tablodaki alan karmaşıklığı koleksiyonun tuttuğu toplam saklama alanını gösterir.

### Dizi tabanlı yığın — DiziYigini

| İşlem | Zaman karmaşıklığı | Gerekçe |
|---|---|---|
| `Ekle` | Amortize O(1), en kötü O(n) | Boş yer varsa dizinin sonuna yazar; dizi dolduğunda kapasite iki katına çıkar ve elemanlar kopyalanır. |
| `Cikar` | O(1) | Son elemana doğrudan ulaşır, boşalan yeri temizler. |
| `SonElemaniGetir` | O(1) | Son indekse doğrudan erişir. |
| `ElemaniGetir` | O(1) | Verilen indekse doğrudan erişir. |
| `Temizle` | O(n) | Tutulan eleman referanslarını tek tek temizler. |

Alan karmaşıklığı: O(kapasite); kapasite büyütme sırasında geçici yeni dizi oluşturulur. Yeniden küçültme uygulanmadığından ayrılan kapasite geçmişteki en yüksek eleman sayısına bağlıdır.

### Dairesel kuyruk — DaireselKuyruk

| İşlem | Zaman karmaşıklığı | Gerekçe |
|---|---|---|
| `Ekle` | Amortize O(1), en kötü O(n) | Son indekse yazar ve mod operatörüyle dolaşır; gerektiğinde diziyi büyütür. |
| `Cikar` | O(1) | Baş indeksteki elemanı çıkarır ve indeksi ilerletir. |
| `IlkElemaniGetir` | O(1) | Baş indeksteki elemanı silmeden döndürür. |
| Kapasite büyütme | O(n) | Elemanları mantıksal FIFO sırasına göre yeni diziye kopyalar. |

Alan karmaşıklığı: O(kapasite); dizi iki katına çıkarılır ve otomatik küçültülmez. Dairesel indeksler sayesinde her çıkarmada elemanları kaydırmak gerekmez.

### Çift bağlı liste — CiftBagliTarifListesi

| İşlem | Zaman karmaşıklığı | Gerekçe |
|---|---|---|
| `Ekle` | O(1) | Son düğüm referansı saklandığından listenin tamamı dolaşılmaz. |
| İlk veya son tarife erişim | O(1) | İlk ve son düğümlere doğrudan referans bulunur. |
| `SonrakiTarif` / `OncekiTarif` | O(1) | Komşu düğümün referansına geçilir; UI metninin yenilenme maliyeti ayrıca değerlendirilir. |
| Tarifleri baştan sona dolaşma | O(n) | Her düğüm bir kez ziyaret edilir. |

Alan karmaşıklığı: O(n) düğüm; tariflerin malzeme ve işlem verileri ayrıca yer kaplar. Her düğüm hem önceki hem sonraki düğümü tutar.

### Tek bağlı işlem listesi — IksirAdimlari

| İşlem | Zaman karmaşıklığı | Gerekçe |
|---|---|---|
| Düğüm oluşturma | O(1) | İşlem adı ve sonraki referansı tutulur. |
| Son düğüm biliniyorken işlem ekleme | O(1) | Kuyruk ucu referansı yeni düğüme bağlanır. |
| n adımlı liste oluşturma | O(n) | Her işlem için bir düğüm oluşturulur. |
| Adımları karşılaştırma | O(min(a,b)), en fazla | Beklenen a ve yapılan b uzunluklu listeleri aynı anda ilerletir; uyumsuzlukta erken durur. |

Alan karmaşıklığı: O(n). Her işlem için bir düğüm saklanır. Önceki düğüme dönüş gerekmediği için çift yönlü bağlantıya ihtiyaç yoktur.

### Minimum yığın — OncelikKuyrugu

| İşlem | Zaman karmaşıklığı | Gerekçe |
|---|---|---|
| `Ekle` | Amortize O(log n), en kötü O(n) | Yeni düğümü yukarı taşır; kapasite dolduğunda dizinin kopyalanması O(n) maliyet getirir. |
| `Cikar` | O(log n) | Kökü çıkarır ve yeni kökü aşağı taşıyarak minimum yığın özelliğini korur. |
| `IlkElemaniGetir` | O(1) | En öncelikli eleman dizinin sıfırıncı indeksindedir. |
| Kapasite büyütme | O(n) | Mevcut düğümleri yeni diziye kopyalar. |

Alan karmaşıklığı: O(kapasite); dizi iki katına çıkarılır ve otomatik küçültülmez. Eşit öncelikte her düğümün ekleme sıra numarası karşılaştırılır; böylece FIFO düzeni korunur.

### Envanter ve tarif doğrulama

| İşlem | Zaman karmaşıklığı |
|---|---|
| Envanterde indekse doğrudan erişim | O(1) |
| İlk boş kutucuğu arama | Genel n kutucuk için O(n); bu projede altı sabit kutucuk olduğundan sınır sabittir. |
| Envanterden çıkarma ve UI yenileme | O(n); altı sabit kutucuk için pratikte O(1). |
| Kazandaki malzeme eşleştirmesi | O(m²) en kötü durumda; m malzeme için iç içe arama ve O(m) ek eşleşme dizisi. |
| Tarifleri tek tek dolaşarak iksir bulma | En kötü O(r × (m² + a)); r tarif sayısı, m tarif başına en fazla malzeme sayısı, a karşılaştırılan işlemlerin en fazla sayısı. Sonuç bulunduğunda arama durur. |

## Testler

Unity Test Runner üzerinden testler çalıştırılabilir:

- **EditMode:** 35 veri yapısı testi (boş koleksiyon, kapasite büyütme, dairesel indeks geçişi, LIFO/FIFO, düğüm bağlantıları, eşit öncelik ve sınır durumları).
- **BannedApiTests:** 3 kaynak kodu denetim testi. `Assets/Script` altında yasaklı hazır koleksiyon ve sıralama çağrı kalıpları aranır. Bu bir kaynak düzeyi taramasıdır, tam kapsamlı bir C# derleyici analizi değildir.
- **PlayMode:** 11 oyun mekaniği testi. Oda geçişleri, envanter, fiziksel bırakma alanı, kazan, havan, iksir üretimi, ateş ve müşteri tepkileri geçici test nesneleriyle denetlenir.

Toplam **49 test** tanımlıdır. Testleri çalıştırmak için Unity'de Test Runner penceresinden ilgili sekmede Run All seçilir.

## Performans ölçümü

Unity Profiler ile Editor Play Mode içinde örnek oynanış kaydedilmiştir:

| Ölçüm | Sonuç |
|---|---:|
| Kaydedilen son kare numarası | 17.168 |
| İncelenen kare aralığı | 15.169–17.168 |
| CPU hedefini aşan kareler | %2 |
| GPU hedefini aşan kareler | %0 (gösterilen yuvarlanmış değer) |
| Scripts kategorisi | 0,058 ms |
| Seçilen örnek karede CPU Active Time | 2,544 ms |
| Seçilen örnek karede GPU Time | 2,264 ms |
| Seçilen örnek karede GC Alloc | 80 B |
| Seçilen örnek karede GC Collect | 0,000 ms |

Hedef 60 FPS için kare süresi bütçesi yaklaşık 16,67 ms'dir. Bu ölçümler Editor ortamından alınmıştır ve tüm oyun süresinde veya bağımsız build'de sıfır bellek tahsisi olduğunu kanıtlamaz. Veri yapılarının kapasite büyümesi ve kullanıcı eylemleri sırasında gerekli tahsislerle her karede yapılan tahsisler ayrı değerlendirilmelidir.

## Tasarım kapsamı

Sabit üç oda arasında doğrudan navigasyon kullanıldığı için harita üzerinde yol bulma algoritması kullanılmaz. Oyunda zaman geri sarma mekaniği yoktur. Son eklenen malzemeyi geri alma davranışı yığın üzerinden gerçekleştirilir; genel amaçlı Command/Redo sistemi değildir. Altı sabit envanter kutucuğu ve dört tarif için otomatik sıralama bir oynanış gereksinimi değildir.

## Çalıştırma

1. Projeyi Unity Hub ile açın (projenin `ProjectSettings/ProjectVersion.txt` dosyasında belirtilen Unity sürümünü kullanın).
2. Projenin oyun sahnesini açın.
3. Unity Editor'da Play düğmesine basın.
