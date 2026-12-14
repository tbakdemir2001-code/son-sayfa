RAKE - Three.js GLB
====================
Dosya : assets/rake/rake.glb (3.471.504 bayt, ~3.31 MB)
Kaynak: Downloads/the-rake/source/rake remake fingers.fbx (binary FBX, 4.869.436 bayt)
        -> FBX2glTF 0.9.7 (GitHub release, --binary --pbr-metallic-roughness)
        -> tum dokular PIL ile 1024px'e kucultulup stage'e kondu (FBX'in bekledigi
           goreli isimlerle), GLB uretildi, pygltflib + three@0.160.0 (Node) ile dogrulandi.
        -> FBX'te referansli olmayan Normal + Roughness sonradan GLB'ye gomuldu
           (bkz. DOKULAR). metallicFactor 0.4 (FBX2glTF sezgisi) -> 0.0 yapildi (deri/dis).

ANIMASYON KIPLERI (34 klip, hepsi 24 fps, LINEAR)
------------------------------------------------
Kullanilabilir klipler (sure > 0 sn) - tam isimler:
  'metarig|attack1'       5.5417 sn, 41 kanal, 134 key
  'metarig|attack2'       4.6250 sn, 38 kanal, 112 key
  'metarig|getup1'        1.6250 sn, 41 kanal,  40 key
  'metarig|getup2'        0.9583 sn, 41 kanal,  24 key
  'metarig|getup3'        1.4167 sn, 41 kanal,  35 key
  'metarig|idle'          0.9583 sn, 41 kanal,  24 key  (egik/crouch idle)
  'metarig|idle standing' 3.9583 sn, 41 kanal,  96 key
  'metarig|run'           0.6250 sn, 28 kanal,  16 key  (bkz. not)
  'metarig|screech'       2.9167 sn, 41 kanal,  71 key
  'metarig|search'        3.8333 sn, 41 kanal,  93 key
  'metarig|standing run'  0.6250 sn, 41 kanal,  16 key
  'metarig|walk'          0.9583 sn, 41 kanal,  24 key

Sifir sureli stub klipler (GLB'de duruyor, OYNATMA): tumu tek-key (1 key, 0.0000 sn):
  'metarig|ref' (41 kanal, tek key - dik referans pozu, animasyon degil),
  'metarig|bodyAction', 'metarig|EmptyAction', 'metarig|EmptyAction.001',
  'metarig|eyesAction', 'metarig|lowerteethAction', 'metarig|upperteethAction',
  eyes|bodyAction, eyes|EmptyAction, eyes|EmptyAction.001,
  eyes|lowerteethAction, eyes|upperteethAction,
  lowerteeth|bodyAction, lowerteeth|EmptyAction, lowerteeth|EmptyAction.001,
  lowerteeth|eyesAction, lowerteeth|upperteethAction,
  upperteeth|bodyAction, upperteeth|EmptyAction, upperteeth|EmptyAction.001,
  upperteeth|eyesAction, upperteeth|lowerteethAction
  -> isimde '|' var; find('idle') gibi aramalar 'metarig|idle standing' ile de eslesir.
     Tam isimle (gltf.animations.find(a => a.name === 'metarig|walk')) sec.

Hareket notlari:
  - 41 kanalli klipler: spine (translation TEK kanal) + 40 kemik rotation.
    Kemikler: spine, spine.001-005, head, jaw, shoulder.L/R, upper_arm.L/R,
    forearm.L/R, hand.L/R, thumb.L/R, parmaklar (ring/middle/index/pinky 1+2, L/R),
    thigh.L/R, shin.L/R, foot.L/R. toe.L/R bu kliplerde key'li DEGIL (bind'de sabit).
  - 'metarig|run' sadece 28 kanal: spine translation YOK, toe'lar yok, bazi parmaklar
    yok (thumb.L, ring2.L, middle2.L, index2.L, pinky2.L vb.) -> o kemikler bind pozunda kalir.
  - 'metarig|attack2' 38 kanal (spine translation yok, spine.004/spine.005 yok).
  - Hepsi YERINDE (in-place): spine translation neredeyse sabit; walk/run kok hareketi YOK.
    Karakteri kodun tasimasi gerekir. eyes/upperteeth/lowerteeth mesh dugumleri
    animasyonda key'li degil; head/jaw kemigine cocuk olduklarindan onlarla hareket eder.

KEMIKLER / JOINTLER (42 adet, 1 skin)
-------------------------------------
GLB'deki joint isimleri (tam):
  spine, spine.001, spine.002, spine.003, spine.004, spine.005, head, jaw,
  shoulder.L, upper_arm.L, forearm.L, hand.L, thumb.L,
  ring1.L, ring2.L, middle1.L, middle2.L, index1.L, index2.L, pinky1.L, pinky2.L,
  shoulder.R, upper_arm.R, forearm.R, hand.R, thumb.R,
  ring1.R, ring2.R, middle1.R, middle2.R, index1.R, index2.R, pinky1.R, pinky2.R,
  thigh.L, shin.L, foot.L, toe.L, thigh.R, shin.R, foot.R, toe.R
