# SON SAYFA — Tarayıcıda Korku Oyunu

Terk edilmiş Karaçay Hastanesi'nde geçen, birinci şahıs bir korku oyunu.
Hiçbir kurulum gerekmez: `index.html` dosyasını tarayıcıda açman yeterli.

## Nasıl Oynanır?

1. `index.html`'e çift tıkla — Smily modeli ve kritik sesler gömülü (`assets/embedded.js`) olduğu için dosya olarak açsan da çalışır. (Sunucuyla açmak da olur: `python -m http.server 8000` → `http://localhost:8000`.)
2. Zorluk seç (Kolay / Normal / Kâbus) → **OYUNA BAŞLA**.
3. **3 sigortayı** topla: Ameliyathane, Morg, Eczane (`E` tuşu).
4. Sigortaları **Elektrik Odası** paneline tak → asansör çalışır → **asansöre bin ve kaç!**

> İnternet bağlantısı gerekli: 3D motor (Three.js) ve yazı tipleri CDN üzerinden yükleniyor.
> Canavar modeli (`assets/smily/`) ve ses efektleri (`assets/sfx/`) klasörden yükleniyor; klasörü bütün hâlinde taşı.

## Kontroller

| Tuş | İş |
|---|---|
| **W A S D** | Hareket (ataletli, yumuşak ivmelenme) |
| **Fare** | Etrafına bak |
| **Shift** | Koş (nefes tüketir) |
| **F** | Feneri aç/kapat (pil harcar) |
| **E** | Sayfayı al / kapıyı aç |
| **C / Ctrl** | Eğil — sessiz ol; canavar izini kaybeder |
| **ESC** | Duraklat (hassasiyet + görsel kalite ayarları) |
| **PS4 / Gamepad** | Sol çubuk hareket · Sağ çubuk bakış · ✕: Etkileşim · ◯: Koş · □: Fener · △: Eğil · Options: Duraklat. Kol, ilk düğme basışında eksen sapmasına karşı otomatik kalibre olur (rastgele dönmeyi önler) |

Mobilde: parmağınla beliren dinamik joystick + sürükleyerek bakış + E / FENER / KOŞ / EĞİL düğmeleri.

**Akıl sağlığı (AKIL barı):** Karanlık ve canavara bakmak aklını götürür; ışıkta toparlanır, haplar anında doldurur. Akıl sıfırlanırsa panik (blackout) yaşanır.

## Oyun Sistemleri

