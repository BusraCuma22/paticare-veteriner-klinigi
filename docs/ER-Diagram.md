# PatiCare - Veritabanı ER Diyagramı



PatiCare projesinin veritabanı ilişkileri, Entity Framework Core Fluent API kullanılarak yapılandırılmıştır.



```mermaid

erDiagram

    AspNetUsers ||--o| Veterinerler : "veteriner profili"

    AspNetUsers ||--o{ EvcilHayvanlar : "sahip olur"

    Klinikler ||--o{ KlinikCalismaSaatleri : "calisma saatleri"

    Veterinerler ||--o{ VeterinerCalismaSaatleri : "calisma saatleri"

    Veterinerler ||--o{ VeterinerHizmetler : "hizmet verir"

    Hizmetler ||--o{ VeterinerHizmetler : "atanir"

    EvcilHayvanlar ||--o{ Randevular : "randevu alir"

    Veterinerler ||--o{ Randevular : "randevu yonetir"

    Hizmetler ||--o{ Randevular : "secilir"

    EvcilHayvanlar ||--o{ AsiKayitlari : "asi kayitlari"

    Veterinerler ||--o{ AsiKayitlari : "asi uygular"

    Randevular ||--o| MuayeneKayitlari : "muayene kaydi"

```



## Veritabanı Tasarım Özellikleri



\- Entity Framework Core Code First yaklaşımı.

\- SQLite ilişkisel veritabanı.

\- ASP.NET Core Identity kullanıcı ve rol yönetimi.

\- Bire bir, bire çok ve çoka çok ilişkiler.

\- VeterinerHizmet tablosunda bileşik birincil anahtar.

\- DeleteBehavior.Restrict ile ilişkili verilerin korunması.

\- Benzersiz indeksler ile tekrarlanan çalışma saatlerinin önlenmesi.

\- Randevu sorgularının performansı için indeks kullanımı.



## Not



Diyagramda uygulamanın temel tabloları ve kullanıcı tablosu gösterilmektedir. ASP.NET Core Identity sisteminin diğer yardımcı tabloları diyagrama dahil edilmemiştir.




