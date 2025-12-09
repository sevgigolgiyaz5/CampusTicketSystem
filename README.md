# 🎓 Campus Ticket System - AI Destekli Kampüs Destek Sistemi

Bu proje, CODE-NIGHT Bölüm 2 ve Bölüm 3 gereksinimlerine göre geliştirilmiş, Agentic AI destekli, çoklu API entegrasyonlu ve Docker ile containerize edilmiş bir kampüs ticket yönetim sistemidir.

## ✨ Özellikler

### 🤖 AI Özellikleri
- **Otomatik Kategori ve Öncelik Önerisi**: Kullanıcı sadece açıklama yazar, AI otomatik olarak departman ve öncelik seviyesi önerir
- **Ticket Özeti**: Support personeli için AI tarafından oluşturulmuş kısa özetler
- **Cevap Taslağı**: AI tarafından önerilen profesyonel cevap taslakları
- **Agentic AI Destek Botu**: Otomatik ticket analizi, kullanıcı geçmişi kontrolü, AI karar verme ve intermediate response

### 🔄 Agentic AI Workflow
- **Otomatik Ticket Analizi**: Ticket açıklaması ve kullanıcı geçmişi analizi
- **AI Karar Verme**: Kategori, öncelik ve atama kararları
- **Calendar API Entegrasyonu**: Randevu ile ilgili ticket'lar için otomatik slot sorgulama ve event oluşturma
- **Intermediate Response**: Otomatik kullanıcı bilgilendirme mesajları
- **Retry Mekanizması**: Harici API çağrılarında otomatik retry ve graceful fail

### 📧 Bildirim Sistemi
- **Email Bildirimleri**: Ticket çözüldüğünde otomatik email gönderimi
- **Slack Entegrasyonu**: Slack webhook üzerinden bildirim desteği

### 📊 Raporlama ve İstatistikler
- Departman bazlı istatistikler
- Personel performans raporları
- Ticket durum dağılımları

### 🔐 Güvenlik ve Kimlik Doğrulama
- ASP.NET Core Identity entegrasyonu
- Rol tabanlı yetkilendirme (Admin, Department, Support, Student, Academic, Staff)
- Güvenli şifre politikaları

## 🚀 Kurulum

### Gereksinimler
- .NET 8.0 SDK
- SQL Server (LocalDB veya SQL Server)
- OpenAI API Key (opsiyonel - AI özellikleri için)

### Adımlar

1. **Projeyi klonlayın veya indirin**
   ```bash
   cd CampusTicketSystem
   ```

2. **Bağımlılıkları yükleyin**
   ```bash
   dotnet restore
   ```

3. **.env dosyasını oluşturun**
   - Proje kök dizininde `.env` dosyası oluşturun
   - Aşağıdaki formatı kullanın:
   ```
   OpenAI__ApiKey=your_openai_api_key_here
   Email__SmtpHost=smtp.gmail.com
   Email__SmtpPort=587
   Email__SmtpUser=your_email@gmail.com
   Email__SmtpPassword=your_app_password_here
   Email__FromEmail=noreply@university.edu
   Slack__WebhookUrl=https://hooks.slack.com/services/YOUR/WEBHOOK/URL
   ```
   - OpenAI API anahtarınızı ekleyin (opsiyonel - AI özellikleri için)
   - Email ve Slack ayarlarını yapılandırın

4. **Veritabanını oluşturun**
   ```bash
   dotnet ef database update
   ```
   Veya projeyi çalıştırdığınızda otomatik olarak oluşturulacaktır.

5. **Projeyi çalıştırın**
   ```bash
   dotnet run
   ```

6. **Tarayıcıda açın**
   - Ana sayfa: `https://localhost:5001` veya `http://localhost:5000`
   - Swagger API: `https://localhost:5001/swagger`

## 🔑 Test Kullanıcıları

Sistem ilk çalıştırıldığında otomatik olarak oluşturulan test kullanıcıları:

| Rol | Email | Şifre |
|-----|-------|-------|
| Admin | admin@university.edu | Admin123! |
| Department Manager | dept1@university.edu | Dept123! |
| Support | support1@university.edu | Support123! |
| Student | student1@university.edu | Student123! |

## 📝 API Dokümantasyonu

Swagger UI üzerinden API dokümantasyonuna erişebilirsiniz:
- Development modunda: `/swagger`

## 🧪 Testler

Testleri çalıştırmak için:
```bash
dotnet test
```

## 🔧 Konfigürasyon

### .env Dosyası
```env
# OpenAI API Configuration
OpenAI__ApiKey=your_openai_api_key_here

# Email Configuration (SMTP)
Email__SmtpHost=smtp.gmail.com
Email__SmtpPort=587
Email__SmtpUser=your_email@gmail.com
Email__SmtpPassword=your_app_password_here
Email__FromEmail=noreply@university.edu

# Slack Webhook (Optional)
Slack__WebhookUrl=https://hooks.slack.com/services/YOUR/WEBHOOK/URL
```

### appsettings.json
Veritabanı bağlantı string'i ve diğer ayarlar `appsettings.json` dosyasında yapılandırılabilir.

## 📁 Proje Yapısı

```
CampusTicketSystem/
├── Controllers/          # MVC Controller'lar
├── Services/            # İş mantığı servisleri
│   ├── AIService.cs    # AI entegrasyonu
│   ├── NotificationService.cs  # Bildirim servisi
│   └── ...
├── Models/              # Veritabanı modelleri
├── DTOs/                # Data Transfer Objects
├── Data/                # DbContext ve Seed data
├── Views/               # Razor view'lar
├── Mappings/            # AutoMapper profilleri
└── Tests/               # Unit testler
```

## 🔄 Git Workflow

Proje aşağıdaki branch yapısını kullanır:
- `main`: Stabil production branch
- `dev`: Geliştirme branch'i
- `feature/*`: Feature branch'leri (örn: `feature/ai-suggestion`)

### Commit Mesajları
- `feat: add AI category suggestion`
- `fix: handle empty ticket description`
- `docs: update README`

## 🚦 CI/CD

GitHub Actions ile otomatik build ve test:
- Her push ve PR'da otomatik test çalışır
- CI başarısızken main'e merge yapılamaz

## 📊 Logging

Sistem Serilog kullanarak loglama yapar:
- Console output
- File logging (`logs/campusticket-*.txt`)
- Ticket oluşturma, AI çağrıları ve bildirim gönderme işlemleri loglanır

## 🛠️ Teknolojiler

- **.NET 8.0**: Ana framework
- **ASP.NET Core MVC**: Web framework
- **Entity Framework Core**: ORM
- **AutoMapper**: Object mapping
- **Serilog**: Logging
- **Swagger/OpenAPI**: API dokümantasyonu
- **OpenAI API**: AI özellikleri
- **MailKit**: Email gönderimi
- **Polly**: Retry policy ve resilience
- **Docker & Docker Compose**: Containerization
- **xUnit**: Test framework
- **Moq**: Mocking framework

## 🐳 Docker Kullanımı

### Docker Compose ile Çalıştırma

```bash
# Servisleri başlat
docker-compose up -d

# Logları görüntüle
docker-compose logs -f

# Servisleri durdur
docker-compose down
```

### Servisler

- **ticket-service**: Ana uygulama (Port: 5000)
- **db**: SQL Server veritabanı (Port: 1433)

### Health Check

Tüm servisler `/health` endpoint'i ile sağlık kontrolü yapılabilir:
- `GET http://localhost:5000/health`

## 🔄 Agentic AI API Endpoints

- `POST /api/agent/workflow/{ticketId}?autoExecute=true` - Agent workflow'u çalıştır
- `GET /api/agent/analyze/{ticketId}` - Ticket analizi yap

## 📄 Lisans

Bu proje eğitim amaçlı geliştirilmiştir.

## 👥 Katkıda Bulunanlar

CODE-NIGHT Bölüm 2 gereksinimlerine göre geliştirilmiştir.

## 📞 İletişim

Sorularınız için issue açabilirsiniz.
