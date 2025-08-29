# Baylan Card Integration (Mock + Samples)

Bu depo, Baylan Kart Kütüphanesi ile entegrasyon geliştirirken **GitHub Codespaces** üzerinde
çalışmayı kolaylaştırmak için hazırlanmış bir iskelettir. Codespaces'ta gerçek donanım/USB
erişimi olmadığından burada **mock (sahte) servis** kullanılır. Gerçek testleri **Windows**
bilgisayarınızda **LocalService** ve **ACR 1281u‑c1 kart okuyucu** ile yapmalısınız.

## İçerik
- `mock/` : Codespaces içinde koşturulan Minimal API (endpoint'ler birebir)
- `samples/csharp/` : Örnek istemci (C# Console App)
- `.devcontainer/` : Codespaces yapılandırması (dotnet 8.0 image)
- `.github/workflows/ci.yml` : Basit CI (mock'a karşı smoke test)
- `docs/` : Dokümantasyon için klasör (PDF vb.)

## Gerçek Servis (Windows) Hakkında (Özet)
1. **LocalService** arşivini edinin ve açın.
2. `Baylan.Card.License.exe`'yi çalıştırın ve lisans anahtarını girin (sonrasında `.blic` dosyası oluşur).
3. `StartService.exe`'yi **yönetici** olarak çalıştırın (servis başlar).
4. Kart okuyucuyu (ACR 1281u‑c1) USB ile takın.
5. Endpoint'ler: `http://127.0.0.1:5050/CardService/...`
   - `GET  /ReadConsumerCard`
   - `POST /WriteCard`
   - `POST /ClearCard`
   - `POST /CreditOperation`

> Not: LocalService dosyalarını ve lisans dosyalarını **repo'ya commit etmeyin**.

## Codespaces (Mock) ile Hızlı Başlangıç
1. Bu repo ile GitHub üzerinde **Codespaces**'ı açın.
2. Terminalde:
   ```bash
   cd mock
   dotnet run --urls http://0.0.0.0:5050
   ```
3. Yeni bir terminal açıp basit testler:
   ```bash
   curl -s http://127.0.0.1:5050/CardService/ReadConsumerCard
   curl -s -X POST http://127.0.0.1:5050/CardService/ClearCard
   ```
4. Örnek istemciyi çalıştırmak için:
   ```bash
   cd samples/csharp
   dotnet run
   ```

## Geliştirme Akışı (Öneri)
- Codespaces'ta mock'a karşı geliştir → uçlar ve JSON gövdeleri otursun.
- Windows'ta **LocalService**'i lisansla ve başlat → aynı uçlara istek atarak gerçek cihazla test et.
- Binary ve lisans dosyalarını asla commit etme.

## Lisans ve Güvenlik
- Bu depo sadece eğitim/entegrasyon amacıyla iskelet içerir.
- Baylan'a ait kapalı kaynak binary, lisans ve anahtarları **paylaşmayın**.
