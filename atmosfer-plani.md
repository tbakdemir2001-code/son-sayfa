# SON SAYFA — Atmosfer + Olay Tasarım Planı
Hedef: `index.html`'deki mevcut sistemlere oturan, dosya/kütüphane eklemeden
uygulanabilir atmosfer tasarımı. Her madde: **Tetiklenme / Etki / Performans**.

## 0. Dayanılacak mevcut sistemler
- Labirent 21×21 (`TILE=2`), `bfsDistances/bfsPath`, `hasLOS`, `worldToTile`: karoseçimi.
- Fener `SpotLight`+pil, canavarda `litSlow` hesabı: sanity "bakma" şartı.
- Canavar AI (BFS kovalamaca, ışınlanma, `startJumpscare`); WebAudio `masterGain`,
  drone/rüzgâr ambient, `playWhisper(pan)`, kalp atışı: ses zinciri.
- `flickerLights[]` (yalnız `i===1` arızalı), toz `Points`(900), `FogExp2(.045)`;
  CSS `#filmGrain/#vignette/#dangerVignette`, `shakeAmt`.
- Refactor: `buildWorld`'deki yerel `floors` → global `floorTiles`;
  `updateMonster`'daki `litSlow/tLen` → global `monsterLit, monsterDist`.

## 1. "Gölge İzleyici" olayı
Koridor sonunda beliren sessiz siluet; bakıp yaklaşınca kaybolur. Gerçek canavardan
ayrı, zararsız gösteridir. Model: canavar klonu değil, tek `PlaneGeometry(.9,2.3)` +
canvas siluet (siyah kafa/gövde, parçalı alt kenar), `MeshBasicMaterial` gölgesiz,
her kare oyuncuya yaw-billboard.
```pseudo
// 0.25 Hz kontrol; durum: idle → visible → dissolving → idle
if (idle && elapsed>watcher.nextAt && şartlarUygun) {
  dmap = bfsDistances(playerTile)                    // 1 sn cache
  cand = floorTiles.filter(t => dmap[t] in [4,6]     // 8–12 m
     && hasLOS(player.pos, world(t))                 // düz koridor sonu
     && canavara uzaklık > 6 karo)
  kenar = cand.filter(t => dot(fwd,t) in (-.3,.85))  // tam merkeze DEĞİL kenara
  watcher.place(rastgele(kenar || cand)); state=visible; fade=0; spawnT=elapsed
}
if (visible) {
  fade = min(.88, fade+dt*1.2)                       // ~.8 sn belirme
  bakıyor = dot(fwd, watcher) > .96
  if (bakıyor ? bakışSüresi+=dt : bakışSüresi=0, bakışSüresi>.55) dissolve()
  if (dist(player,watcher) < 3.2) dissolve()
  // Yan bakarken sinsi yaklaşma:
  if (!bakıyor && elapsed-spawnT>4 && her 4 sn'de bir)
     bfsPath ile oyuncuya 1 karo yaklaştır
  if (elapsed-spawnT > 13) dissolve()                // maks ömür
}
dissolve: opacity *= 1-dt*7; bitince gizle; playWhisper(yönPan); sanity -= 6
```
**Tetiklenme:** `nextAt = elapsed+rand(28,60)`; sayfa başına −6 sn, KÂBUS −10 sn.
Şart: canavar >12 m, son jumpscare/olay 20 sn önce, oyuncu aynı karoda 25 sn'den
az (yeni koridor şansı artırır). Ses: belirirken ambient 1 sn %70'e iner, ayak yok.
**Etki:** "Vardı sanki" belirsizliği; bakmak güvenli ama akıl götürür (§3),
oyuncuyu koridora kilitler/ilerlemeye zorlar.
**Performans:** 1 saydam plane, ışık/gölge yok; BFS `updateMonster` cache'iyle
paylaşılır, seçim 0.25 Hz. Maliyet ~sıfır.

## 2. Ortam "events" director'ı
Bağımsız sayaçlar yerine tek zamanlayıcı; olaylar üst üste binmez, bağlama göre seçilir.
```pseudo
director = { nextAt:14 }; cooldowns = {}
function updateDirector() {                          // her kare çağır, içinde erken çık
  if (state!='playing' || elapsed<director.nextAt) return
  ctx = { monsterDist, watcherActive, sanity, pagesCollected }
  ev = ağırlıklıSeç([   // ağırlık şart yoksa 0; cooldown'daki elenir
    {tip:'doorSlam',  w: monsterDist>7 ? 3 : 0},     // uzaktan kapı çarpması
    {tip:'metalDrag', w: 2},                          // metal sürtmesi
    {tip:'blackout',  w: 2},                          // toplu ışık titremesi
    {tip:'silence',   w: 2},                          // ani sessizlik
    {tip:'drip',      w: 1.5}, {tip:'knock3', w: sanity<45 ? 2 : 1}])
  if (monsterDist<6) ev = sadece('silence'|'drip')   // yakındayken diğerleri yok
  if (!watcherActive) runEvent(ev.tip, ctx)          // izleyici varken hiçbiri
  director.nextAt = elapsed + rand(13,26)
     * (kabus?.7:1) * (1-pagesCollected*.07); cooldowns[ev.tip]=elapsed+45
}
```
Olay tarifleri (mevcut WebAudio yardımcılarıyla):
- **Kapı:** BFS 7–13 karo uzakta LOS'suz karo; 65 Hz thump + lowpass(.18k) noise,
  pan = göreli açının sin'i, vol mesafe tersi. Duvar arkası = belirsizlik.
