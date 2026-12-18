# \# PatiCare – Veteriner Kliniği Randevu ve Hasta Takip Sistemi

# 

# PatiCare, veteriner kliniklerinin randevu, evcil hayvan, aşı, muayene, hizmet ve çalışma saatleri süreçlerini dijital ortamda yönetmek amacıyla geliştirilmiş bir web uygulamasıdır.

# 

# Proje, Web Programlama dersi kapsamında bireysel olarak geliştirilmiştir.

# 

# \## 1. Öğrenci Bilgileri

# 

# | Bilgi | Açıklama |

# |---|---|

# | Ad Soyad | Büşra Cuma |

# | Öğrenci Numarası | b221210552 |

# | Grup | 1A |

# | Bölüm | Bilgisayar Mühendisliği |

# | Ders | Web Programlama |

# | Proje Türü | Bireysel |

# | GitHub | \[BusraCuma22](https://github.com/BusraCuma22) |

# | Proje Deposu | \[PatiCare](https://github.com/BusraCuma22/paticare-veteriner-klinigi) |

# 

# \## 2. Projenin Amacı

# 

# PatiCare, veteriner kliniklerinde gerçekleştirilen işlemleri merkezi bir sistem üzerinden yönetmeyi amaçlamaktadır.

# 

# \- Randevu süreçlerinin dijitalleştirilmesi.

# \- Randevu çakışmalarının önlenmesi.

# \- Evcil hayvan sağlık bilgilerinin düzenli olarak saklanması.

# \- Aşı ve muayene kayıtlarının takip edilmesi.

# \- Veterinerlerin hizmet ve çalışma saatlerinin yönetilmesi.

# \- REST API ve MCP aracılığıyla sistem işlevlerine erişim sağlanması.

# 

# \## 3. Kullanılan Teknolojiler

# 

# | Teknoloji | Kullanım Amacı |

# |---|---|

# | ASP.NET Core MVC | Web uygulaması geliştirme |

# | .NET 10 LTS | Uygulama platformu |

# | C# | Backend programlama |

# | Entity Framework Core | Veritabanı işlemleri |

# | SQLite | İlişkisel veritabanı |

# | Code First | Veritabanı modelleme |

# | EF Core Migrations | Veritabanı şema yönetimi |

# | ASP.NET Core Identity | Kimlik doğrulama ve yetkilendirme |

# | LINQ | Veri sorgulama ve filtreleme |

# | Razor Views | Dinamik kullanıcı arayüzleri |

# | Bootstrap 5 | Responsive arayüz tasarımı |

# | HTML5 / CSS3 | Sayfa yapısı ve tasarım |

# | JavaScript / jQuery | İstemci tarafı işlemleri |

# | REST API | HTTP tabanlı veri erişimi |

# | JSON | Veri aktarımı |

# | ModelContextProtocol.AspNetCore | MCP sunucu entegrasyonu |

# | Git / GitHub | Sürüm kontrolü |

# 

# \## 4. Kullanıcı Rolleri

# 

# \### Admin

# 

# \- Yönetim paneline erişim.

# \- Klinik bilgilerinin yönetimi.

# \- Klinik çalışma saatlerinin düzenlenmesi.

# \- Hizmet ekleme, listeleme, güncelleme ve silme.

# \- Veteriner hesaplarının yönetimi.

# \- Veterinerlere hizmet atanması.

# \- Veteriner çalışma saatlerinin düzenlenmesi.

# \- Randevu, aşı ve muayene kayıtlarının yönetimi.

# 

# \### Veteriner

# 

# \- Kendisine ait randevuların görüntülenmesi.

# \- Randevu onaylama ve reddetme.

# \- Uygun durumdaki randevuların tamamlanması.

# \- Yetkisi kapsamındaki aşı kayıtlarının yönetimi.

# \- Tamamlanan randevular için muayene kaydı oluşturulması.

# 

# \### Üye

# 

# \- Hesap oluşturma ve giriş yapma.

# \- Kendi evcil hayvanlarını yönetme.

# \- Evcil hayvan fotoğrafı yükleme.

# \- Hizmet ve veteriner seçme.

# \- Uygun randevu saatlerini görüntüleme.

# \- Randevu oluşturma ve iptal etme.

# \- Kendi hayvanlarının aşı ve muayene kayıtlarını görüntüleme.

# 

# \## 5. Sistem Modülleri

