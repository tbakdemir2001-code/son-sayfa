# Unity Korku Oyunu Scriptleri

Basit birinci sahis korku oyunu icin 5 C# scripti. Web versiyonuyla (Pointer Lock,
WASD, ayni tuslar ve mesafeler) ayni oynanis mantigini kullanir.

## Dosyalar

| Dosya | Atanacagi Obje | Gorevi |
|---|---|---|
| `PlayerController.cs` | Player | WASD + fare bakisi, Shift kosma, head bob |
| `FlashlightController.cs` | Kamera altindaki SpotLight objesi | F ile ac/kapa, pil ve titreme |
| `MonsterAI.cs` | Monster | Devriye, gorme/duyma, kovalamaca, jumpscare |
| `PagePickup.cs` | Her sayfa (5 adet) | E ile sayfa toplama |
| `GameManager.cs` | Bos GameManager objesi | Sayac, sure, kapi, kazanma/kaybetme |

> `GameEvents` sinifi ayri dosya degildir; `GameManager.cs` icinde durur.
> Scriptler birbirini bu static olaylar uzerinden bulur, Inspector'dan baglanti gerekmez.

## Kurulum

1. Unity'de bos bir sahne ac. **Player Settings > Player > Active Input Handling**
   alaninin `Both` veya `Old` oldugundan emin ol (scriptler eski Input sistemini kullanir).
2. Bu klasordeki 5 `.cs` dosyasini projenin `Assets` altina kopyala
   (orn. `Assets/Scripts/`). Baska bir sey kurmana gerek yok.
3. Asagidaki hiyerarsiyi kur.

## Hiyerarsi

```
GameManager                 <- GameManager.cs (bos obje)
Player                      <- PlayerController.cs + CharacterController, Tag: Player
  Main Camera               <- Camera + AudioListener
    Flashlight              <- Light (Spot) + FlashlightController.cs
Monster                     <- NavMeshAgent + Capsule Collider + MonsterAI.cs
Sayfa1 ... Sayfa5           <- ince kutu/plane + Collider(Is Trigger) + PagePickup.cs
CikisKapisi                 <- menteşeli bos obje (doorPivot), altinda kapi mesh'i
ExitPoint                   <- kapinin otesinde bos obje
YolNoktalari                <- bos objeler: Nokta1..Nokta4 (canavar devriyesi)
Zemin + Duvarlar
```

### 1. Player

- Bos obje ekle, adini `Player` yap, **Tag** alanina `Player` sec.
- `CharacterController` ekle: Height `1.8`, Radius `0.35`, Center `(0, 0.9, 0)`.
- `PlayerController.cs` ekle.
- Altina `Main Camera` ekle, Local Position `(0, 1.6, 0)` yap.
  (Head bob bu kamerayi oynatir; taban yukseklik script tarafindan otomatik alinir.)

### 2. Flashlight

- Kameranin altina bos obje ekle, adini `Flashlight` yap.
- `Light` ekle: Type `Spot`, Angle `60`, Range `12`, Intensity `3`.
- `FlashlightController.cs` ekle. `F` tusu acar/kapar; pil azalir, azalınca titrer,
  bitince kapanir ve kapaliyken yavas sarj olur.

### 3. Sayfalar (5 adet)

- Ince bir kutu (orn. olcek `0.3 x 0.4 x 0.02`) ekle, duvara/masaya yerlestir.
- Collider ekle ve **Is Trigger** kutusunu isaretle (script acmayi unutursa bile acar).
- `PagePickup.cs` ekle. Oyuncu yaklasip `E` ye basinca sayfa kaybolur, olay atilir.
- Istersen ekrandaki "[E] Sayfayi Al" yazisi (UI Text) icin `promptText` alanini doldur.

### 4. Monster

- Kapsul (Capsule) ekle, `NavMeshAgent` + `MonsterAI.cs` bagla.
- `player` alani bossa script `Player` etiketli objeyi kendisi bulur.
- `waypoints` alanina devriye noktalarini (bos objeler) sirayla surukle.
- **NavMesh pisirme:** Zemin ve duvarlari sec > pencere panelinde
  **Window > AI > Navigation** ac > **Bake**. Agent bu yuzeye basiliyken calisir.
- NavMesh pisirmek istemiyorsan `useSimpleMovement`i ac: canavar dogrudan
  oyuncuya yurur ama duvarlardan gecer (basit/hizli deneme icin).

### 5. GameManager ve Cikis Kapisi

- Bos obje ekle, adini `GameManager` yap, `GameManager.cs` bagla.
- **Kapi:** Mentesenin oldugu kenara bos bir obje koy (`doorPivot`), kapi kutusunu
  onun cocugu yapip yana kaydir (menteşe mantigi). Kapinin collider'ini `doorCollider`
  alanina surukle; acildiginda kapanir.
- Kapinin otesine bos `ExitPoint` koy. `doorPivot`, `doorCollider`, `exitPoint`
  alanlarini doldur. Oyuncu tum sayfalari toplayinca kapi acilir; ExitPoint
  mesafesine girince oyun kazanilir.
- Istersen UI: `collectedText` ("Sayfalar: 0/5"), `timerText`, `messageText` ve
  oyun sonu `endPanel` alanlarini doldur. Hepsi opsiyonel.
- Yeniden baslatmak icin bir butonun `OnClick` olayina `GameManager.RestartGame`
  baglayabilirsin.

## Tuslar

| Tus | Islev |
|---|---|
| WASD | Hareket |
| Fare | Etrafi gor (tiklayinca fare kilitlenir, Esc acar) |
| Shift | Kosma (canavar daha uzaktan duyar!) |
| Space | Ziplama |
| F | Fener ac/kapa |
| E | Sayfa toplama |

## Oynanis Akisi

```
Sayfa topla (E) -> PagePickup -> GameEvents.RaisePageCollected
  -> GameManager sayaci artirir
  -> 5 olunca OpenDoor(): kapi acilir, mesaj cikar
  -> oyuncu ExitPoint'e ulasir -> WinGame()

Canavar oyuncuyu gorur/duyar -> kovalar -> yakalarsa CatchPlayer()
  -> GameEvents.RaiseMonsterCaught -> GameManager.LoseGame()
```

## Web Versiyonuyla Eslesme

Ayni degerleri koru ki iki versiyon da ayni hissetsin:

- Oyuncu yurume `3.5`, kosma `6`
- Canavar devriye `1.8`, kovalamaca `4.3`
- Gorme mesafesi `15`, duyma yururken `6` / kosarken `12`
- Toplam sayfa `5`, tuslar: WASD + fare (Pointer Lock) + Shift + F + E

Web tarafinda fare kilidi tarayici Pointer Lock ile, Unity'de
`Cursor.lockState = Locked` ile saglanir.

## Sorun Giderme

- **Canavar hareket etmiyor:** NavMesh pisirildi mi? Agent zeminde mi?
  Olmadiysa `useSimpleMovement`i acip dene.
- **Sayfa toplanmiyor:** Collider `Is Trigger` mi? Player objesinin Tag'i
  `Player` mi? Oyunun `E` tusuyla ayni anda tetik bolgesinde misin?
- **Fare kilitlenmiyor:** Oyun penceresine tikla. Esc ile acilir, tiklayinca geri kilitlenir.
- **Kapi acilmiyor:** Sayfa sayisi Inspector'daki `totalPages` (5) ile ayni mi?
  `doorPivot` / `doorCollider` alanlari dolu mu?
- **Fener titriyor:** Pil bitiyor demektir. Kapatip beklemek sarj eder.
