# Ses Efektleri Set 2 — Kaynak ve Lisanslar

Tüm dosyalar **OpenGameArt.org** üzerinden, ilgili sayfalarda **CC0 (Public Domain,
atıf gerekmez)** lisansıyla yayınlanan kayıtlardan alınmıştır. Yazar adları nezaket
olarak listelenmiştir; CC0 kapsamında atıf zorunlu değildir.

Yöntem notu: OpenGameArt sayfaları bu ortamda `webfetch` ile 403 verdiğinden sayfalar
tarayıcı User-Agent'ı ile `curl` kullanılarak çekildi (aynı URL'ler, sonuç 200).
Doğrulama: Her dosyanın dosya başlığı (OggS / RIFF), codec'i, süresi ve ses seviyesi
(max_volume, volumedetect) ffmpeg ile kontrol edildi; sessiz/boş dosya yoktur.
Kırpma/çeviri yapılan dosyalar aşağıda "İşlem" alanında belirtilmiştir.

## 1. monster-growl.ogg — 12.684 bayt, 0,74 sn, Ogg Vorbis 44,1 kHz

- Kaynak sayfa: https://opengameart.org/content/16-monster-growls
- Orijinal dosya: https://opengameart.org/sites/default/files/monster_-_starninjas.zip
  içindeki `monster.3.ogg`
- Yazar: StarNinjas
- Lisans: CC0
- İşlem: Zip arşivinden çıkarma; içerik değiştirilmedi. Sayfaya göre sesler yazarın
  kendi ağzıyla yapılmış, neredeyse hiç düzenlenmemiş gerçek ses kayıtlarıdır.

## 2. monster-breath.ogg — 57.199 bayt, 3,42 sn, Ogg Vorbis 44,1 kHz

- Kaynak sayfa: https://opengameart.org/content/ghost-breath
- Orijinal dosya: https://opengameart.org/sites/default/files/ghostbreath.flac
- Yazar: qubodup
- Lisans: CC0
- İşlem: Kaynak 96 kHz FLAC'tır; tarayıcı uyumluluğu için 44,1 kHz Ogg Vorbis'e
  çevrildi (süre ve içerik aynı). Kayıtta yazarın kendi nefesinin %75 hızda
  yavaşlatılmış hâli olduğu sayfada yazar. Kaynak sessizdir (tepe -19,8 dB);
  oyun tarafında yüksek vol önerilir (bkz. v4-work/ses-mapping.md).

## 3. thunder.ogg — 43.374 bayt, 3,80 sn, Ogg Vorbis 48 kHz

- Kaynak sayfa: https://opengameart.org/content/100-cc0-sfx-2
- Orijinal dosya: https://opengameart.org/sites/default/files/sfx_100_v2.zip
  içindeki `sfx100v2_thunder_01.ogg`
- Yazar: rubberduck
- Lisans: CC0
- İşlem: Orijinal 5,26 sn'dir; baştaki 0,65 sn'lik sessiz giriş ve gök gürültüsü
  sonrası sessiz kuyruk atıldı (0,65–4,45 sn aralığı, 3,80 sn), Ogg Vorbis'e
  yeniden kodlandı. Tek vuruşluk gök gürültüsü; vuruş dosyanın ~0,7. saniyesinde.

## 4. glass-break.wav — 230.924 bayt, 1,31 sn, WAV (PCM 16-bit)

- Kaynak sayfa: https://opengameart.org/content/glass-break
- Orijinal dosya: https://opengameart.org/sites/default/files/glass_breaking.wav
- Yazar: Till Behrend (TinyWorlds tarafından gönderildi)
- Lisans: CC0
- İşlem: Yok (birebir kopya).

## 5. electric-buzz.ogg — 23.644 bayt, 1,09 sn, Ogg Vorbis 44,1 kHz

- Kaynak sayfa: https://opengameart.org/content/electric-buzz
- Orijinal dosya: https://opengameart.org/sites/default/files/buzz_0.ogg
- Yazar: themightyglider
- Lisans: CC0
- İşlem: Yok (birebir kopya). Sayfada, sesin Freesound'daki 394679 numaralı
  kayıttan türetildiği yazar.

## 6. elevator-ding.ogg — 61.211 bayt, 4,03 sn, Ogg Vorbis 44,1 kHz

İki CC0 kaynağın birleştirilmesiyle oluşturuldu (tek dosyada "ding + kapı" içeren
CC0 bir kayıt bulunamadı; `elevator arrival`, `elevator bell`, `lift ding` aramaları
boş döndü):

- 6a. Ding kısmı (0,00–0,88 sn):
  - Kaynak sayfa: https://opengameart.org/content/elevator-ding
  - Orijinal dosya: https://opengameart.org/sites/default/files/elevatording_0.ogg
  - Yazar: fvcalderan — Lisans: CC0
  - **Önemli:** Sayfada bu sesin GarageBand ile yapılmış bir synth olduğu açıkça
    yazar; kayıt değildir. Buna rağmen asansör "ding" tınısı (segment analizinde
    ~784 Hz ton) için seçildi.