# 

# \### Klinik Yönetimi

# 

# Klinik adı, adresi, telefon numarası, e-posta adresi ve haftalık çalışma saatleri yönetilmektedir.

# 

# \### Hizmet Yönetimi

# 

# Hizmet adı, süresi, ücreti ve aktiflik durumu yönetilmektedir.

# 

# \### Veteriner Yönetimi

# 

# Veterinerlerin kullanıcı hesapları, uzmanlık alanları, deneyim bilgileri, sundukları hizmetler ve çalışma saatleri yönetilmektedir.

# 

# \### Evcil Hayvan Yönetimi

# 

# Hayvan adı, türü, ırkı, doğum tarihi, kilosu ve isteğe bağlı fotoğrafı kaydedilmektedir.

# 

# Her üye yalnızca kendisine ait hayvanlar üzerinde işlem yapabilmektedir.

# 

# \### Randevu Yönetimi

# 

# Randevu oluşturulurken aşağıdaki kontroller uygulanmaktadır:

# 

# \- Hayvanın ilgili üyeye ait olması.

# \- Hizmetin ve veterinerin aktif olması.

# \- Veterinerin seçilen hizmeti sunması.

# \- Klinik ve veteriner çalışma saatlerinin uygun olması.

# \- Randevu tarihinin ve saatinin geçmişte olmaması.

# \- Hizmet süresinin çalışma saatleri içerisinde kalması.

# \- Veteriner ve evcil hayvan için randevu çakışmasının bulunmaması.

# 

# Randevu süresi ve ücreti sunucu tarafında belirlenmektedir.

# 

# Randevu durumları:

# 

# \- Onay Bekliyor

# \- Onaylandı

# \- Reddedildi

# \- Tamamlandı

# \- İptal Edildi

# 

# \### Aşı Takip Sistemi

# 

# Evcil hayvanların aşı adı, aşı tarihi, sonraki doz tarihi ve ilgili notları kaydedilmektedir.

# 

# \### Muayene Takip Sistemi

# 

# Tamamlanan randevular için teşhis, tedavi, muayene notları ve öneriler kaydedilmektedir.

# 

# \## 6. Yazılım Mimarisi

# 

# Proje MVC ve Service Layer yaklaşımı kullanılarak geliştirilmiştir.

# 

# ```mermaid

# flowchart TD

# &#x20;   A\["Web Arayüzü / Razor Views"] --> B\["MVC Controllers"]

# &#x20;   C\["REST API İstemcisi"] --> D\["API Controllers"]

# &#x20;   E\["MCP İstemcisi"] --> F\["MCP Tools"]

# &#x20;   B --> G\["Service Layer"]

# &#x20;   D --> G

# &#x20;   F --> G

# &#x20;   G --> H\["Entity Framework Core"]

# &#x20;   H --> I\[("SQLite")]

# ```

# 

# MVC, REST API ve MCP işlemlerinde ortak iş kurallarının kullanılması amacıyla servis katmanı oluşturulmuştur.

# 

# \### Proje Klasör Yapısı

# 

# ```text

# paticare-veteriner-klinigi/

# ├── PatiCare/

# │   ├── Areas/

# │   ├── Controllers/

# │   ├── Data/

# │   │   └── Migrations/

# │   ├── Models/

# │   ├── Services/

# │   ├── Views/

# │   ├── wwwroot/

# │   ├── Program.cs

# │   └── PatiCare.csproj

# ├── docs/

# │   ├── screenshots/

# │   └── ER-Diagram.md

# ├── global.json

# ├── .gitignore

# └── README.md

# ```

# 

# \## 7. Veritabanı Tasarımı

# 

# Veritabanı Entity Framework Core Code First yaklaşımıyla oluşturulmuştur.

# 

# \### ER Diyagramı

# 

# ```mermaid

# erDiagram

# &#x20;   AspNetUsers ||--o| Veterinerler : "veteriner profili"

# &#x20;   AspNetUsers ||--o{ EvcilHayvanlar : "sahip olur"

# &#x20;   Klinikler ||--o{ KlinikCalismaSaatleri : "calisma saatleri"

# &#x20;   Veterinerler ||--o{ VeterinerCalismaSaatleri : "calisma saatleri"

# &#x20;   Veterinerler ||--o{ VeterinerHizmetler : "hizmet verir"

