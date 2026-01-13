# Yüz Tanıma ile Yoklama Sistemi

Bu proje, C# Windows Forms ve OpenCV kütüphaneleri kullanılarak geliştirilmiş bir yüz tanıma tabanlı öğrenci yoklama sistemidir.

## Özellikler

*   **Yüz Tanıma:** Web kamerası üzerinden öğrencilerin yüzlerini algılar ve tanımlar.
*   **Otomatik Yoklama:** Tanımlanan öğrencilerin yoklamasını otomatik olarak veritabanına kaydeder.
*   **Eğitim Modülü:** Sisteme yeni öğrencilerin yüzlerini tanıtmak için bir eğitim arayüzü sunar.
*   **Veritabanı Entegrasyonu:** Öğrenci bilgileri ve yoklama kayıtları SQL Server veritabanında saklanır.

## Teknolojiler

*   **Dil:** C#
*   **Platform:** Windows Forms (.NET Framework)
*   **Görüntü İşleme:** Emgu CV / OpenCV (v2.4.10 DLL dosyaları dahil edilmiştir)
*   **Veritabanı:** Microsoft SQL Server

## Kurulum ve Kullanım

1.  Projeyi Visual Studio ile açın (`.sln` dosyası).
2.  Veritabanı bağlantı ayarlarını `App.config` dosyasından kendi yerel SQL Server örneğinize göre düzenleyin.
    *   Varsayılan bağlantı dizesi: `Data Source=localhost;Initial Catalog=OgrenciYoklama;Integrated Security=True`
3.  Projeyi derleyin ve çalıştırın.
4.  Gerekli DLL dosyalarının (`opencv_*.dll`) çalıştırılabilir dosyanın olduğu dizinde (`bin/Debug` veya `bin/Release`) bulunduğundan emin olun.

## Lisans

Bu proje MIT Lisansı altında lisanslanmıştır. Detaylar için `LICENSE` dosyasına bakabilirsiniz.
