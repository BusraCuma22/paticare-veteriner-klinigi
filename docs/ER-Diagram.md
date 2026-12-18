\# PatiCare - Veritabanı ER Diyagramı



PatiCare projesinin veritabanı ilişkileri, Entity Framework Core Fluent API kullanılarak yapılandırılmıştır.



```mermaid

erDiagram

&#x20;   AspNetUsers ||--o| Veterinerler : "veteriner profili"

&#x20;   AspNetUsers ||--o{ EvcilHayvanlar : "sahip olur"

&#x20;   Klinikler ||--o{ KlinikCalismaSaatleri : "calisma saatleri"

&#x20;   Veterinerler ||--o{ VeterinerCalismaSaatleri : "calisma saatleri"

&#x20;   Veterinerler ||--o{ VeterinerHizmetler : "hizmet verir"

&#x20;   Hizmetler ||--o{ VeterinerHizmetler : "atanir"

&#x20;   EvcilHayvanlar ||--o{ Randevular : "randevu alir"

&#x20;   Veterinerler ||--o{ Randevular : "randevu yonetir"

&#x20;   Hizmetler ||--o{ Randevular : "secilir"

&#x20;   EvcilHayvanlar ||--o{ AsiKayitlari : "asi kayitlari"

&#x20;   Veterinerler ||--o{ AsiKayitlari : "asi uygular"

&#x20;   Randevular ||--o| MuayeneKayitlari : "muayene kaydi"

```



\## Veritabanı Tasarım Özellikleri



\- Entity Framework Core Code First yaklaşımı.

\- SQLite ilişkisel veritabanı.

\- ASP.NET Core Identity kullanıcı ve rol yönetimi.

\- Bire bir, bire çok ve çoka çok ilişkiler.

\- VeterinerHizmet tablosunda bileşik birincil anahtar.

\- DeleteBehavior.Restrict ile ilişkili verilerin korunması.

\- Benzersiz indeksler ile tekrarlanan çalışma saatlerinin önlenmesi.

\- Randevu sorgularının performansı için indeks kullanımı.



\## Not



Diyagramda uygulamanın temel tabloları ve kullanıcı tablosu gösterilmektedir. ASP.NET Core Identity sisteminin diğer yardımcı tabloları diyagrama dahil edilmemiştir.