# &#x20;   Hizmetler ||--o{ VeterinerHizmetler : "atanir"

# &#x20;   EvcilHayvanlar ||--o{ Randevular : "randevu alir"

# &#x20;   Veterinerler ||--o{ Randevular : "randevu yonetir"

# &#x20;   Hizmetler ||--o{ Randevular : "secilir"

# &#x20;   EvcilHayvanlar ||--o{ AsiKayitlari : "asi kayitlari"

# &#x20;   Veterinerler ||--o{ AsiKayitlari : "asi uygular"

# &#x20;   Randevular ||--o| MuayeneKayitlari : "muayene kaydi"

# ```

# 

# \[Ayrıntılı ER Diyagramı](docs/ER-Diagram.md)

# 

# Veritabanında bire bir, bire çok ve çoka çok ilişkiler bulunmaktadır.

# 

# VeterinerHizmet tablosunda bileşik birincil anahtar kullanılmaktadır.

# 

# İlişkili verilerin yanlışlıkla silinmesini önlemek için DeleteBehavior.Restrict uygulanmıştır.

# 

# Tekrarlanan çalışma saatlerinin önlenmesi ve randevu sorgularının hızlandırılması amacıyla indeksler oluşturulmuştur.

# 

# \## 8. Güvenlik ve Yetkilendirme

# 

# \- ASP.NET Core Identity ile kullanıcı yönetimi.

# \- Rol tabanlı yetkilendirme.

# \- Authentication ve Authorization mekanizmaları.

# \- Sunucu tarafında sahiplik kontrolü.

# \- IDOR riskine karşı kaynak erişim kontrolleri.

# \- Anti-forgery token ile CSRF koruması.

# \- İstemci ve sunucu tarafı veri doğrulama.

# \- Fotoğraf dosyalarında tür, boyut ve dosya imzası kontrolü.

# \- Fotoğrafların korumalı dizinde saklanması.

# \- Parolaların hash yöntemiyle saklanması.

# \- Hassas yapılandırma bilgilerinin User Secrets ile yönetilmesi.

# \- HTTPS kullanımı.

# 

# Yerel veritabanı, yüklenen fotoğraflar ve gizli yapılandırma bilgileri GitHub deposuna dahil edilmemektedir.

# 

# \## 9. REST API

# 

# REST API, uygulamanın belirli işlevlerine HTTP istekleri üzerinden erişim sağlamaktadır.

# 

# API işlemlerinde DTO, LINQ, servis katmanı, veri doğrulama ve HTTP durum kodları kullanılmaktadır.

# 

# \### API Endpoint Listesi

# 

# | HTTP Method | Endpoint | Açıklama |

# |---|---|---|

# | GET | /api/hizmetler | Hizmetleri listeler |

# | GET | /api/hizmetler/{id} | Hizmet detayını getirir |

# | GET | /api/veterinerler | Veterinerleri listeler |

# | GET | /api/randevular | Yetkili randevuları listeler |

# | GET | /api/randevular/{id} | Randevu detayını getirir |

# | GET | /api/randevular/uygun-saatler | Uygun saatleri getirir |

# | POST | /api/randevular | Yeni randevu oluşturur |

# | PUT | /api/randevular/{id} | Randevu güncelleme işlemi |

# | DELETE | /api/randevular/{id} | Randevu iptal işlemi |

# | GET | /api/asikayitlari | Yetkili aşı kayıtlarını listeler |

# | GET | /api/guvenlik/token | Anti-forgery token oluşturur |

# 

# \### GET İstek Örneği

# 

# ```http

# GET /api/randevular

# ```

# 

# Başarılı istekte HTTP 200 OK durum kodu ve kullanıcının yetkisi kapsamındaki randevu verileri JSON formatında döndürülür.

# 

# !\[REST API GET](docs/screenshots/16-rest-api-get.png)

# 

# \### POST İstek Örneği

# 

# ```http

# POST /api/randevular

# Content-Type: application/json

# X-CSRF-TOKEN: <token>

# ```

# 

# ```json

# {

# &#x20; "evcilHayvanId": 1,

# &#x20; "hizmetId": 1,

# &#x20; "veterinerId": 3,

# &#x20; "tarih": "2026-12-22",

# &#x20; "saat": "10:00:00",

# &#x20; "notlar": "REST API Documentation Test"

# }

# ```

# 

# Örnek başarılı yanıt:

# 

# ```json

# {

# &#x20; "id": 8,

# &#x20; "baslangicZamani": "2026-12-22T10:00:00",

# &#x20; "bitisZamani": "2026-12-22T10:45:00",

# &#x20; "ucret": 600,

# &#x20; "durum": "OnayBekliyor"

# }

# ```

# 

# HTTP Status: 201 Created

# 

# Örnekteki kimlik numaraları, tarih, ücret ve saat bilgileri test verilerine bağlı olarak değişebilir.

# 

# !\[REST API POST](docs/screenshots/17-rest-api-post.png)

# 

# \### Randevu Çakışma Kontrolü

# 

# Aynı zaman aralığında çakışan randevu oluşturulması engellenmektedir.

# 

# Örnek hata mesajı:

# 

# ```text

# HTTP Status: 400

# Seçilen randevu saati uygun değildir.

# ```

# 

# !\[Randevu Çakışma Testi](docs/screenshots/18-rest-api-conflict.png)

# 

# \### HTTP Durum Kodları

# 

# | Kod | Açıklama |

# |---|---|

# | 200 | Başarılı istek |

# | 201 | Yeni kayıt oluşturuldu |

# | 400 | Geçersiz istek veya iş kuralı ihlali |

# | 401 | Kimlik doğrulama gerekli |

# | 403 | Erişim yetkisi bulunmuyor |

# | 404 | İlgili kaynak bulunamadı |

# | 409 | Veritabanı işlemi çakışması |

# 

# \## 10. Model Context Protocol (MCP)

# 

# Projede ModelContextProtocol.AspNetCore kullanılarak MCP sunucusu oluşturulmuştur.

# 

# MCP araçları, uygulamanın servis katmanı üzerinden veri okuma ve yazma işlemleri gerçekleştirmektedir.

# 

# \### MCP Endpoint

# 

# ```text

# https://localhost:7162/mcp

# ```

# 

# \### MCP Araçları

# 

# | Araç | İşlem Türü | Açıklama |

# |---|---|---|

# | uygun\_saatler | Read | Veteriner ve hizmet için uygun randevu saatlerini getirir |

# | asi\_takvimi | Read | Üyenin kendi hayvanına ait aşı kayıtlarını getirir |

# | randevu\_olustur | Write | İş kurallarını kontrol ederek yeni randevu oluşturur |

# 

# \### MCP Güvenliği

# 

# \- Kimlik doğrulama zorunludur.

# \- Üye rolü kontrol edilmektedir.

# \- Kullanıcı kimliği oturum üzerinden belirlenmektedir.

# \- Evcil hayvan sahipliği kontrol edilmektedir.

# \- POST isteklerinde anti-forgery token doğrulanmaktadır.

# \- Origin kontrolü uygulanmaktadır.

# \- Randevu oluşturma işlemleri ortak servis katmanından yürütülmektedir.

# 

# \### MCP Test İstemcisi

# 

# MCP araçlarının test edilmesi amacıyla tarayıcı tabanlı bir test istemcisi geliştirilmiştir.

# 

# ```text

# https://localhost:7162/mcp-test.html

# ```

# 

# Test istemcisi yerel geliştirme ortamında kullanılmaktadır. Üye hesabıyla giriş yapılması gerekmektedir.

# 

# İstemcideki örnek hayvan, hizmet ve veteriner kimlikleri mevcut test verilerine göre düzenlenmelidir.

# 

# \### MCP Bağlantısı

# 

# !\[MCP Bağlantısı](docs/screenshots/19-mcp-connection.png)

# 

# \### MCP Araç Listesi

# 

# !\[MCP Tools](docs/screenshots/20-mcp-tools.png)

# 

# \### Uygun Saatler

# 

# !\[MCP Uygun Saatler](docs/screenshots/21-mcp-available-times.png)

# 

# \### Aşı Takvimi

# 

# !\[MCP Aşı Takvimi](docs/screenshots/22-mcp-vaccination-calendar.png)

# 

# \### Randevu Oluşturma

# 

# !\[MCP Randevu Oluşturma](docs/screenshots/23-mcp-create-appointment.png)

# 

# \## 11. Uygulama Ekran Görüntüleri

# 

# \### Ana Sayfa

# 

# !\[Ana Sayfa](docs/screenshots/01-homepage.png)

# 

# \### Giriş Yap

