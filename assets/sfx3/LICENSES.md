# Ses Efektleri Set 3 — Kaynak ve Lisanslar

Tüm dosyalar **CC0 (Public Domain, atıf gerekmez)** lisanslı kayıtlardan alınmıştır
(5 dosya OpenGameArt.org, 2 dosya Freesound CC0). Yazar adları nezaket olarak
listelenmiştir; CC0 kapsamında atıf zorunlu değildir.

Yöntem notu: OpenGameArt sayfaları tarayıcı User-Agent'ı ile `curl` kullanılarak
çekildi (sonuç 200). Doğrulama: Her dosya ffmpeg (imageio-ffmpeg gömülü binary)
ile kontrol edildi — codec, süre, `volumedetect` (max/mean volume) aşağıda
raporlanmıştır; sessiz/boş dosya yoktur. Kırpma/işlem "İşlem" alanında belirtilmiştir.
Spektral karakterizasyon (centroid, yüksek frekans oranı, 200 ms RMS profili)
dosya seçiminde kullanıldı; bulgular ilgili maddede özetlenmiştir.

## 1. bone-crack.ogg — 17.801 bayt, 0,72 sn, Ogg Vorbis 44,1 kHz stereo (tepe -1,5 dB)

- Kaynak sayfa: https://opengameart.org/content/deep-bone-crackbreak-sfx
- Orijinal dosya: https://opengameart.org/sites/default/files/deep_breaks.zip
  içindeki `Deep Break 1.wav` (float WAV, stereo)
- Yazar: Zane Little Music
- Lisans: CC0
- İşlem: Sayfadaki 10 kemik kırığı/çıtırtısından en yüksek tepe seviyeli olan
  (#1, -1,5 dB) seçildi. Ses ~0,69 sn'de bitmektedir; 0–0,72 sn alınıp son
  0,22 saniyeye fade-out uygulandı, Ogg Vorbis'e kodlandı.

## 2. wet-drag.ogg — 35.138 bayt, 4,60 sn, Ogg Vorbis 44,1 kHz mono (tepe -1,7 dB)

- Kaynak sayfa: https://opengameart.org/content/ripping-into-meat
- Orijinal dosya: https://opengameart.org/sites/default/files/rippingintomeat_0.mp3
- Yazar: Eldritch Grim
- Lisans: CC0
- İşlem: 29,35 sn'lik kaydın tamamı spektral olarak tarandı; 8,0–12,0 sn aralığı
  ani patlamasız, sürekli ve düşük frekans ağırlıklı (centroid ~950 Hz,
  <%500 Hz enerji ~%65) "mushy" sürüklenme karakteri verdiği için seçildi.
  Bu aralığa lowpass (1500 Hz), atempo 0,88 (hafif ağırlaştırma), loudnorm ve
  giriş/çıkış fade'leri uygulandı, Ogg Vorbis'e kodlandı. Sürünerek yaklaşan
  yaratığın ıslak/organik sürüklenme sesi olarak tasarlandı.

## 3. metal-scrape.ogg — 38.938 bayt, 2,91 sn, Ogg Vorbis 44,1 kHz mono (tepe -6,6 dB)

- Kaynak sayfa: https://opengameart.org/content/scrapes
- Orijinal dosya: https://opengameart.org/sites/default/files/scrapes.zip
  içindeki `scrape-3.wav`
- Yazar: AntumDeluge
- Lisans: CC0 (zip içinde LICENSE.txt CC0 metnini içerir)
- İşlem: Paketteki 8 sürükleme kaydının spektral taramasında scrape-3 en
  metalik/harsh karakterli çıktı (centroid 5309 Hz, >4 kHz enerji oranı %66).
  Aktif kısım 0–1,17 sn (sonrası sessizlik) alındı, atempo 0,75 ile yavaşlatıldı
  (1,56 sn) ve kendisiyle 0,15 sn acrossfade ile iki kez birleştirilerek uzun
  bir metal sürtme hâline getirildi (2,91 sn); son 0,3 saniyeye fade-out
  uygulandı, Ogg Vorbis'e kodlandı. Not: Kayıtlar orijinalde cinder block
  üzerinde nesne sürüklemedir; "metal" niteliği spektral karakterizasyona dayalıdır.

## 4. distant-scream.ogg — 15.095 bayt, 1,68 sn, Ogg Vorbis 44,1 kHz mono (tepe -15,6 dB)

- Kaynak sayfa: https://opengameart.org/content/female-high-pitched-scream-sfx
- Orijinal dosya: https://opengameart.org/sites/default/files/screams_0.ogg
- Yazar: WuxiaScrub
- Lisans: CC0
- İşlem: Dosyadaki 4 farklı pitch'li çığlıktan 3,0–4,5 sn aralığı (en güçlü
  çığlık; 200 ms RMS profilinde tepe 0,138) alındı. Uzaklık hissi için lowpass
  (2200 Hz, boğukluk) + aecho (180 ms gecikme, decay 0,4; koridor yankısı)
  uygulandı, +3 dB kazanç, giriş fade-in ve son 0,4 saniyeye fade-out,
  Ogg Vorbis'e kodlandı. Dosya bilerek sessizdir (tepe -15,6 dB); oyun tarafında
  vol'ün yüksek tutulması önerilir (bkz. v4-work/ses3-mapping.md).