- **Metal:** bandpass noise (Q≈8, 900→1600 Hz) + 2.2k `sawtooth` cırtı, .7 sn.
- **Blackout:** `blackoutUntil=elapsed+rand(1.4,3)`; tüm `flickerLights` + `exitLight`
  aynı zarfla söner-titrer. Tek arızalı lambadan çok daha korkutucu.
- **Sessizlik:** `ambGain→0` (.4 sn), 2–4 sn tut, geri (1.2 sn) + tek damla.
- **Tıkırtı×3:** .35 sn arayla aynı vuruş, sabit pan; sonrası keskin sessizlik.
**Tetiklenme:** Yukarıdaki sayaç; ilk olay 14 sn sonra (oyuncu yerleşsin).
**Etki:** Tehdit/bilgi yok; her ses tehlike sanılır, oyuncu yön/pil kararını erteler.
**Performans:** Olay başına ≤6 tek-seferlik düğüm, tek karoseçimi; yeni ışık yok.

## 3. Akıl sağlığı (sanity)
`sanity=100`, HUD'da AKIL barı. Ölüm sebebi değil, bozucu; 0'da ceza uygulanır.
**Tetiklenme:** Sürekli; aşağıdaki oranlarla karanlık/bakış doldukça azalır.
```pseudo
// lit her .25 sn'de: fener açık&&pil>0 || çalışan lamba <5 m
if (!lit) sanity -= 1.4*dt                            // karanlık
if (monsterLit && monsterDist<16)
  sanity -= (10-monsterDist*.4)*dt                    // canavara bakmak
if (watcherVisible) sanity -= 6*dt
if (lit) sanity += 2*dt                               // ışıkta toparlanma
sanity = clamp(sanity,0,100)
```
| Sanity | Etki (mevcut kancalarla) |
|---|---|
| 70–100 | Normal |
| 40–70 | Fısıltı aralığı yarıya; `#filmGrain` .05→.12; `shakeAmt≥.04` mikro titreme |
| 20–40 | §6 grain/CA artar; sağlıklı pilde bile fener titrer; hareketli sahte fısıltı |
| <20 | Sahte izleyici: görüş kenarında %35 opacity .4 sn (gerçek spawn değil); arkadan sahte ayak sesi |
| 0 | 1.5 sn blackout + sting, sanity=35, canavar anında repath (ceza budur) |

**Haplar:** Pil deseninde `buildWorld`'e: BFS>5 karolarda 4 kehribar silindir
(emissive .7), üzerinden geçince `sanity=min(100,+45)`, grup silinir, alçak ses.
**Etki:** Fener kapatmak pil saklar akıl götürür; canavara bakmak yavaşlatır
(`litSlow`) akıl götürür — güvenli seçimin bedeli olur.
**Performans:** Karede 3 aritmetik; ışık mesafesi .25 Hz'de 6 kontrol.

## 4. Sis katmanları (yerde sürünen)
`FogExp2` uzaklığı kapatıyor; eksik yakın/yer sisi. İpucu: tozda kullanılan
soft-radial canvas'ın çok-lekeli büyüğü.
- **Katman A (ana):** 36 yatay plane (2.6–3.6 m, `rot.x=-π/2`, y=.10–.32),
  `MeshBasicMaterial{map, transparent, opacity:.10, depthWrite:false, color:0x9aa3ad}`.
  Konum rastgele `floorTiles` merkezi (±.4); boyut `<TILE*1.8` duvar kesmesini önler.
  Animasyon: `pos.x+=sin(t*.05+phase)*.3*dt`, `rotation.z+=dt*.02`.
- **Katman B (hacim):** 14 `Sprite`, `scale(3–4.5, 1–1.6)`, y≈.45, opacity .06;
  oyuncudan >22 m uzaklaşırsa 10–18 m çevresindeki karoya fade'le ışınlan.
- Yoğunluk: `opacity=base+pagesCollected*.015`; blackout'ta +.05, sanity<40'ta hafif +.
**Tetiklenme:** Sürekli açık; yoğunluk yukarıdaki çarpanlarla.
**Etki:** Hüzme sisin içinden geçerken katman hissi, ayak bileğinde sürünen
beyazlık — "içimden bir şey geçti" belirsizliği.
**Performans:** Risk overdraw. Boyut/adet sınırlı, gölge yok; kan lekelerinden
sonra `renderOrder=2`. Mobilde yarı adet (18 plane+7 sprite).