# 

# !\[Giriş Yap](docs/screenshots/02-login.png)

# 

# \### Kayıt Ol

# 

# !\[Kayıt Ol](docs/screenshots/03-register.png)

# 

# \### Yönetim Paneli

# 

# !\[Yönetim Paneli](docs/screenshots/04-admin-dashboard.png)

# 

# \### Klinik Yönetimi

# 

# !\[Klinik Yönetimi](docs/screenshots/05-clinic-management.png)

# 

# \### Klinik Çalışma Saatleri

# 

# !\[Klinik Çalışma Saatleri](docs/screenshots/06-clinic-working-hours.png)

# 

# \### Hizmet Yönetimi

# 

# !\[Hizmet Yönetimi](docs/screenshots/07-service-management.png)

# 

# \### Veteriner Yönetimi

# 

# !\[Veteriner Yönetimi](docs/screenshots/08-veterinarian-management.png)

# 

# \### Veteriner Hizmetleri

# 

# !\[Veteriner Hizmetleri](docs/screenshots/09-veterinarian-services.png)

# 

# \### Veteriner Çalışma Saatleri

# 

# !\[Veteriner Çalışma Saatleri](docs/screenshots/10-veterinarian-working-hours.png)

# 

# \### Evcil Hayvan Yönetimi

# 

# !\[Evcil Hayvan Yönetimi](docs/screenshots/11-pet-management.png)

# 

# \### Randevu Oluşturma

# 

# !\[Randevu Oluşturma](docs/screenshots/12-appointment-create.png)

# 

# \### Randevu Yönetimi

# 

# !\[Randevu Yönetimi](docs/screenshots/13-appointment-management.png)

# 

# \### Aşı Kayıtları

# 

# !\[Aşı Kayıtları](docs/screenshots/14-vaccination-records.png)

# 

# \### Muayene Kayıtları

# 

# !\[Muayene Kayıtları](docs/screenshots/15-examination-records.png)

# 

# \## 12. Kurulum ve Çalıştırma

# 

# \### Gereksinimler

# 

# \- .NET 10 SDK

# \- Git

# \- Visual Studio veya uygun bir kod editörü

# \- EF Core CLI aracı

# 

# \### 1. Projeyi Klonlama

# 

# ```bash

# git clone https://github.com/BusraCuma22/paticare-veteriner-klinigi.git

# cd paticare-veteriner-klinigi/PatiCare

# ```

# 

# \### 2. Paketleri Yükleme

# 

# ```bash

# dotnet restore

# ```

# 

# \### 3. EF Core CLI Kurulumu

# 

# Araç daha önce kurulmamışsa:

# 

# ```bash

# dotnet tool install --global dotnet-ef --version 10.\*

# ```

# 

# \### 4. Geliştirme Sertifikası

# 

# ```bash

# dotnet dev-certs https --trust

# ```

# 

# \### 5. Admin Hesabı Yapılandırması

# 

# Yönetici hesabı bilgileri güvenlik nedeniyle kaynak kod içerisinde saklanmamaktadır.

# 

# User Secrets kullanılarak yerel ortamda yapılandırılmalıdır.

# 

# ```bash

# dotnet user-secrets set "AdminSettings:Email" "ADMIN\_EMAIL"

# dotnet user-secrets set "AdminSettings:Password" "ADMIN\_PASSWORD"

# dotnet user-secrets set "AdminSettings:Ad" "Sistem"

# dotnet user-secrets set "AdminSettings:Soyad" "Yöneticisi"

# ```

# 

# ADMIN\_EMAIL ve ADMIN\_PASSWORD alanları ders kapsamında belirlenen yönetici bilgileriyle değiştirilmelidir.

# 

# \### 6. Veritabanını Oluşturma

# 

# ```bash

# dotnet ef database update

# ```

# 

# \### 7. Projeyi Derleme

# 

# ```bash

# dotnet build

# ```

# 

# \### 8. Projeyi Çalıştırma

# 

# ```bash

# dotnet run --launch-profile https

# ```

# 

# Geliştirme ortamındaki uygulama adresi:

# 

# ```text

# https://localhost:7162

# ```

# 

# Uygulama ilk çalıştırıldığında roller ve yapılandırılmış yönetici hesabı oluşturulur.

# 