- **El tasarımı hastane kat planı** (labirent değil) — Hasta odası, koğuş, ameliyathane, morg, eczane, doktor odası, arşiv, banyo, bekleme salonu, resepsiyon, laboratuvar ve elektrik odası; oda tabelaları, temalı mobilyalar (ameliyat masası, morg çekmeceleri, jeneratör, raflar…), "GÜLÜMSE" posterleri.
- **Canavar: Smily** — Senin indirdiğin hazır korku canavarı modeli (GLB'ye çevrildi). Tek animasyon klibinin üstüne prosedürel yürüyüş katmanı eklendi (bacak/kol salınımı, diz kırılması, gövde sekmesi, baş takibi, çene açma) çünkü klipte bacaklar neredeyse sabitti; ayak teması gerçek iskelet sınır kutusuyla zemine oturtuldu ve altında temas gölgesi var. Yüklenemezse Quaternius CC0 örümceği, o da olmazsa kodla modellenmiş yedek canavar devreye girer. Mod tabanlı AI: sinsi takip → kovalama → fenerle bayıltma → geri çekilme; ani hamle, sürükleme sesleri, yöne göre stereo pan. 11 saniye uyur, sonra uyanır. Her sigortada biraz daha hızlanır. Duvar çarpışması çözücüsü sayesinde gövdesi asla duvarın içine girmez. Yakalarsa jumpscare!
- **Gizlenme** — Eğilip sessizce beklersen canavar izini kaybeder ve son bilinen konumuna gelir; koşmak gürültü çıkarır ve canavar sesini duyup yönelir.
- **Gölge İzleyici olayı** — Koridor sonunda beliren sessiz bir siluet; bakıp yaklaşırsan kaybolur, yan bakarken sessizce yaklaşır. Akıl götürür.
- **Ortam olayları** — Uzak kapı çarpması, metal sesi, toplu blackout, ani sessizlik, tıkırtılar; bağlama göre seçilir, üst üste binmez.
- **Fener ve pil** — Fener elde tutulur gibi gecikir ve hüzmesi görünür; pil biterse söner, azalınca (veya aklın zayıflayınca) titrer. Piller ve akıl hapları koridorlara dağılmıştır.
- **Sesler: hazır CC0 kayıtlar + prosedürel katman** — OpenGameArt CC0 arşivinden gerçek kalp atışı, beton ayak sesi, kapı gıcırtısı, yaratık çığlığı, fısıltı, metal clang, yağmur ve karanlık drone ambiyansı (`assets/sfx/`, lisanslar `LICENSES.md` içinde); hepsi konvolüsyon yankısıyla hastane holüne oturtuluyor, dosya yoksa prosedürel sentez devreye giriyor. Kulaklık önerilir.
- **Dokular kodla çizildi** — Duvar/zemin/tavan/sayfa/kapı/canavar derisi dokuları Canvas 2D ile prosedürel üretiliyor; eşyalar (yatak, varil, dolap, tekerlekli sandalye) Three.js geometrileriyle modellendi.
- **Efektler** — Yoğun sis + yerde sürünen sis, titreyen lambalar, toz, bloom, film greni, kromatik bozulma ve korku arttıkça güçlenen özel shader; kamera sarsıntısı, dönüşte yatma hissi, koşarken FOV açılması.

## Kullanılan Teknolojiler

| Teknoloji | Bu oyundaki karşılığı |
|---|---|
| **Three.js (WebGL)** | 3D motor: sahne, ışıklar, gölgeler, fizik-benzeri çarpışma (Unity'nin karşılığı olarak tarayıcıda çalışır) |
| **WebAudio API** | Tüm ses efektleri ve ortam sesi (dosyasız sentez) |
| **Canvas 2D** | Prosedürel doku üretimi (duvar yazıları, sayfalar, kan lekeleri) |
| **Pointer Lock API** | Fare bakışı (reddedilirse sürükleyerek bakışa düşer) |
| **Three.js Post-Processing** | Bloom + özel korku shader'ı (grain, bozulma, kromatik sapma) |
| **Gamepad API** | Oyun kolu kontrolleri |
| **Smily (kullanıcı modeli)** | Ana canavar: `assets/smily/smily.glb` (FBX'ten çevrildi, gömülü dokular + tek animasyon klibi) |
| **Quaternius Spider (CC0)** | Yedek canavar modeli ve animasyonları — https://quaternius.com/packs/easyenemy.html |
| **OpenGameArt sesleri (CC0)** | Ayak sesi, kalp, kapı, çığlık, fısıltı, yağmur/drone — `assets/sfx/LICENSES.md` |

Çok oyunculu (Photon) ve Steam entegrasyonu bu deneme sürümünde yok; oyun tek kişilik.

## Bonus: Unity Sürümleri

`unity-scripts/` klasöründe, aynı oyunun Unity karşılığı olan C# scriptleri hazır:

- `PlayerController.cs` — WASD + fare bakışı, koşma, head bob
- `FlashlightController.cs` — F ile fener, pil sistemi
- `MonsterAI.cs` — NavMesh ile devriye + görüş/duyma takibi
- `PagePickup.cs` — E ile sayfa toplama
- `GameManager.cs` — 5 sayfa, çıkış kapısı, kazanma/kaybetme

Kurulum adımları `unity-scripts/README.md` içinde.

## Dosyalar

```
korku-oyunu/
├── index.html          ← oyunun tamamı (yerel sunucuyla aç)
├── README.md           ← bu dosya
├── atmosfer-plani.md   ← korku/atmosfer tasarım notları
├── assets/
│   ├── smily/smily.glb ← ana canavar modeli (animasyonlu)
│   └── sfx/            ← hazır CC0 ses efektleri (+ LICENSES.md)
└── unity-scripts/      ← Unity C# scriptleri + kurulum rehberi
```