## 5. flatline.ogg — 41.931 bayt, 2,62 sn, Ogg Vorbis 44,1 kHz mono (tepe -3,1 dB)

- Kaynak sayfa: https://freesound.org/people/NoonerBear/sounds/581549/
  ("HL2 Style Flatline Tone")
- Orijinal dosya: https://cdn.freesound.org/previews/581/581549_3670066-lq.ogg
  (Freesound resmi preview akışı; tam dosya indirme girişi/gerektirdiğinden
  preview kullanıldı)
- Yazar: NoonerBear
- Lisans: CC0 (kaynak sayfada "Creative Commons 0" olarak doğrulandı)
- İşlem: Preview'da sabit tonun en kararlı aralığı (3,05–4,40 sn; dominant
  frekans ~1001 Hz) alınıp kendisiyle 0,08 sn acrossfade ile iki kez
  birleştirildi (2,62 sn), volume 0,5 (-6 dB; kaynak sayfada "LOUD" uyarısı var),
  giriş/çıkış fade'leri uygulandı.
- Not: OpenGameArt'ta flatline *sesi* bulunamadı — "flatline" aramasında dönen
  kayıt 2D art (Unanimated LED like Heartbeat flatline) ve görsel sprite'larıydı.
  Bu yüzden CC0 önceliği korunarak Freesound CC0 kullanıldı.

## 6. drip-loop.ogg — 317.625 bayt, 20,10 sn, Ogg Vorbis 44,1 kHz stereo (tepe -2,0 dB)

- Kaynak sayfa: https://opengameart.org/content/dripping-water-loop
- Orijinal dosya: https://opengameart.org/sites/default/files/atmosbasement.mp3_.flac
- Yazar: Independent.nu (qubodup tarafından gönderildi)
- Lisans: CC0
- İşlem: Tam boy korundu (döngü bütünlüğü için; başı ve sonu sessize yakın,
  loop noktası yumuşak). Kaynak sessiz olduğundan (mean -40,1 dB) gentle
  loudnorm (I=-22) ile seviye yükseltildi, 44,1 kHz Ogg Vorbis'e çevrildi
  (sonuç tepe -2,0 dB, mean -29,9 dB). Soğuk hava deposu için döngülü ambiyans.

## 7. chain-rattle.ogg — 31.058 bayt, 2,60 sn, Ogg Vorbis 48 kHz mono (tepe -2,4 dB)

- Kaynak sayfa: https://freesound.org/people/Vrymaa/sounds/794214/
  ("Light chains - Prison slavery")
- Orijinal dosya: https://cdn.freesound.org/previews/794/794214_13973196-lq.ogg
  (Freesound resmi preview akışı; tam dosya indirme girişi/gerektirdiğinden
  preview kullanıldı)
- Yazar: Vrymaa
- Lisans: CC0 (kaynak sayfada "Creative Commons 0" olarak doğrulandı)
- İşlem: 45 sn'lik kaydın 0,75–3,35 sn aralığı (iki güçlü zincir şıngırtısı;
  200 ms RMS profilinde 0,8–1,6 sn arası 0,055–0,164) alındı, giriş fade-in
  ve son 0,3 saniyeye fade-out uygulandı, Ogg Vorbis'e kodlandı.
- Not: OpenGameArt'taki CC0 "Chain winch sounds" (bart) sayfada belirtildiği
  üzere sentezlenmiş tıklama seslerinden oluştuğu (sayfa yorumunda yazarın
  kendisi anlatıyor) için gerçek kayıt olan bu Freesound CC0 tercih edildi;
  CC0 önceliği her iki durumda da korundu.

## Özet

| Dosya | Boyut | Süre | Tepe | Lisans |
|---|---|---|---|---|
| bone-crack.ogg | 17.801 B | 0,72 sn | -1,5 dB | CC0 (OGA) |
| wet-drag.ogg | 35.138 B | 4,60 sn | -1,7 dB | CC0 (OGA) |
| metal-scrape.ogg | 38.938 B | 2,91 sn | -6,6 dB | CC0 (OGA) |
| distant-scream.ogg | 15.095 B | 1,68 sn | -15,6 dB | CC0 (OGA) |
| flatline.ogg | 41.931 B | 2,62 sn | -3,1 dB | CC0 (Freesound) |
| drip-loop.ogg | 317.625 B | 20,10 sn | -2,0 dB | CC0 (OGA) |
| chain-rattle.ogg | 31.058 B | 2,60 sn | -2,4 dB | CC0 (Freesound) |

7 hedefin 7'si de bulundu ve indirildi; eksik yok. Elenen adaylar (lisans):
"Cracking Sounds" (CC-BY), "Slime Squelch" (CC-BY-SA 4.0), "Phantom Scream"
(CC-BY 4.0), "Female Screams" (CC-BY 3.0), "Dripping Water" (CC-BY 3.0),
"Horror Sound Effects Library" (CC-BY 3.0).