# Yeni kurulumda test verileri bulunmayabilir. Yönetim paneli üzerinden klinik, hizmet, veteriner ve çalışma saatleri oluşturulmalıdır. Üye hesabıyla evcil hayvan eklenerek randevu işlemleri test edilebilir.

# 

# \## 13. Test Senaryoları

# 

# Geliştirme sürecinde aşağıdaki senaryolar test edilmiştir:

# 

# | Test Senaryosu | Beklenen Sonuç |

# |---|---|

# | Kullanıcı kaydı | Üye hesabının oluşturulması |

# | Kullanıcı girişi | Başarılı kimlik doğrulama |

# | Yetkisiz yönetim paneli erişimi | Erişimin engellenmesi |

# | Hizmet CRUD işlemleri | Geçerli kayıtların yönetilmesi |

# | Veteriner yönetimi | Veteriner hesabının oluşturulması ve düzenlenmesi |

# | Geçersiz çalışma saatleri | Hatalı kaydın engellenmesi |

# | Evcil hayvan CRUD işlemleri | Kullanıcının kendi hayvanlarını yönetmesi |

# | Geçersiz fotoğraf yükleme | Dosyanın reddedilmesi |

# | Başka üyeye ait hayvana erişim | Erişimin engellenmesi |

# | Randevu oluşturma | Uygun randevunun kaydedilmesi |

# | Randevu çakışması | Yeni randevunun reddedilmesi |

# | REST API GET | Yetkili verilerin döndürülmesi |

# | REST API POST | HTTP 201 yanıtı |

# | MCP bağlantısı | Başarılı bağlantı |

# | MCP araç listeleme | Üç aracın görüntülenmesi |

# | MCP uygun saatler | Uygun saatlerin döndürülmesi |

# | MCP aşı takvimi | Yetkili aşı verilerinin döndürülmesi |

# | MCP randevu oluşturma | Yeni randevunun kaydedilmesi |

# 

# \## 14. Proje Sınırlamaları

# 

# \- Sistem tek klinik yönetimi için tasarlanmıştır.

# \- SQLite yerel veritabanı kullanılmaktadır.

# \- Gerçek e-posta gönderim servisi yapılandırılmamıştır.

# \- E-posta tabanlı parola sıfırlama işlevi aktif değildir.

# \- MCP test istemcisi yerel geliştirme ve test amacıyla hazırlanmıştır.

# \- Ekran görüntülerinde örnek test verileri kullanılmaktadır.

# 

# \## 15. Sürüm Kontrolü

# 

# Projenin geliştirme sürecinde Git ve GitHub kullanılmıştır.

# 

# Geliştirme aşamaları düzenli commit işlemleriyle kayıt altına alınmıştır.

# 

# \[Commit Geçmişi](https://github.com/BusraCuma22/paticare-veteriner-klinigi/commits/main/)

# 

# \## 16. Kaynaklar

# 

# \- \[ASP.NET Core Documentation](https://learn.microsoft.com/aspnet/core/)

# \- \[Entity Framework Core Documentation](https://learn.microsoft.com/ef/core/)

# \- \[ASP.NET Core Identity](https://learn.microsoft.com/aspnet/core/security/authentication/identity)

# \- \[SQLite Documentation](https://www.sqlite.org/docs.html)

# \- \[Bootstrap Documentation](https://getbootstrap.com/docs/5.3/)

# \- \[Model Context Protocol](https://modelcontextprotocol.io/)

# \- \[MCP C# SDK](https://github.com/modelcontextprotocol/csharp-sdk)

# \- \[Git Documentation](https://git-scm.com/doc)

# \- \[Mermaid Documentation](https://mermaid.js.org/)

# 

# \## 17. Sonuç

# 

# PatiCare projesi, veteriner kliniklerinin temel yönetim süreçlerini tek bir web uygulamasında birleştirmektedir.

# 

# Proje kapsamında MVC mimarisi, ilişkisel veritabanı tasarımı, servis katmanı, kullanıcı yetkilendirmesi, CRUD işlemleri, REST API ve MCP entegrasyonu uygulanmıştır.

# 

# \---

# 

# \*\*Geliştirici:\*\* Büşra Cuma

# 

# \*\*Öğrenci Numarası:\*\* b221210552

# 

# \*\*Proje:\*\* PatiCare – Veteriner Kliniği Randevu ve Hasta Takip Sistemi

# 

# \*\*2026 – Web Programlama Dersi\*\*