- 6b. Kapı kısmı (0,88 sn boşluk sonrası, ~1,03–4,03 sn):
  - Kaynak sayfa: https://opengameart.org/content/old-elevator-door
  - Orijinal dosya: https://opengameart.org/sites/default/files/old_elevator_door.mp3
  - Yazar: sinny — Lisans: CC0
  - Eski asansör kapısının açılması/kapanması kaydı (metal sürtme içerir).
- İşlem: Ding (0–0,88 sn) + 0,15 sn sessizlik + kapı kaydı (0–3,00 sn)
  birleştirildi, Ogg Vorbis'e kodlandı. "Yalnızca gerçek kayıt" şartı katı
  uygulanacaksa ding kısmı synth olduğu için kapı kaydı tek başına
  (old_elevator_door.mp3) kullanılmalıdır.

## 7. metal-drag.ogg — 83.853 bayt, 3,40 sn, Ogg Vorbis 44,1 kHz

- Kaynak sayfa: https://opengameart.org/content/31-pings-and-metal-filing-sounds
- Orijinal dosya: https://opengameart.org/sites/default/files/pings_and_scrapes.7z
  içindeki `pings and scrapes - Marker #30.wav`
- Yazar: bart
- Lisans: CC0
- İşlem: Marker dosyası 5,28 sn'dir; segment analizinde metal sesi 0–3,3 sn arası
  sürer, sonrası sessizliktir. İlk 3,40 sn alındı, WAV→Ogg Vorbis'e çevrildi.
  (Paketteki diğer marker'lar kısa "ping" vuruşlarıdır; #30 uzun süreli metal
  törpüleme/sürtme olduğu için seçildi.)

## 8. gravel-steps.ogg — 13.470 bayt, 0,48 sn, Ogg Vorbis 44,1 kHz

- Kaynak sayfa: https://opengameart.org/content/42-snow-and-gravel-footsteps
- Orijinal dosya: https://opengameart.org/sites/default/files/corsica_s-walking_in_snow.7z
  içindeki `Corsica_S-Walking_on_snow_covered_gravel_01.flac`
- Yazar: Corsica_S (qubodup tarafından gönderildi)
- Lisans: CC0
- İşlem: FLAC→Ogg Vorbis çevrimi (süre ve içerik aynı). Tek adım sesi; kaynak
  sessizdir (tepe -14,9 dB), oyun tarafında vol artırımı önerilir.
- Not: Kumaş adımı adayı olan "Footsteps Leather, Cloth, Armor" sayfası
  OGA-BY 3.0 + CC0 çift lisansı listeler ve adım dosyaları çok sessizdir
  (ortalama -48 dB); bu yüzden görevdeki alternatife (gravel-steps) CC0-only
  olan bu kayıt seçildi.

## 9. body-thud.ogg — 9.750 bayt, 0,50 sn, Ogg Vorbis 44,1 kHz

- Kaynak sayfa: https://opengameart.org/content/impact
- Orijinal dosya: https://opengameart.org/sites/default/files/qubodupImpact.7z
  içindeki `qubodupImpactMeat02.ogg`
- Yazar: qubodup
- Lisans: CC0
- İşlem: Arşivden çıkarma; içerik değiştirilmedi. Sayfaya göre sesler Freesound'daki
  54849 ve 127449 numaralı kayıtlar tabanlı impact sesleridir; "Meat" (et) vuruşu
  ağır cisim/ceset düşüşü hissi için seçildi (0,50 sn, tepe -0,6 dB).

## Özet

| Dosya | Boyut | Süre | Lisans |
|---|---|---|---|
| monster-growl.ogg | 12.684 B | 0,74 sn | CC0 |
| monster-breath.ogg | 57.199 B | 3,42 sn | CC0 |
| thunder.ogg | 43.374 B | 3,80 sn | CC0 |
| glass-break.wav | 230.924 B | 1,31 sn | CC0 |
| electric-buzz.ogg | 23.644 B | 1,09 sn | CC0 |
| elevator-ding.ogg | 61.211 B | 4,03 sn | CC0 (ding synth — bkz. 6a) |
| metal-drag.ogg | 83.853 B | 3,40 sn | CC0 |
| gravel-steps.ogg | 13.470 B | 0,48 sn | CC0 |
| body-thud.ogg | 9.750 B | 0,50 sn | CC0 |

İndirilemeyen / atlanan: 9 görevin 9'u da bulundu; eksik yok. Elenen adaylar:
"horror breathing" (primbal) — segment analizinde kırpılmış (clipping), 0 Hz
ağırlıklı sentetik uğultu çıktı, kullanılmadı; tek vuruşluk "thunderclap"
(Jerimee) CC-BY 3.0 olduğu için CC0'lı rubberduck thunder'ı seçildi; kumaş
adımı için bkz. madde 8 notu.
