# Kurumsal Mimari ve Veritabanı Yönetimi Başlangıç Projesi

Bu proje, C# ve .NET ekosistemi kullanılarak geliştirilmiş, "Enterprise" (Kurumsal) yazılım geliştirme standartlarına uygun bir backend simülasyonudur. Projenin temel amacı; Nesne Yönelimli Programlama (OOP), Veritabanı Yönetimi (ORM) ve İş Mantığı (Business Logic) katmanlarını temiz kod prensipleriyle uygulamaktır.

Proje Hakkında
Bu konsol uygulaması, bir E-Ticaret veya CRM sisteminin temel veri yönetim katmanını simüle eder. Veriler geçici hafızada değil, Microsoft SQL Server üzerinde kalıcı olarak tutulur. Proje, ham SQL sorguları yazmak yerine, modern bir yaklaşım olan Entity Framework Core (Code-First) metodolojisini kullanır.


1. Code-First Veritabanı Yaklaşımı
Veritabanı tabloları manuel olarak SQL tarafında değil, C# sınıfları (Entity) üzerinden modellenmiştir.

Migration yapısı kullanılarak veritabanı şeması kod üzerinden yönetilmiş ve versiyonlanmıştır.

2. Veri Doğrulama ve İş Mantığı (Business Logic)
Mükerrer Kayıt Kontrolü: TCKN (T.C. Kimlik Numarası) baz alınarak, aynı kişinin sisteme birden fazla kez kaydedilmesi veritabanı sorgusu seviyesinde engellenmiştir.

Data Integrity: Veritabanı sütunları için [Required], [MaxLength], [Key] gibi nitelikler (Attributes) kullanılarak veri bütünlüğü sağlanmıştır.

3. Yüksek Performanslı Veri İşleme
Bulk Check (Toplu Kontrol): Döngü içinde tek tek veritabanı sorgusu atmak (N+1 problemi) yerine, Contains metodu kullanılarak gelen liste tek bir sorgu ile veritabanında kontrol edilmiştir.

LINQ (Language Integrated Query): Veri filtreleme ve manipülasyon işlemleri LINQ sorguları ile gerçekleştirilmiştir.

4. Nesne Yönelimli Programlama (OOP)
Interface (Arayüz) Kullanımı: Bağımlılığı azaltmak (Decoupling) amacıyla kayıt işlemleri IKaydedici arayüzü üzerinden soyutlanmıştır.

Dependency Injection: Sınıflar birbirine doğrudan new anahtar kelimesi ile bağlanmak yerine, Constructor (Yapıcı Metot) üzerinden enjekte edilmiştir.
