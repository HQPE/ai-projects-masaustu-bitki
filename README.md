# 🪴 ai-projects-masaustu-bitki: Saksı

Masaüstünün köşesinde duran küçük bir piksel saksı. İçindeki bitki **gerçek zamanla, günler içinde** büyür: sularsan serpilir, unutursan sararıp sarkar, mola verdikçe güneşlenir.

Kurulum gerektirmez: Windows'ta hazır gelen PowerShell ve .NET ile çalışır. [Simit](https://github.com/HQPE/ai-projects-masaustu-kedi)'in bahçe arkadaşı.

![Dört tür](docs/turler.png)

## ⚡ Kullanım

**`Saksi.vbs`** dosyasına çift tıkla. İlk açılışta bitkini seçersin; saksı ekranın sağ altında, görev çubuğunun üstünde belirir.

- Saksıya tıklayınca **bakım paneli** açılır: Sula, Gübre ver, Konuş, Topla.
- Saksıyı sürükleyip istediğin yere koyabilirsin.
- Kapatmak için sağ alttaki simgeye sağ tıklayıp **Çıkış**'ı seç.

> `Saksi.bat` de aynı işi yapar ama bir an konsol penceresi açar. Windows Terminal varsayılan konsolsa boş pencere kalabildiği için `Saksi.vbs` önerilir.

## 🌱 Büyüme

![Büyüme aşamaları](docs/buyume.png)

| Tür | Özelliği |
|---|---|
| **Sardunya** | Anneannenin sardunyasından bir dal. Orta düzeyde su ister, kırmızı çiçek açar (yaklaşık 5 gün). |
| **Fesleğen** | Hızlı büyür ama çabuk susar. |
| **Kaktüs** | Yavaş büyür, çok az su ister; fazla sulanırsa küser. |
| **Deve tabanı** | Büyük yapraklar çıkarır; olgunlaşınca yaprakları delik delik olur. |

- **Su:** Zamanla azalır. Su bitince büyüme durur, yapraklar sararıp sarkar. Bitki ölmez; sulayınca toparlanır. Fazla su toprağı çamur yapar ve bitki birkaç saat büyümez.
- **Bilgisayar kapalıyken** de zaman işler; açınca geçen süre hesaplanır.
- **Gübre:** günde bir kez, büyümeyi 3 saat ileri atar.
- **Konuş:** bitki cevap verir; saatte bir küçük büyüme bonusu.
- **Mola güneşi:** 40 dakikadan uzun çalışıp en az 5 dakika ara verirsen bitki güneşlenip fazladan büyür.
- **Çiçek toplama ve saksılar:** İlk çiçekte zeytinyağı tenekesi, 3 çiçek toplayınca mavi çini saksı açılır.
- Aşama atlayınca parıltı ve tatlı bir çan sesi; susayınca küçük bir su damlası ve bildirim.
- Tam ekran oyun veya film açılınca saksı gizlenir.

## ⚙️ Menü (sağ alttaki simge)

Bakım paneli, sula, saksı seç, yeni bitki ek, boyut, her zaman üstte, sesler, Windows açılınca başlat, konumu sıfırla.

Durum `%APPDATA%\SaksiMasaustu\durum.txt` dosyasında saklanır. Bir sorun olursa ayrıntılar `saksi-hata.log` dosyasına yazılır.

## 🧠 Nasıl çalışır?

- `Saksi.cs`, Windows'ta hazır gelen C# derleyicisiyle `saksi.ps1` tarafından açılışta derlenir.
- Saksı, arka planı şeffaf ve odak çalmayan küçük bir penceredir.
- Bütün çizimler ve sesler dosya kullanmadan kodla üretilir.

## Lisans

MIT
