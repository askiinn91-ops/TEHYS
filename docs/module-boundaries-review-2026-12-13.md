# Modül ayrımı uygulama raporu — 13 Aralık 2026

Kapsam: WorkspacePresenter yoğunluğunun azaltılması için onaylanan öneriler uygulandı. Dosyalar satır eşiğine göre bölünmedi; veri sahipliği, ekran sorumluluğu, işlem sınırları ve bağımlılıklar esas alındı.

1. **Pencere ve bileşim kökü:** MainWindow kabuk, gezinme ve olay iletimi görevlerini koruyor. WorkspacePresenter, modülleri oluşturuyor, açıkça tanımlanmış yetenekleri ve bildirimleri bağlıyor. Hesaplama, kayıt düzeltme veya dosya yayımlama uygulaması içermiyor. Yaklaşık 10.056 satırlık eski kısmi sınıf yerine 454 satırlık bileşim/olay iletim sınıfı var.
2. **Bağımsız ekran sahipleri:** İhale, yüklenici, hat, hakediş, kayıt listesi, arşiv işlemleri, düzeltme, çıktılar, ana ekran, ayarlar, veri ve bakım için 12 controller ayrıldı. Başlatma, gezinme, seçim, editör sunumu ve giriş davranışları ayrı koordinatörlerde. Controller alanlarında MainWindow, WorkspacePresenter veya başka bir somut controller tutulmuyor.
3. **Dar erişim sözleşmeleri:** Her modül kendi görünüm/veri arayüzünü kullanıyor. Ekranlar arası işlemler türü belirli callback sözleşmeleriyle bağlanıyor. Bakım modülü diğer ekranların metin kutularını okumuyor; açık iş denetimi için ilgili ekranlardan veri alıyor. Hakediş ekranı sözleşme tutarı ve yüklenici KDV kontrolünü sahiplerinden talep ediyor. Gezinme için sol menü düğmeleri taşınmıyor; hedef ekran adı iletiliyor.
4. **Kayıt ve düzeltme:** Listeleme ile arşiv oluşturma/geri yükleme ayrı. Düzeltme önizlemesi WPF kontrolü veya dosya yazımı kullanmayan CorrectionPreviewWorkflow içinde; girdileri değişmez veri kopyaları. Arşiv ve canlı kayıt ayrımı ile geri alma davranışları korundu.
5. **Türü belirli ekran durumu:** PaymentFormData ham para metinlerini hassasiyet kaybı olmadan taşıyor. Seçim ve ekran modelleri değişiklik bildiriyor. Mevcut Türkçe para doğrulama sırası korundu.
6. **Tek seçim politikası:** Firma/ihale/hat eşleştirmesi hesaplama, belge hazırlama ve ekran bağlamında aynı ContractSelectionPolicy üzerinden yapılıyor.
7. **Kayıt sonrası yenileme:** Yöntem adlarını içeren metinler yerine WorkspaceChange/ScreenRegion kullanılıyor. Başarılı kayıt, geri alma ve toplu kayıt bildirimleri ayrı; mevcut yenileme sırası korunuyor. Yeni dinleyici bileşim noktasında eklenebiliyor.
8. **Bakım ve depolama:** Ortak bakım kilidi korunuyor. Bakım dosya konumları ve yeni pencere oluşturma yeteneği dışarıdan verilebiliyor; geri yükleme/dönem geçişi doğrudan somut pencere oluşturmuyor.
9. **Eski belge yardımcıları:** Etkin akıştan erişilmeyen eski tablo üretim alt grafiği kaldırıldı. Kullanılan resmi PDF şablonları ve hesaplama çekirdeğine dokunulmadı.

## Doğrulama

- Başlangıçtaki 708 testin üzerine mimari ve davranış kontrolleri eklendi. Son çalıştırmada 303 çekirdek + 413 WPF = 716 test geçti; hata ve atlanan test yok.
- Korunan 60 XAML/çekirdek/belge dosyası başlangıç SHA256 değerleriyle aynı. Bu karşılaştırma önceki kullanıcı değişikliklerini de başlangıç olarak kabul eder.
- Gerçek WPF kabuğunda 12 ekran yalıtılmış test kopyasında açıldı. App.OnStartup çalıştırılmadı; kullanıcının kayıt alanı kullanılmadı. Test kopyasına yalnız test depolama kökü seçimi için shim uygulandı; üretim çekirdeği değiştirilmedi.
- İlk görsel karşılaştırmada 11 ekran piksel düzeyinde aynı. Canlı Hesap Dökümü farkı yalnız Son güncelleme saati; bu satır maskelendiğinde o ekran da aynı.
- CI arayüz sözleşmesi denetimi geçti.
- Graphify kod haritası model bağlantısı olmadan yenilendi. İlk yenilenen haritada WorkspacePresenter düğümünün komşu kenarları 857’den 113’e indi. Bunların büyük kısmı yöntem/üye tanımlarıdır; bu sayı doğrudan dış bağımlılık sayısı değildir. HTML, 5.000 düğüm üzerindeki haritalarda topluluk görünümü sunar. Belgeler için yeni anlamsal analiz yapılmadı.

## Kalan bilinçli sınırlar

Bu çalışma tam MVVM dönüşümü değildir. Controller’lar WPF görünüm adaptörleriyle çalışmaya devam eder; ortak uygulama durumu dar arayüzler üzerinden paylaşılır. Bileşim kökündeki callback bağlantıları ekranlar arasındaki gerçek ilişkileri görünür kılar, tamamen ortadan kaldırmaz. Hakediş giriş ekranı geniş bir sorumluluğa sahip olduğundan bazı dosyalar uzundur; yalnız satır sayısını azaltmak için parçalanmadı. Sonraki ayrımlar yeni davranış ihtiyacı ve test edilebilirlik üzerinden değerlendirilmelidir.

Mevcut veri şeması, hesaplama beklentileri, arayüz yerleşimi ve PDF kalıpları korunmuştur. Bu çalışma kapsamında commit, push veya sürüm yayımlama yapılmadı.
