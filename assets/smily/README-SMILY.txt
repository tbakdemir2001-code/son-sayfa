SMILY - Three.js GLB
====================
Dosya : assets/smily/smily.glb (4.020.904 bayt, ~3.83 MB)
Kaynak: Downloads/smily-horror-monster/source/shia lebeuofsf.fbx (binary FBX 7.4)
        -> FBX2glTF ile GLB'ye cevridi, tum dokular 1024px'e kucultulup gomuldu.
        -> Blender FBX'inde referansli olmayan Mixed_AO + Roughness da eklendi.

ANIMASYON (tek klip)
--------------------
gltf.animations[0]  adi tam olarak: 'Armature|ArmatureAction'
  - sure: 3.25 sn, 79 key (24 fps), LINEAR
  - hareket eden kemikler (15): head(rot), jaw(trans+rot),
    shoulder.L/R, Arm.L/R, Forearm.L/R, Hand.L/R,
    Hip.L/R, leg.L/R, sheen.L/R (rot)
  - spinebase/belly/chest/neck, parmaklar, foot/toes bu klipte SABIT
    (FBX'te de ovle key'lenmis; idle/walk/run/attack diye ayri klip YOK)
  - isim icinde '|' var; find('idle'/'walk'...) eslesmez -> animations[0] kullan
  - FBX'teki 'Armature|CameraAction' (tum iskeleti hareket ettiren kamera
    animasyonu) GLB'den cikarildi.

DOKULAR (gomulu, hepsi 1024x1024 PNG)
-------------------------------------
  Material.001_Base_Color.png       842.431 B  -> baseColor
  Material.001_Normal_OpenGL.png  1.476.218 B  -> normalMap (OpenGL)
  Material.001_Mixed_AO.png         386.223 B  -> aoMap (occlusion, texCoord 0)
  Material.001_Roughness.png        389.136 B  -> roughnessMap (metallicRoughness G)
  Scattering gomulmedi (glTF'de karsiligi yok).

MODEL
-----
  - 1 mesh (Plane.001), 13.205 vertex, 23.820 ucgen, 45 kemik, skin'li
  - Kok dugumlerde scale=100 var (FBX'ten); kaldirma, boyutu normalize et:
    bind-pose dunya boyutu yaklasik 0.79 x 1.14 (Y) x 1.18 m, minY ~ -0.19 m
  - Material.001 Phong->PBR: metallicFactor=0.0 (deri), roughness dokudan

THREE.JS (0.160) YUKLEME
------------------------
  import { GLTFLoader } from 'three/addons/loaders/GLTFLoader.js';
  const gltf = await new GLTFLoader().loadAsync('assets/smily/smily.glb');
  const mixer = new THREE.AnimationMixer(gltf.scene);
  const action = mixer.clipAction(gltf.animations[0]); // 3.25 sn, LoopRepeat varsayilan
  action.play();
  // boyutu orumcek kodundaki gibi skinned bounding-sphere ile normalize et
  // (Box3 kullanma: kok scale 100 yuzunden yanlis sonuc verir)