## 5. Ses tasarımı yükseltmesi
Zincir: `kaynak → bus → masterGain → compressor → destination`, yan dalda reverb.
```pseudo
// initAudio'da bir kez, paylaşılan tek convolver:
makeImpulse(dur=2.8, decay=2.6): 2 kanal noise * (1-i/n)^decay  // boğuk hol hissi
convolver.buffer=impulse; wetGain(.35): convolver→wet→master
send: sfxGain→master (dry) VE sfxGain→sendGain→convolver; ambGain hafif send
master→DynamicsCompressor(-12dB, ratio 12)→destination  // jumpscare kırpmasını önle
// tone/footstep/whisper: master yerine sfxGain + {pan, send} parametresi
```
- **Send seviyesi:** uzak kapı/metal .8, adım .15, fısıltı .5, jumpscare 0 (kuru/yakın).
- **Hareketli fısıltı:** `playMovingWhisper(açı)` — 3–5 sn noise loop, bandpass
  frekansı LFO'yla dalgalanır, `StereoPanner.pan.linearRamp` −.9→+.9 ile
  arkadan geçer, gain hece ritminde (4–6 tepecik, .2–.4 sn) pulselenir.
  `nextWhisper` aynen kalır; aralık sanity ile ölçeklenir (§3).
- **Katmanlı jumpscare** (`startJumpscare` revize): canavar <1.6 m görününce
  önce .3 sn `ambGain→0`; t=0 subDrop sine 120→30 Hz (.6 vol, kuru), t=.08
  mevcut `playScreech` (pan taraması ekle), t=.20 metalClang (220 Hz square +
  bandpass 2500 noise, send .9), t=.45 hızlı hareketli fısıltı, t=.60 `playSting`.
**Tetiklenme:** Convolver/bus kurulumu `initAudio`'da bir kez; katmanlar her
seste send seviyesine, jumpscare katmanları yukarıdaki t= zamanlarına göre.
**Etki:** Koridor boyutu kulaktan bilinir; hareketli fısıltı "etrafımda
dolaşıyor", jumpscare tek çığlık yerine bedensel darbe olur.
**Performans:** Tek paylaşılan convolver, impulse tek üretim (~3 sn×2 kanal).
Mobilde impulse 1.8 sn, wet .25. Olay başına 2–4 düğüm.

## 6. Post-processing (bloom + grain + kromatik bozulma)
```json
// importmap'e ek: "three/addons/": "https://cdn.jsdelivr.net/npm/three@0.160.0/examples/jsm/"
```
```pseudo
import EffectComposer, RenderPass, UnrealBloomPass, ShaderPass, OutputPass
  // 'three/addons/postprocessing/*.js'
composer = new EffectComposer(renderer)
composer.addPass(new RenderPass(scene,camera))
bloom = new UnrealBloomPass(Vector2(w/2,h/2), .3, .6, .72) // yarı çözünürlük
composer.addPass(bloom)
horrorPass = new ShaderPass(horrorShader)  // TEK pass: grain+CA+vinyet
  // uniforms: tDiffuse,time,grain,ca,vig; fragment: merkezden uzaklaştıkça
  // R/B kaydır (CA), hash(uv+time) grain, radyal vinyet
composer.addPass(horrorPass); composer.addPass(new OutputPass())
// resize: composer.setSize + bloom.setSize(w/2,h/2)
// animate() ve menuCam'daki renderer.render → composerRender() (fallback'li)
```
**Tetiklenme / Şiddet** (hedefe lerp, ani zıplama yok): keşif bloom .25/grain .04/CA .0008;
`danger>.5` → .35/.08/.0025; izleyici/blackout → .15/.12/.004;
sanity<40 → grain+CA nabızlı artar; jumpscare → .8/.25/.012 (süreyle sön);
kazanma → .5/.02/0. Bloom eşik üstü emissive'leri parlatır: sayfa(.55),
pil(.9), hap(.7), lamba camı, çıkış tabelası. Duvar hot-spot'u parlarsa
eşik .72→.85. CSS grain/vinyet bu pass açıkken kapatılır (çift efekt olmasın),
composer kurulamazsa CSS yedek kalır.
**Etki:** Grain "kayıt" hissi, CA tehlike anında görüntüyü bozar; oyuncu
bozulmayı danger/sanity göstergesi gibi okumayı öğrenir.
**Performans:** En pahalı madde. `setPixelRatio(min(dpr,1.5))`; mobilde bloom
kapalı yalnız özel pass (1 tam-ekran geçiş); MSAA `samples:4` yalnızca masaüstü.

## Uygulama sırası
1. §5 ses (temel) → 2. §2 director → 3. §1 izleyici → 4. §3 sanity+hap →
5. §4 sis → 6. §6 post (ayrı FPS testi, mobil bloom kontrolü).
Test: menü→Fener→sayfa→canavara bak akışı elle; debug kancası
(`wakeMonster`, `teleportPlayerNearPage`) izleyici/sanity doğrulamasında kullanılır.