ONEMLI: Three.js GLTFLoader (r160) '.' karakterini siler; calisma zamaninda isimler:
  spine001...spine005, shoulderL/R, upper_armL/R, forearmL/R, handL/R, thumbL/R,
  ring1L, ring2L, middle1L, ..., thighL/R, shinL/R, footL/R, toeL/R olur.
  getObjectByName('thigh.L') CALISMAZ; 'thighL' kullan (veya skeleton.bones sirasiyla calis).

DOKULAR (gomulu)
----------------
  lambert1_Base_Color4.jpg  232.517 B 1024 JPEG -> body (lambert1) baseColor
  lambert1_Base_Color3.jpg  128.141 B 1024 JPEG -> upper/lowerteeth baseColor
                            (Base_Color3, Base_Color4'un ayni atlasin ~0.46x koyu hali; FBX'teki atama korundu)
  lambert1_Normal_OpenGL.png 2.189.829 B 1024 PNG -> body + teeth normalMap (OpenGL, texCoord 0)
  lambert1_Roughness.png       2.386 B 1024 PNG -> body + teeth metallicRoughness (G)
                            (kaynak PNG zaten tek deger: 99/255 = 0.388; metallicFactor=0 oldugu icin B kanali onemsiz)
  Eyes: FBX'teki 'rake.png' dokusu eksik (FBX2glTF 1x1 sari placeholder uretmisti).
        Eyes mesh'inin tum UV'leri (0,1) tek noktasinda oldugu icin doku yalnizca tek renk gibi davranir;
        eyes materyali Base_Color4 dokusune baglandi (~220 acik gri texel). Normal/Roughness eyes'a uygulanmadi
        (eyes roughnessFactor=0.388 sabit).
  Tum materyallerde metallicFactor=0.0.

MODEL
-----
  - 4 mesh, 4 materyal: body (skinned, 4.460 vertex / 7.455 ucgen, lambert1),
    eyes (288 v / 568 ucg, Material.001), upperteeth (107 v / 121 ucg, lambert1.001),
    lowerteeth (107 v / 121 ucg, Material.002). Eyes/teeth skin'siz, head/jaw'a asili.
  - Kok scale: body dugumunde scale=99.984, metarig dugumunde scale=641.064 (FBX'ten).
    Kaldirma; boyutu skinned bbox ile normalize et.

BOYUTLAR (Three.js r160 ile olculdu, skinned vertex dunya bbox'i)
----------------------------------------------------------------
  Bind poz (klip oynatilmazsa gorunen egik poz): 5.390 (X) x 6.247 (Y) x 12.958 (Z), minY=0.198
    min=(-2.287, 0.198, -4.438)  max=(3.103, 6.445, 8.520)
  'metarig|ref' pozu (dik referans poz = gercek boy): 8.006 x 12.193 x 1.958, minY=0.015
    -> karakter boyu GLB birimiyle 12.193. Hedef boya ornek: 2.0 m icin olcek = 2.0/12.193 = 0.164.
  Poz ornekleri (skinned bbox yuksekligi / minY): idle Y=4.563 minY=-0.235,
    idle standing Y=7.182 minY=-0.145, walk@0.24s Y=5.854 minY=-1.340, run@0.15s Y=6.947 minY=0.298.
    -> minY poza gore degisir; yere oturtmayi klibi oynatip olcerek yap.
  Box3.setFromObject(bind'de) r160'da dogru bind bbox'ini verir ama animasyon sirasinda guncellenmez;
    pozlu olcum icin mixer.setTime sonrasi skinned.getVertexPosition ile yeniden hesapla.

BAKIS YON: +Z (ileriye)
------------------------
  Kanit (bind/skinned dunya uzayinda): eyes merkez - head joint = (+0.11, +0.32, +0.70);
  upperteeth merkez - head = (+0.10, -0.07, +0.70); gozler/disler +Z baskin sekilde onde.
  Ref pozunda da eyes-head = (-0.23, +0.51, +0.59) -> +Z. Goz/dis mesh'leri +Z tarafinda.
  Karakteri +Z'ye cevirip yaw hesapla (ornek: yon vektor hedef-basta ise yaw=Math.atan2(dx,dz)).

THREE.JS (0.160) YUKLEME
------------------------
  import { GLTFLoader } from 'three/addons/loaders/GLTFLoader.js';
  const gltf = await new GLTFLoader().loadAsync('assets/rake/rake.glb');
  const mixer = new THREE.AnimationMixer(gltf.scene);
  const clip = gltf.animations.find(a => a.name === 'metarig|idle');
  const action = mixer.clipAction(clip); action.play();
  // boyutu 'ref' pozunun yuksekligi (12.193 birim) uzerinden normalize et; Box3'e guvenme.
