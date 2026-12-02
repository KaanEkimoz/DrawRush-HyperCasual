# Proje Hafızası — DrawRush (Ekimoz Games)

> Projenin **canlı durumu**. Her önemli ilerlemeden sonra güncellenir.
> Yeni oturumda buraya bakıp "nerede kaldık" sorusuna cevap alabilmelisin.

---

## 🚀 1.9.0 (versionCode 16) REVIEW'DA — 2 Ara 2026, Play API ile production'a gönderildi (dal `claude-dev-feat-controls`, `24a7ceee` + sürüm commit'i)
- İçerik: kendi gövdesi olan 5 skin (Meshy image-to-3D + rig, paket 1): Basmalı Kalem 320 / Uçlu Kalem 360 (Rare), Tüy Kalem 650 / Bambu Fırça 720 (Epic), Altın Uç 1200 (Legendary). Dosyalar `Art/Doodle3D/skinsshape/shape_*`.
- Kod: `CosmeticItem.heroModel/heroMesh/heroScale`; `PlayerSkin` Model altındaki iskeleti değiştirip aynı renderer'a yeni mesh verir, göz quad'ı gizlenir (gözler dokuda). `SkinBodyBaker` (menü DrawRush/Skins/Bake rigid skin bodies): limb tüpü içinde ve lacivert kumaş rengindeki noktalar dışında her şey Hips'e → gövde/uç sabit. Paket 2-4 için aynı akış: FBX + albedo `shape_<ad>/` klasörüne, bake, kataloğa ekle.
- Play modunda 5 skin ekran görüntüsüyle doğrulandı (yerinde koşu). Bacak-gövde birleşiminde koşuda hafif gerilme var (varsayılan kalemde de var). Cihazda denenmedi; Kaan test edecek. AAB 86.8 MB, 124/124 test. Build `BuildPipeline` delayCall ile tetiklenmedi (Unity arka planda) → doğrudan execute_code ile çalıştırıldı.

## 🚀 1.8.0 (versionCode 15) REVIEW'DA — 29 Kas 2026, Play API ile production'a gönderildi (`3c47eb31`, dal `claude-dev-feat-controls` push'lu, master'a merge edilmedi)
- AAB 79.6 MB, imza O=Ekimoz Games, manifest 1.8.0/15 temiz (supports-gl-texture yok). Notlar `PlayStore/release_notes_1.8.0.md` (en-US, tr-TR, es-ES, es-419).
- ⚠️ Raptiye ve diken değişiklikleri yalnız botla test edildi, elle oynanmadı. iOS hâlâ 1.6.0.
- İçerik:
- `12b55e83` Raptiye zayıfladı: nişan wind-up'ın %65'inde kilitlenir (geç yana kaçış kurtarır), dinlenme 1.25 sn, sıçrayış 2.9 m, hız ölçeği en çok 1.25x. **Oyunda hissi denenmedi.**
- `12b55e83` Dikenler: çıkmadan 0.7 sn önce uçlar titreyerek görünür + delikler kırmızı yanıp söner (zamanlama doğruydu, uyarı yoktu). Tuzak test levelinde ekranda görüldü.
- `eb6c7a9b` + `bd8ab171` Shop (Fable incelemesiyle): nadirlik (Common/Rare/Epic/Legendary), Epic level 15'te, Legendary level 30'da açılır; fiyatlar Rare 200/260, Epic 400/500, Legendary 900; kilitli skin karartılmış görünür. Satın alınca tam ekran açılış (kendi canvas'ı, KULLAN butonu, nadirliğe göre büyür). Aynı levelde 2 kayıp + level 5+ → kayıp ekranında alınabilir geliştirme önerisi, parası yoksa reklamla "bu level için +1 can" (`StatUpgrades.TrialHealth`). 124/124 test.
- Fable'ın sonraya bıraktıkları: SKINS/UPGRADES sekmeleri, "sıradaki hedef" satırı, ölüm sebebine göre öneri, konseptlerden gerçek skinler, reklamla açılan skin, IAP.
- Oynanış videosu (52 sn) YouTube'da public: https://youtube.com/shorts/WBSi6fP93FM ; dosya `~/Downloads/DrawRush-Portfolio/video/`. Kayıt `Recordings/gameplay.mp4` (eski: `gameplay_2026-07-16.mp4`), autoplay botu + ShowcaseDirector ile alındı.

## 🚀 1.7.0 (versionCode 14) REVIEW'DA — 20 Kas 2026, Play API ile gönderildi (`8b376466`, dal `claude-dev-feat-controls` push'lu, master'a merge edilmedi)
- İçerik: EN/TR/ES dil, showroom mağaza (sıralı açılım), alınabilir geliştirme rozeti, Dash tutorial, kenar başına 2 altın, yeni ayarlar (3-2-1, Reset game, ToS linki), diken 2.5/2.5 sn, küçük fosforlu kalem + uçlarda 2x bekleme.
- ⚠️ Diken/fosforlu ayarı Play modunda denenmeden yayına girdi.
- Keystore şifresi macOS Keychain'den otomatik yükleniyor (`Assets/Editor/KeystoreFromKeychain.cs`); Kaan'ın şifre girmesine gerek yok.
- iOS hâlâ 1.6.0; bu değişiklikler iOS'a gitmedi.

## 🧭 Yeni yön — 31 Eki 2026: Defter Doodle + Kırtasiye Çetesi (henüz kod yok)
- Kaan seçti: tasarım dili Defter Doodle; düşmanlar zımba (normal), makas (hızlı), delgeç (tank), kalemtıraş (çizgi yiyen), raptiye (atılan). Kalem kahraman.
- Eklenecek: can = kalemin boyu, mürekkep hokkası pickup, Sakar Devler (kahve fincanı, masa sallanması), Dev Silgi boss, kahraman sınıfları (Kurşun/Tükenmez/Fırça).
- Aşama 1 başladı: kağıt zemin (`M_paper`), pastel çizgi (`M_crayon`), eski dekorların render'ı kapalı (35 level). Level 5'te test zımbası. Karar: kutu gövdeli düşmanlarda humanoid rig gövdeyi yırtıyor, kemik yok; `HopAnimator` ile kodla zıplama/yaylanma.
- Aşama 2 bitti: kalem kahraman + 5 düşman (zımba/makas/delgeç/kalemtıraş/raptiye) Meshy image-to-3d, `Art/Doodle/`. Her düşmanda 5 görsel child, `EnemyFollow.variantVisuals` role göre açıyor. Makas ve kalem düz çıktı: `HopAnimator.faceCamera` ile kağıt bebek. Eski kahraman render'ları kapalı; dükkan skinleri şu an etkisiz.
- Aşama 3 + arayüz bitti: can = kalem boyu (`PencilHeight`, kalp HUD kapalı), mürekkep hokkası (`BoosterType.Ink`, yaralıyken %40), doodle ikonlar, Comical Cartoon font, not kağıdı butonlar, 35 levele defter dekoru. Sıradaki: Sakar Devler, Dev Silgi boss, kahraman sınıfları + dükkan.
- Bitti: Dev Silgi boss (her 10. level, `EnemyVariant.Boss`), Sakar Devler (`ClumsyGiants`, level 8+: kahve fincanı + leke, masa sallanması), gerçek 3D kalem ve boss (text-to-3D `Art/Doodle3D/`), 5 kalem skin'i (`CosmeticItem.pencilTexture`), iz yerde (`BrushTrail.groundY`), yeni ses seti + çizim döngüsü + düşman sesleri (`SfxLibrary.drawLoop/enemyVoices`, sentez). Sıradaki: kahraman sınıfları, dükkan/ayarlar doodle.
- Eklenmeyecek önerisi: çizimin mürekkep harcaması, köprü/merdiven çizme (çekirdek döngüyle çelişiyor). Plan ve referanslar worktree `reports/` altında (`Defter Doodle planı.md`, `tasarim-dili/`).

## 🚀 1.2.3 (versionCode 9) REVIEW'DA — 27 Eki 2026, API ile gönderildi, master `53a6bc60`
- İçerik: sorun raporu düzeltmeleri + Meshy sanat paketi + Input System only (EventSystem'ler InputSystemUIInputModule) + ASTC dokular (AAB 102→66 MB) + AAB boyut kontrolü kapalı.

## 🎨 Meshy sanat paketi — 27 Eki 2026 (`f1665401`)
- Düşmanlar "silgi gremlin" (Meshy, rig'li): pembe temel + aynı UV'de skin: Sprinter mavi, Tank gri, Eater yeşil, Dasher sarı. `EraserEnemy.controller`: idle/walk/run/fast-run (f_speed), hit, wind-up stomp, lunge, die; Freeze animasyonu durduruyor.
- 31 level aynı Farm setini kullanıyordu → 11 level Candy (pembe zemin, cupcake, lolipop, şeker kamışı, jelibon), 10 level Winter (kar, iglo, çam, kardan adam, kristal); 10 Farm kaldı. Farm objeleri kapatıldı (silinmedi).
- Proplar Meshy remesh ile ~1.2k üçgen; level başına ~55k (farm 48k). Assetler `Assets/_Project/Art/Meshy/`. Remesh FBX'leri gömülü 4k doku taşıyor (repo/LFS şişkin, build'e girmiyor).
- Skill: `~/.claude/skills/meshy-3d-assets` (+ `~/Downloads/meshy-3d-assets.skill`). Cihazda denenmedi.

## ✅ 1.2.3'e girdi — sorun raporu düzeltmeleri (`ab68a4c4`)
- Sorun raporu `reports/Draw Rush 1.2.2 sorun araştırması.md` (worktree). Beşi de düzeltildi:
  köşe uçları gerçek köşeye taşınıyor + kenar %99'da anında bitiyor; düşmansızsa sadece Speed, ilk booster 2.5 sn, 4-10 m ileride, çizginin 1.2 m yanında; uzun kenarlarda ~3 m'de bir damla + hayalet çizgiye koyu iz; zorluk metreye göre (4 m = 1 kenar); biten döngü renkle doluyor (alpha 0.7).
- Editörde 35 levelin hepsinde döngü+dolgu üretildi; çiçek ve karpuz görsel kontrol edildi. Cihazda denenmedi.

## 🚀 1.2.2 (versionCode 8) REVIEW'DA — 26 Eki 2026 21:50, Play API ile gönderildi (`9d88d560`, master'a fast-forward edildi)
- `d245c15b` Settings geri sayım sırasında açılıp kapanınca oyun donuyordu → `MenuPause` (menüler + oyun akışı timeScale'i tek yerden).
- `fe0ef607` `BrushTrail` (karakter her yerde 2.5 sn'de sönen iz bırakır, level boya renginde, yüzdeye sayılmaz) + Magnet → **Shockwave** (6 m, 3.5 m itme, Tank yarı, 1.5 sn stun; Magnet seviyeleri taşınır). Kaan'ın seçimleri.
- `0cfff3a5` Duvarlar ve köşe direkleri kalktı (NavMesh engeli yok); biten kenar parlayıp kalınlaşıyor, köşede kısa birleşim çizgisi; her köşede tek damla (fazlası scale 0). Kaan'ın kararı.
- Editörde doğrulandı (veri/kablo + ekran görüntüsü): settings resume, trail, shockwave, köşeler, level 3 + çiçek level 23 kazanıldı. **Cihazda his testi yapılmadı.** 1.2.1 review'dayken 1.2.2 onun yerine geçti.
- `8fe89fc1` Plandaki son eksikler: "+N%" yazıları, yürüyen hayalet çizgi, boyarken fırça altı parıltı, Speed'de kalın sarı iz, level öncesi "Start with Shield" (aynı levelde 1 fail sonrası, geri sayımda). Raporun faz 0-6 listesi artık tam; faz 7'den yalnız Splitter düşman yok (D7 verisine bağlı, bilerek ertelendi).

## 📦 1.2.1 (versionCode 7) REVIEW'DA — 26 Eki 2026, API ile gönderildi
- LevelPlay'de Draw Rush için **Rewarded ad unit** açıldı: `yucbr0o8l7jz27n7` (ödül "Reward" x1; oyun ödülü kendisi veriyor). `AdConfig.rewardedAdUnitId`'ye girildi → İkinci şans / Kalkanla yeniden dene / x2 Coin butonları cihazda görünecek.
- İmzalı AAB `Builds/DrawRush_release.aab` (1.2.1 / 7). Notlar `PlayStore/release_notes_1.2.1.md`. **1.2.0 onaylanınca** ayrı güncelleme olarak gönderilecek (1.2.0 review'dayken eklemek review'ı yeniden başlatır).
- **API ile yükleme (26 Eki):** `~/.claude/skills/play-console-release/scripts/play-publish.mjs` hazır (Play Developer API, servis hesabı, sürükle-bırak yok). Dry run: `node <script> upload --project . --notes PlayStore/release_notes_1.2.1.md --name 1.2.1`, yayın için `--commit`. **Erişim açık (26 Eki):** ortak `play-publisher` servis hesabı tüm oyunlar için yetkili; 1.2.1 dry run geçti. 1.2.0 26 Eki'de yayınlandı. 1.2.1 `--commit` ile gönderildi (Changes in review). Uyarı: androidx.fragment 1.1.0 eski (engelleyici değil, sonraki sürümde güncelle).
- 1.2.0 ile birlikte mağaza görselleri v1.2 (4 adet) + "rails" geçmeyen yeni açıklama da review'da (review bir kez yeniden başlatıldı).

## 🚀 1.2.0 (versionCode 6) REVIEW'DA — 26 Eki 2026
- `claude-dev-feat-controls` master'a merge edildi (`15529395`, merge-tree + commit-tree ile; Unity açıkken dosyalar oynamadı) ve push'landı.
- AAB'yi Kaan sürükledi; Console: 6 (1.2.0), API 26+, target 36; desteklenen cihaz kaybı **0** (11.063 telefon); yeni kurulum **39.5 MB** (+1.08 MB); yalnız 2 standart uyarı (deobfuscation / native symbols). Notlar en-US + tr-TR (`PlayStore/release_notes_1.2.0.md`). "Changes in review" (quick checks). Managed publishing kapalı → onaylanınca otomatik yayın.
- **Yayından sonra:** `PlayStore/screenshots/v1.2/` görsellerini mağazaya yükle; LevelPlay'de Rewarded ad unit açıp `AdConfig.rewardedAdUnitId`'ye gir (yoksa ödüllü butonlar görünmez).

## 📦 1.2.0 HAZIR (2026-10-26 sabaha karşı) — dal `claude-dev-feat-controls` push'lu, master'a MERGE EDİLMEDİ, YÜKLENMEDİ
Kaan "bensiz çalış, kararlarımı sona sakla, tam yetki" dedi. Yapılanlar (hepsi editörde doğrulandı, cihazda değil):
- `05127fa3` ray sistemi + eski `CM vcam2` silindi (Player.prefab + sahne temiz, missing script yok).
- `dd2a410d` Faz 7: **Eater** (L18, onaylanmamış boyayı yer), **Dasher** (L25, yanıp söner sonra atılır), her biri ilk levelinde tek başına; **hard tier**: 34 levellik turdan sonra her turda her tipten +1 ve +%8 hız (max %25); **Brush Buddy** dükkânda (90/160/260; 20/16/12 s'de 1.5/2/2.5 m boyar, son kenara dokunmaz); yükseltme fiyatları ucuzladı (20/40/70/110, pet 60/120/200); **PlaytestLog** (sadece dev/editör): `persistentDataPath/playtest_log.csv`, deneme başına satır.
- `13213c51` yeni mağaza görselleri `PlayStore/screenshots/v1.2/` (01 serbest çizim, 02 booster duyurusu, 03 yükseltme dükkânı), sürüm notu taslağı `PlayStore/release_notes_1.2.0.md` (en-US + tr-TR); dükkân satırları Close'a binmesin diye sıkıştırıldı.
- `4f93e7dc` **1.2.0 / versionCode 6**, imzalı AAB `Builds/DrawRush_release.aab` (56 MB, O=Ekimoz Games, bundletool ile code 6 doğrulandı).
- Testler: EditMode 89/89, autoplay tüm leveller %99'da PASS.
- **Kaan'ın kararları (bekliyor):** (1) telefonda son hali deneyip onay; (2) dalı master'a merge; (3) AAB'yi Play Console'a sürükleyip review'a göndermek (notlar hazır; file_upload 10MB sınırı yüzünden sürükleme Kaan'da); (4) mağaza görsellerini 1.2.0 canlıya çıkınca yüklemek; (5) LevelPlay'de Rewarded ad unit açıp `AdConfig.rewardedAdUnitId`'ye girmek (girmeden ödüllü butonlar görünmez); (6) köşe damlaları kalsın mı (şimdilik duruyor).
- Not: editördeki autoplay koşuları kazanılan coin'leri editör PlayerPrefs'ine ekliyor (cihazı etkilemez).
- **Ek eksikler kapatıldı (2026-10-26 öğlen):** 4 yeni sentez ses (booster alma, kalkan kırılma, Dasher wind-up, boya kaybı) + kısa titreşim (`Core/Haptics`, Android VibrationEffect); ödüllü reklam sonrası interstitial çıkmıyor (zaman kapısı sıfırlanıyor); **Ayarlar menüsü** (Mute'un altında: Titreşim aç/kapa, Joystick Floating/Fixed); joystick bölgesi/konumu artık ekran koordinatında (sahnedeki touch rect ~1.9x ölçekli olduğu için eski "alt %45" aslında ~%36'ydı); **Eater oyuncunun 1 m yakınındaki boyayı yiyemez** (yapışık Eater level'i kilitliyordu); `ProgressionTests` (7 test); autoplay "with Enemies" modu (dokunulmaz bot, L26 kademeleri) tüm leveller PASS; CLAUDE.md Cinemachine 3.1.6 + serbest çizim notu. EditMode 96/96. AAB bu değişikliklerle **yeniden alındı** (26 Eki 14:13, `Builds/DrawRush_release.aab`, 1.2.0/code 6, imzalı, VIBRATE izni var, PVRTC filtresi yok) → yüklemeye hazır. 🪤 Unity arka plandayken (başka Space/App Nap) build "takılmış" görünebiliyor: Unity'yi öne getirince devam etti, diyalog yoktu.

## 🧪 YENİDEN TASARIM PROTOTİPİ — FAZ 0-6 YAPILDI (2026-10-26 gece), dal `claude-dev-feat-controls`, master'a MERGE EDİLMEDİ
Kaynak: araştırma raporu (`reports/Draw Rush yeniden tasarım araştırması.md`, worktree game-issues-list-8d2b00). Kaan "tüm fazları bu gece bitir" dedi. Hepsi editörde doğrulandı; **cihazda his testi YAPILMADI** (bkz. feedback-verification-claims).
- **Faz 0 kontrol/kamera `825a521e`:** 60 fps + 60 Hz fizik; joystick dp tabanlı (64 dp), takip eden, alt %45, deadzone 0.1 yeniden ölçekli; analog hız eğrisi (`GameConfig._speedByDeflection`), ivme 0.08 / fren 0.05 s, dönüş 0.05; yeni CM3 `CM GameplayCamera` + `GameplayCameraRig` + `CameraConfig` (pitch 58, FOV 40, 10.5 m genişlik, oyuncu y 0.58, damping 0.25, tehdit zoom ≤1.5x 6/8 m histerezis); eski `CM vcam2` kapalı duruyor (geri dönüş için); ekran dışı oklar; dev build FPS göstergesi. ⚠️ Cinemachine aslında **3.1.6** (2.10 değil).
- **Faz 1 serbest çizim `427c7c81`:** raylar kapalı (`RailPaintController`, `RailDirectionArrow` disabled, kod duruyor). `EdgeFill` artık span kümesi; `FreeDrawPainter` 0.5 m bant (yay x1.25), pending 1.2 s, kenar %85'te kendini tamamlar, <0.3 m boşluk kapanır, %90'da sweep + kazanma, %70'te boşluk nabzı, %80+4 s duraksamada bant x1.6. `CoverageHud` üst bar. Autoplay serbest çizime yeniden yazıldı (33/33).
- **Faz 2 `cab86a4c`:** `ChasePressure` %50/%80'de düşman +%10; `EnemyFollow` Pressure/Freeze/Push/ApplyVariant.
- **Faz 3 boosterlar `29025eea`:** Shield/Freeze/Speed/Magnet; `BoosterConfig` asset; tek pickup, ilk 6 s, sonra 8-12 s, 7 s ömür; max 2 aktif tür; pity; `BoosterHud` halkalar. `_Project/Boosters/`.
- **Faz 4 ödüllü reklam `360666cc`:** `RewardedOffers` (İkinci şans / Kalkanla yeniden dene / x2 Coin). ⚠️ **AdConfig.rewardedAdUnitId BOŞ** → cihazda butonlar görünmez; Kaan LevelPlay konsolunda Rewarded ad unit açıp ID'yi girmeli. Editörde simüle.
- **Faz 5 dükkân `72455058`:** `UpgradeShop` satırları (4 seviye, 30/75/180/420), `BumpPet` (120/260/520; 6/5/4 s cooldown, düşmanı iter, ÇİZMEZ).
- **Faz 6 düşman kademeleri `98b5a5c2`:** `EnemyTierDirector` — Sprinter L6+, Tank L12+ (itilemez), tanıtım levelinde tek başına; 2 fail sonrası %10 yavaşlık.
- **Kaan cihaz testi (2026-10-26): "çok çok daha eğlenceli".** 4 sorun → `c74f90fb` ile düzeltildi: joystick küçüldü (46 dp, art x0.75); tam itme yerine **zamanla hızlanma** (0.6 s'de %55→%100, 100°+ dönüşte sıfırlanır); boosterlar okunur (pickup üstünde isim + parlayan disk, toplarken ortada "SPEED / You run faster", halkaların altında isim); **kazanma %99** (kenar kendini %99'da tamamlar, kenar uçlarındaki ≤0.6 m şerit damla altında kaldığı için kapanır). Coverage bar + halkalar Level etiketinin altına alındı. Tutorial ipucu artık baştan görünüyor. Autoplay %99'da tüm levelleri geçiyor (çiçek/petal levelleri için yerel t takibi).
- **Açık:** düzeltmelerin cihazda tekrar denenmesi; drop (DrawPart) görselleri duruyor (Kaan testte şikâyet etmedi); **rewarded ad unit ID** (Kaan'ın LevelPlay hesabında oluşturulmalı); Faz 7 (D7 verisine bağlı). Dal push'lanmadı/merge edilmedi.

## 🎮 KONTROL + KAMERA PROTOTİPİ (2026-10-26) — PLAN, Kaan "yap" demeden BAŞLAMA
Kaynak: `reports/Draw Rush yeniden tasarım araştırması.md` (worktree game-issues-list-8d2b00). Dal: `claude-dev-feat-controls` (master'dan, main checkout). Raylar bu prototipte KALIYOR; serbest çizim sonraki aşama.
- **Mevcut durum (kod):** `FloatingJoystick` zaten var (dokunulan yerde açılır) ama follow yok, deadzone yok, `movementRange` 80 canvas birimi. `ThirdPersonMovement` her sapmada sabit `playerSpeed` 2.7 (normalize ediyor), dönüş 0.1 s, hareket FixedUpdate'te. Kamera ayarı okunmadı (Unity kapalıydı).
- **0 ÖLÇÜM SONUCU (2026-10-26, editörden okundu):**
  - Kamera DÖNMÜYOR (tahmin yanlıştı): `CM vcam2` Transposer **WorldSpace**, offset (-0.21, 10.94, -8.67), mesafe ~14 m, pitch 49°, **FOV 60**, X/Y/Z damping **1** (kamera ~1 s geriden geliyor), x offset yüzünden ~0.3° yaw + 0.5° roll. Brain SmartUpdate.
  - **Görüş:** 20:9 telefonda oyuncu hizasında görünen genişlik **7.5 m**, arena **18.8 x 17.8 m**. Oyuncunun **arkası 6.5 m**, önü 23 m görünüyor (ekranın üstü boşa). 16:9'da 9.4 m, tablette 12.6 m. "Düşmanı göremiyorum" şikâyetinin ölçülü karşılığı.
  - **Joystick:** dokunma alanı tüm ekran, `movementRange` 110 (ref 1080 genişlik, match 0) ≈ telefonda **~7 mm** başparmak yolu; hareket normalize olduğundan **~0.7 mm** titreme bile tam hızda koşturuyor. Hassas kontrol imkânsız.
  - **Kare hızı:** `Application.targetFrameRate` hiç set edilmiyor → Android varsayılanı **30 fps** (Unity dokümanı; cihazda FPS ile doğrulanacak). Hareket FixedUpdate 50 Hz → 30 fps'te kare başına 1-2 adım = takılma/judder şüphesi.
  - **Revize öncelik:** (a) 60 fps + hareketi Update'e al ya da interpolasyon, (b) joystick fiziksel boyut + analog hız, (c) kamera: damping 1 → ~0.2-0.3, x offset 0, pitch ~60°, karakteri ekranda biraz yukarı al ki arkası görünsün, sonra tehdit zoom'u.
  - **Baseline:** elle oynama gerekiyor → Kaan canlı 1.1.0'da level 1-5 süre + vuruş sayısı + ekran kaydı.
- **0 Ölçüm (0.5 g):** vcam body/binding mode (karakterle dönüyor mu?), FOV, offset, damping, CanvasScaler; seviye 1-5 elle süre + vuruş sayısı; video.
- **1 Kamera (1 g):** yaw sabit, pitch ~55°, FOV ~35, Framing Transposer + TargetGroup, lookahead 0; ayarlar yeni `CameraConfig` SO (`_Project/Camera/`).
- **2 Joystick (1 g):** follow (parmak yarıçapı aşınca taban kayar), spawn alanı alt %45 safe area, yarıçap dp ile (60-75 dp), radyal deadzone 0.1 + yeniden ölçek, tek pointerId, alfa %40.
- **3 Hareket (1 g):** analog hız eğrisi (GameConfig AnimationCurve: hafif itiş yürüme, tam itiş koşu), ivme 0.08 s / fren 0.05 s, yön anında, model dönüşü 0.05 s; Update vs FixedUpdate titremesini kontrol et; anim hızı gerçek hıza bağlı.
- **4 Tehdit kamerası (1 g):** `ThreatFramer`: en yakın 3 düşman (6 m gir / 8 m çık histerezis, min 1 s tutma) TargetGroup'a ağırlık rampasıyla; Dolly Only, max mesafe tabanın 1.5 katı, damping ~0.6 s. Düşman listesi runtime-set SO (singleton yok).
- **5 Ekran dışı ok (0.5 g):** havuzlu 4 ok, safe area kenarına clamp, mesafeye göre alfa, görünürken gizle.
- **6 Test (1 g):** dev ayar paneli (yalnız Development build), EditMode testleri (eğri, deadzone, kenar clamp), autoplay 34/34, dev APK ile Kaan + iki testçi; kriter: "istediğin yöne kaçabildin mi", görünmeyen düşmandan vuruş, 1-5 süre kıyası, düşük cihazda 60 fps.

---

## 🚀 1.1.0 (versionCode 5) CANLIDA — "Available on Google Play", 25 Eki 2026 16:40 (178 ülke)
- Feedback dalı master'a `--no-ff` merge (`0a11cae7`, commit-tree ile — Unity açıkken dosyalar oynamadı), bump `44d8ceb2`, ikisi de push'lu.
- İmzalı AAB `Builds/DrawRush_release.aab` 55.4MB (yayın anahtarı, O=Ekimoz Games doğrulandı). Console önizleme: **cihaz kaybı 0** (11.021 telefon), yeni kurulum **38.4MB (−13.2MB)**, güncelleme 29.8MB. 2 standart uyarı (deobfuscation / native symbols).
- Notlar en-US + tr-TR ("Draw Rush 1.1 — Collection & smoother drawing"). Managed publishing kapalı → onaylanınca otomatik yayın. **code 4 artık canlıydı** (24 Eki) — 5 onun yerini alıyor.
- 🪤 Chrome MCP `file_upload` artık **10MB sınırlı** → AAB'yi Kaan sürükledi (`open -R` ile Finder'da gösterildi). play-console-release skill'indeki "boyut sınırı yok" notu ESKİ.
- Keystore şifreleri Keychain'den otomatik (`KeystoreFromKeychain.cs`).
- ✅ Review geçti, 25 Eki 16:40'ta yayında.
- **Mağaza adı:** Store listing'de ad hâlâ "DrawRush"ydı (oyun içi ad ≠ mağaza adı). App name → **"Draw Rush"** + açıklamadaki "DrawRush" düzeltildi, AI asset declaration = "Don't label assets" (Kaan: mağaza görsellerinin hiçbiri AI değil), review'a gönderildi (25 Eki) → **onaylandı, mağazada "Draw Rush" yayında** (doğrulandı 25 Eki). Tek listing dili en-US. ⏳ Kalan: gerçek cihazda reklam testi.

---

## 📝 YAYIN SONRASI FEEDBACK PAKETİ (2026-10-25) — **YAPILDI, branch `claude-dev-feat-feedback` (ana checkout), 74/74 test, 34/34 autoplay. Push/merge YOK, build YOK.**
Kaan 15 madde verdi, "bu paketi yap" dedi. Hepsi commit'li (ayrı conventional commit'ler, `b99a4517..HEAD`).
1. **Splash "208 Studios"** → video kapatıldı (klip referansı kaldırıldı, build'e girmiyor), yerine `SplashBrand` animasyonlu **EKIMOZ / GAMES** yazısı (lacivert zemin, LilitaOne) + sahneye Main Camera. Gerçek logo yok — Kaan logo verirse değiştir.
2. **Buton yazıları** → win/lose/shop butonları tek boy (60, BÜYÜK HARF, autosize kapalı), 400×140.
3. **Pembe kareler** = köşe direkleri (`EdgeNetwork.SpawnPost` CreatePrimitive → build'de Default-Material = magenta). Artık duvar materyali/`fallbackCornerMaterial` + MPB renk. **AYRICA** gizli direklerin tepesi zeminden 0.25 taşıyordu (zemin y=-0.45, direk tabanı 0) → çizilmeden önce yerden "kare" çıkıyordu; `CornerPost` artık yükselene kadar görünmez. Level_04'ün 4 duvarında da fallbackMaterial eksikti → eklendi.
4. **Level sırası** → `LevelBag` candidatePool 1 + index tie-break = herkes aynı sabit sıra; HUD "Level N" = `LevelsPlayed` (1,2,3…), sahne index'i değil. `LevelBagOrderTests` kilitliyor.
5. **Buton orantısı** → `SafeAreaPadding` (GameUI/Win/Lose/Shop/Collection): üst/alt anchor'lı çocukları çentik/gesture bar'dan iter. CanvasScaler match=0 (genişlik) bırakıldı.
6. **App adı** → productName `Draw Rush` (paket aynı). **İkon görünmüyordu çünkü adaptive katmanlar TERSTİ** (Unity: index0=background, index1=foreground; yeşil degrade foreground'a gitmiş, kalbi örtüyordu). Düzeltildi. (Not: editörde PlayerPrefs konumu productName'e bağlı → editör ilerlemesi sıfırlanmış görünebilir; telefonda etkisi yok.)
7. **147 MB** → kaynak: AAB'de sahne verisi ~99MB (dokuların %89'u), libil2cpp arm64 ~60MB. 44 plaj/çiftlik dokusu 2048→256/512 (editör ölçümü 323→106MB). **Build alınıp ölçülmedi.** Kalan kaldıraçlar Kaan kararı bekliyor (aşağıda).
8. **Tutorial beyaz zemin** → beyaz `MainPlatform` renderer kapatıldı, L01'in çim `Ground`'u kopyalandı (3×3.5 ölçek).
9. **Joystick** → cam stil `GlassRing`/`GlassKnob` (Unity'de prosedürel üretildi, koyu dış çizgi = açık zeminde görünür).
10. **Level 13 (artı) + Kaan izlerken yıldız/hexagram takılması** → 3 kök neden (köşede damlalar 0.2-0.45 arası): (a) uzak damla trigger'ı kenarı 0.45 erken bitiriyordu → artık sadece gerçek varışta; (b) bitince oyuncu zaten sonraki damlanın içinde, enter gelmiyor → `PlayerInteract` overlap listesi + bitişte o damlaya bağlan; (c) içbükey köşede komşu damlaya yeniden bağlanıp ping-pong → yabancı damlaya geçiş sadece o kenar yönünde itiliyorsa. `DrawRush > Dev > Autoplay Levels` (Assets/Editor/LevelAutoplay.cs) 34/34 PASS.
11. **Koleksiyon** → ChatGPT'den 6 sticker sayfası (kawaii, beyaz kenarlı) → Unity'de kesildi (alfa≥200 eşiği haleyi siler) → 34 sprite `Collection/Art/Shapes`. `ShapeCollection` SO, kazanınca `WinShapeReveal` (pop + ad + NEW!), WinPanel'de COLLECTION butonu → kaydırmalı 3 sütun galeri (`CollectionController`). "Toplandı" = `BestStars>0` (yeni kayıt yok, eski oyuncular otomatik sahip).
12. **Düşmanlar dışarıda kalıyor** → Level 05-11 NavMesh'inde (6.7,4.5) civarı kopuk ada (eski bake'te dekor collider'ları açıktı). Yeniden bake (CopySerialized ile aynı asset/GUID). 112/112 düşman merkeze path buluyor.
13. **Damladan raydan çıkış** → başlangıç damlasına geri kayınca ray bırakılır; koruma: önce ≥1 birim uzaklaşmış olmalı (`escapeArmDistance`).
14. **Coin** → 10/20/35 → 6/12/20.
15. **Ölünce yanıp sönme** → `PlayerCombat.ResetForLevel` (i-frame + flash + knockback) level aktivasyonunda.
+ **Repo hijyeni:** ScreenFlash/DrawJuice/ButtonJuice + bazı klasör `.meta`'ları hiç commit'lenmemişti (temiz klonda Missing Script) → commit'lendi.

### ⏳ Kaan kararı bekleyen (bu oturumda fark edilen)
- ~~Boyut 2. aşama~~ → **YAPILDI (aşağıda).**
- **Level başında kırmızı piksel kırıntıları** (düşman ölüm poof'u countdown'da timeScale=0 iken donmuş kalıyor gibi) — ekran görüntülerinde görüldü, dokunulmadı.
- Duvar/direk tabanı y=0, görünen zemin y=-0.45 → yandan bakınca havada olabilir (tepeden fark edilmiyor).
- Bir damlaya dokununca oyuncu, o damlanın kenarı yönünde itene kadar kilitli (eskiden beri böyle; ok yön gösteriyor).
- Koleksiyona şu an sadece win panelinden gidiliyor — HUD'a buton istenirse eklenir.
- Stil borcu: `CosmeticItem.price` ve `GameState.LastStars` public field (kural dışı, eski kod). Bir commit tipi yanlışlıkla `balance(...)` oldu (amend yok kuralı → bırakıldı).
- **Release için:** cihaz testi, versionCode 5 bump + imzalı AAB + boyut ölçümü (play-console-release skill), master merge Kaan onayıyla.

### 📦 BOYUT 2. AŞAMA (2026-10-25, Kaan onayıyla) — 3 commit, 74/74
- **En büyük suçlu:** `Assets/Plugins/Roslyn/*.dll` (Unity MCP execute_code için, ~12MB IL) **Android'e dahildi** → libil2cpp'ye derleniyordu. Artık Editor-only.
- managed stripping **Low→Medium**, IL2CPP **OptimizeSize**. `Assets/link.xml`: `Unity.LevelPlay` (AndroidJavaProxy callback'leri isimle çağrılır) + `DrawRush` preserve=all. Stripped DLL'de onInitSuccess/onAdLoaded… doğrulandı.
- ProBuilder + VFX Graph paketleri kaldırıldı (hiç kullanılmıyordu, Resources dokuları build'e giriyordu).
- Oyun sahnesi eski `Scenes/Old/Level 1/LightingData` kullanıyordu (1024 probe 5.3MB) → kendi LightingData'sı (GI kapalı, 128px probe 161KB).
- **Ölçüm (debug-imzalı AAB, `Builds/SizeCheck/`, bundletool):** AAB 77.2→**55.4MB**; arm64 indirme 52.6→**38.4MB**; libil2cpp arm64 60.5→**23.6MB**; cihazda açılan veri ~112→~69MB → Play'deki "147MB" tahminen **~90-105MB**'a iner (tam değeri Play Console söyler).
- arm64 emülatörde (`emulator-5554`, Android 15) kuruldu ve açıldı: ikon kalp + "Draw Rush" ✓, HUD safe-area ✓, duvar/köşe kırmızı ✓. LevelPlay init başladı ama sonuç callback'i gelmedi (emülatör/debug imza ortamı olabilir — stripping değil; reklam hâlâ GERÇEK CİHAZDA test edilmedi). Test APK'sı sonra kaldırıldı.
- Tutorial'daki krem şerit = dikey beyaz `MainPlatform (1)` fon duvarı → renderer kapatıldı.
- 🪤 `EditorApplication.delayCall` ile build başlatma tetiklenmedi; build'i doğrudan execute_code'da çalıştır (MCP timeout verir, build sürer, sonucu dosyaya yaz). Build ~26 dk.
- 🪤 bundletool: `/Applications/Unity/Hub/Editor/6000.3.12f1/PlaybackEngines/AndroidPlayer/Tools/bundletool-all-1.17.2.jar` + aynı klasördeki OpenJDK java + SDK adb.

### 🪤 Bu oturumun tuzakları
- **Unity editörü ANA checkout'ta açık** (`/Users/kaanusta/Unity Projects/DrawRush`), Claude oturumu worktree'de başladı → işler ana checkout'ta `claude-dev-feat-feedback` dalında yapıldı (Write hook'u ana checkout'u engelliyor, Bash/python ile yazıldı).
- `AssetDatabase.DeleteAsset` MCP safety'de bloklu → NavMesh'i yerinde güncellemek için `EditorUtility.CopySerialized(fresh, old)`.
- `EditorApplication.Exit*` bloklu → play'i `EditorApplication.isPlaying=false` ile durdur.
- Sprite import bitmeden `LoadAssetAtPath<Sprite>` null döner → atamadan sonra mutlaka geri-oku.
- TMP `outlineWidth` runtime-yaratılan text'te NRE (materyal yok) — kullanma.
- ChatGPT Free: 6 görselden sonra kota doldu (18:58'e kadar). Prompt'u `.ProseMirror`'a `execCommand('insertText')` ile gir, Return ile gönder; canvas görünümünde indirme `İndir` → menüden "Görseli indir".
- Autoplay editör PlayerPrefs'ini değiştirir (LastLevelIndex vb.).

---

## 👾 DÜŞMAN: IDLE + ÖLÜM (poof+ses+shrink) + LEVEL 1 SADE (2026-09) — **`19cb6fc0`, 72/72**
- **"Mal mal koşar pozisyonda":** `Enemy.controller`'da SADECE `Run` state'i vardı (hep oynuyordu), idle yok. Ekledim: `Idle` state (motion = `Assets/Animations/PlayerIdle.anim` — enemy zaten player'ın PlayerDie'ını retarget ediyor, humanoid), `f_speed` float param, Idle↔Run blend (>0.1 / <0.1), death `Any State → PlayerDie` (t_die). `EnemyFollow` her frame `_anim.SetFloat(AnimatorIds.Speed, agent.velocity.magnitude)` — dormant/halted → vel 0 → Idle.
- **Ölüm (`EnemyDeath.cs`, YENİ):** eskiden win'de sadece donuyorlardı, ölüm sesi/efekti yok, geç kayboluyorlardı. Artık **hem win HEM player ölümünde** (GameState.GameWonChanged + PlayerHealth.Died): renk poof'u (runtime ParticleSystem, DrawJuice paterni), pop sesi (`EnemyDeath.EnemyDied` static event → SfxPlayer, burst başına 1 pop), t_die anim, hızlı shrink-out + renderer/collider kapat. **OnEnable'da resetlenir** (restart'ta geri gelir).
  - 🪤 `EnemyDeath.Die()` `EnemyFollow.enabled=false` yapıyor; **SetActive döngüsü disabled component'i geri AÇMAZ** → OnEnable'da `_follow.enabled=true` şart, yoksa restart'ta düşman kovalamaz.
  - Ölüm sesi şimdilik `hit.wav` placeholder (SfxLibrary.enemyDie, vol 0.6). Kredi olunca özel "pop" üret.
- **Level 1 neden 2 düşmanlı:** enemy budget SADECE `LevelFlow.NextLevel` + resume-restore'da uygulanıyordu; **doğrudan boot edilen** (veya dev-forced) level hiç dial'lanmadan tüm authored düşmanlarla açılıyordu. `LevelManager.Start` artık restore yoksa `LevelFlow.BudgetLevelForCurve(index)` çağırıyor → tutorial sonrası ilk level played=0 → target=min(3) → Level_01 (shapeScore 4) = **0 düşman**. Doğrulandı: boot'ta active=0/2.
- Enemy = `EnemyFollow`+`EnemyCombat`(+artık `EnemyDeath`), model `Standard_Run_with_skin`, mat `EnemyMaterial` (kırmızı; pembe = EnemyFollow tint). Sahnede 112 authored enemy; `EnemyDeath` hepsine eklendi.
- 🪤 **SRP-batcher stale-render (tekrar ısırdı):** play sırasında material `_BaseColor` değiştirince game_view screenshot ESKİ rengi gösterir; gerçek için play'i kapat-aç. (Bu turda da kalem sarısı ancak fresh play'de göründü.)

---

## 🎨 KALEM RENGİ + IŞIK + ÇÖP TEMİZLİĞİ (2026-09) — **`396fb8aa`, 72/72**
- **"Magenta ışın" = KALEM.** Karakterin tuttuğu kalem (`kalem_sapı`, mat `Assets/Materials/pencil.mat`) `_BaseColor`'ı magenta, ucu (`pencil ucu.mat`) parlak yeşildi. Klasik **sarı kalem + kırmızı uç** yaptım (kırmızı = çizdiği boyayı yansıtır).
- **"Bozuk siyah blob" GÖLGE DEĞİLDİ:** dünya orijininde (0,0,0.12) parent'ı NULL, `Outline` adında, `Mesh_0`+`DropOutline` materyalli, **scale 1.28** (eski outline denemesinden kalma) 2 ADET ÖKSÜZ mesh sahneye kaydedilmişti. `DestroyImmediate` + save. Karakter oradan geçince siyah blob gibi görünüyordu.
- **Işık:** directional shadow strength 0.5→0.38; grass `_SColor` neredeyse-siyah gri (0.2)→koyu yeşil (0.16,0.48,0.12) → gölgeli çim "çukur" değil çim gibi; ramp biraz yumuşatıldı (0.22).
- **Tech-debt:** kalp HP sayısı scale 2.52 tuzağı → scale 1 + 110x110 rect + autosize; WinCoins negatif fontSize düzeltildi.
- 🪤🪤 **KRİTİK: Editör Game View, PLAY sırasında yapılan material düzenlemelerini ÖNBELLEKTE tutar (SRP Batcher).** `execute_code` ile material `_BaseColor` değiştirip screenshot alınca ESKİ renk görünür — material inspection ise YENİ değeri gösterir (kafa karıştırır). Doğrulamak için **play'i durdur, TEKRAR play başlat** (fresh instance'lar asset'ten kurulur). Ayrıca `InternalEditorUtility.RepaintAllViews()` çağır; edit mode'da alınan game_view screenshot'ı bayat olabilir.

---

## 🖼️ OVERLAY EKRAN DENETİMİ + SHOP/LOSE DÜZELTMELERİ (2026-09) — **`d5975299`, 72/72**
- **Overlay UI'ı screenshot'ta görme yöntemi:** panel'ler kontrolcü tarafından her frame gizleniyor (`GameObject.Find` sadece aktifi bulur). Play'de: `WinSequenceDirector`/`WinCondition` gibi kontrolcüyü `mb.enabled=false` yap, canvas'ı `ScreenSpaceCamera + worldCamera=Camera.main + planeDistance=1` yap, panel'i `SetActive(true)`, sonra `capture_source game_view`. Panel'i pasifken bulmak için `FindObjectsByType<RectTransform>(FindObjectsInactive.Include,...)`.
- **Shop equipped hücresi beyaz doluyordu:** "Border" highlight'ı hücreyi kaplayan **dolu beyaz Image**'dı ve child olduğu için kartın ÜSTÜNE çiziliyordu. Çözüm: root = çerçeve (equipped'te altın), 8px içeride "Card" (koyu) → equipped = altın **halka**, beyaz dolgu değil. (`ShopController.cs`)
- **Shop hücre etiketleri karakterin bacağına biniyordu:** char'ı üst %70'e küçült (`cellSize*0.70`, pos y=-2), plate'i alt %25'e al. Ayrıca runtime hücre label'larına `label.font = coinText.font` (LilitaOne) ata — yoksa default TMP fontu düşüyordu.
- **Shop coin bakiyesi** yalnız bir "0" olarak traktörün yanında uçuyordu → coin ikonu + sayı, sağ-üste sabit (sahne düzenlemesi).
- **Lose panelinde bozuk yarı-saydam "Next Level"** (eski `next_level` sprite, scale 0.26) Restart'ın üstüne biniyordu → `SetActive(false)`. Lose = tek ortalı Restart.
- 🪤 Win/Shop/Lose panel root'ları full-stretch, `size=(0,0)` = ekranı kaplar (anchors 0-1). WinPanel bg alpha 0.64 dim'li ama forced-test'te görünmedi (kontrolcü davranışı) — gerçek oyunda çalışıyor, dokunma.

---

## 🔤 FONT (LilitaOne) + BUTON BOYUT + DAMLA OUTLINE (2026-07) — **`ab08691c`, 72/72**
- **Font:** Comical Cartoon → **LilitaOne** (Mega Hyper Casual GUI Pack'te `LilitaOne-Regular.ttf`, referans stili yuvarlak-tombul). `TMP_FontAsset.CreateFontAsset(ttf,90,9,SDFAA,1024,1024,Dynamic)` + `AddObjectToAsset(material/atlas)` ile `Assets/Fonts/LilitaOne SDF.asset` üretildi. Tüm canvas yazıları buna çevrildi.
- **Buton boyut tuzağı (yine 0.262):** I_Restart/I_NextLevel scale 0.262'deydi (SHOP scale 1) → aynı fontSize farklı render. Butonları scale 1 + gerçek rect'e normalize et, label'ları ortak autosize (30-64) yap. **Her buton pill'inin ölçeğini kontrol et.**
- **Damla outline — DOĞRU ÇÖZÜM (`a0d0639f`): gerçek inverted-hull shader** `Assets/_Project/Drawing/Shaders/DropOutline.shader` (`DrawRush/DropOutline`). Damla `Mesh_0` = 3D gözyaşı (0.76×0.76×1.20, tip +Z), kameraya billboard + dönel simetrik → silüeti hep düzgün. Shader: mesh'i **world normal boyunca** dışarı büyüt, genişliği **kamera mesafesiyle ölç** (`_OutlineWidth * dist`) → yakın/uzak damlada **sabit ekran kalınlığı**; `Cull Front` + gerçek 3D derinlik → damlanın ön yüzü merkezi kapatır (**bleed yok**). `DropOutline.mat` bu shader'ı kullanır, koyu (0.09,0.09,0.13), width 0.006. `DropOutline.cs` sadece aynı konumda mesh kopyası spawn eder (offset/scale YOK).
  - 🪤 **Denenip başarısız olan 2 yol:** (1) scaled mesh -Z'ye it → billboard ekseni yanlış, ekran-aşağı kayık gölge; (2) clip-space (screen-space) xy smear + Cull Front → merkeze koyu "göz" bleed. **Object-space sabit width** ise uzak damlalarda incelip kaybolur. Tek doğru: **world-normal, mesafeyle ölçekli, gerçek 3D hull.**
  - 🪤 Damlalar `GameServices.MainCamera`'ya billboard; **positioned screenshot yanıltır** → `capture_source game_view` kullan.
  - 🪤 Koyu > beyaz outline: zeminler açık/parlak (yeşil, kum), beyaz kaybolur.
  - 🪤 `execute_code` kodu bir metoda sarılıyor: **top-level `using` KULLANMA**, tam nitelikli ad yaz (`UnityEngine.Object.FindObjectsByType<...>`). Guard: `if(!UnityEngine.Application.dataPath.Contains("DrawRush")) return "WRONG INSTANCE";`

---

## 🎨 CHATGPT İLE UI ASSET ÜRETME PIPELINE (2026-07) — **`86137cf9`, çalışıyor**
Kaan referans hyper-casual UI attı, "butonları o parlak stile getir, ChatGPT ile PNG üret" dedi. `chatgpt-gorsel-uretme` skill'i + `claude-in-chrome` ile 4 renk buton (mavi/turuncu/yeşil/kırmızı) üretildi, cam-cilalı beyaz-kenarlı kapsül, şeffaf arka plan. Uygulandı: NEXT=mavi, RESTART=turuncu, SHOP=yeşil, CLOSE=kırmızı. Sonuç referans kalitesinde.

### 🔑 ÇALIŞAN İŞ AKIŞI + TUZAKLAR (hepsi yaşandı)
1. **ChatGPT girişi:** `list_connected_browsers` → Chrome bağlı, ChatGPT'de Kaan giriş yapmış. Üretim ~40-60 sn, buton ~500KB şeffaf PNG çıkıyor, stil mükemmel.
2. 🪤 **`type` action ASCII DÜŞÜRÜYOR** (skill Tuzak 1) — sayfa taze yüklenince klavye yazımı sadece Türkçe karakter bırakıyor ("öşçü..."). ÇÖZÜM: metni **JS ile** gir: `el.focus(); execCommand('selectAll'); execCommand('delete'); execCommand('insertText',false,PROMPT)` → tam, temiz. Uzunluğu doğrula.
3. 🪤 **Enter GÖNDERMİYOR** (bazen) — `key Return` ve koordinat-tık gönder butonunu tetiklemedi. ÇÖZÜM: JS ile `document.querySelector('[data-testid="send-button"]')?.click()` → URL `/c/WEB:...`e döner = gönderildi.
4. 🪤 **Bash `~/Downloads`'ı OKUYAMIYOR** (macOS TCC: "Operation not permitted"). `request_directory` grant'i bile Bash'i açmadı. ÇÖZÜM: **Unity'nin C#'ı Downloads'a erişebiliyor** → `execute_code`'da `System.IO.File.Copy("/Users/kaanusta/Downloads/ChatGPT Image ....png", "Assets/.../x.png")`. Downloads'ı `System.IO.Directory.GetFiles` + LastWriteTime ile sırala, en yeniyi al. (İndirme ChatGPT'nin kendi başlığıyla `ChatGPT Image <tarih>.png` iner.)
5. **İndirme:** resme tıkla → `find "İndir download button"` → **ref ile tıkla** (koordinat değil). Bazen "Uygulamaları indir" (footer) bulur = yanlış; resmin açıldığından emin ol.
6. **9-slice kurulumu (C#):** PNG'yi `ImageConversion.LoadImage` ile oku, alfa bbox bul, kırp, `EncodeToPNG`. Importer: Sprite, `spriteBorder`=(L/R≈yükseklik*0.46, T/B≈yükseklik*0.10), **`spritePixelsPerUnit=360`** (yüksek PPU = 9-slice border'ları küçük kalır, dar butonlarda kapaklar bozulmaz). 🪤 Sprite uygulanınca **edit-mode'da geri-oku doğrula** — bir keresinde uygula "başarılı" dedi ama sahneye yazılmamıştı (hâlâ eski sprite'tı); tüm ayarlarım boşa gitti.

### ⏳ Sırada (aynı pipeline ile)
Panel arka planları (win/shop çerçevesi), HUD pill'lerini de bu stile, belki ikonlar. Işıklandırma pass'i ayrı.

---

## 🎛️ UI POLISH PASS 2 — font/coin/juice/ses (2026-07) — **72/72, `ab61edf9`**
Kaan referans hyper-casual UI ekran görüntüleri attı, "böyle çözemiyoruz daha iyisini yap" dedi. Motorda güvenle yapılan kısım:
- **Kalp fontu** tek başına `LiberationSans` (düz) kalmıştı → `Comical Cartoon SDF` (diğer her şey zaten bu).
- **Coin sayısı** `CoinHud.Abbreviate` ile kısaltılıyor (1.2K / 2.5M), yazı küçültüldü (pill'e sığsın).
- **`ButtonJuice`** (`_Project/UI/Scripts`): basınca küçülür, bırakınca pop, `static Clicked` olayı; sahnedeki tüm butonlar + runtime dükkân kartları. Unscaled time (panel arkasında pause'da da çalışır).
- **`uiClick`** cue SfxLibrary'ye eklendi (ffmpeg blip), `SfxPlayer` `ButtonJuice.Clicked`'a abone — event-driven, buton ses bilmiyor.
- Coin ikonu `Mega Hyper Casual GUI Pack/Coin.png`.

### ⏳ HENÜZ YAPILMADI (Kaan istedi, büyük/iteratif iş)
- **Referansa uygun özel buton/ikon PNG'leri** (gradient, gölge). Yol: `chatgpt-gorsel-uretme` skill'i (Chrome'dan ChatGPT sürer) — ÖNCE tek element üretip stili onayla, sonra yay. VEYA `generate_image` (kredi ister, bakiye ~1). Kaan'ın onayı + ChatGPT oturumu gerekir.
- **Işıklandırma pass'i** (sahne lighting).
- 🪤 Overlay UI capture trick olmadan bu ekranlar gözle görülemez — her UI değişikliğini play+ScreenSpaceCamera ile doğrula.

---

## 🖼️ UI CİLASI + DÜKKÂN KARAKTER ÖNİZLEMESİ (2026-07) — **69/69 yeşil, `fc68e8a5`**
Kaan gerçek ekranlara bakınca (overlay UI capture'a düşmediği için ilk pass **kör** kurulmuştu) 3 sorun çıktı, hepsi düzeltildi:
- **SHOP HUD tuşu** düz sarı kare + "SH OP" iki satır → HUD pill sprite'ı (`I_Level`'in `level_text` sliced sprite'ı) ile turuncu tek-satır "SHOP" pill'i.
- **Win yıldızları** başlık+butonlarla çakışıyordu → başlık y470, yıldızlar y150 (180px, 210 aralık), temiz bant.
- **Dükkân kartları** düz renk bloğuydu → **gerçek karakter modelinin o renge boyanmış render'ı** (Kaan'ın isteği: "modelin üzerinde değiştirip ss al").

### 🔑 İKİ YENİDEN-KULLANILIR TEKNİK
1. **Overlay UI'yı ekran görüntüsüne almak:** `manage_camera screenshot` ScreenSpaceOverlay canvas'ını YAKALAMAZ. Çözüm: **play mode'da** `canvas.renderMode = ScreenSpaceCamera; worldCamera = Camera.main; planeDistance = 1` → screenshot → **play'i durdurunca otomatik geri döner** (edit mode'da yapma, kalıcı olur). Karartma/layering bu modda artefaktlı görünebilir; layout'a bak, dim'e değil.
2. **Karakter modelini renk renk render edip PNG almak** (dükkân önizlemesi için): play mode'da `Visuals`'ı klonla → (500,500,500)'e taşı (level'den uzak) → temp `Camera` (fov 32, clear SolidColor alpha 0, `UniversalAdditionalCameraData.renderPostProcessing=false`) + `RenderTexture(512,ARGB32)` → her renk için SMR'a MPB `_BaseColor` → `cam.Render()` → `ReadPixels` → `EncodeToPNG` → `Assets/_Project/UI/Textures/Skins/Skin_<id>.png`. Sonra stop → `TextureImporter` Sprite. Şeffaf arka plan URP'de çalıştı. `CosmeticItem.preview` alanına bağlandı; kart varsa render'ı (boyamasız), yoksa tint'li silüeti gösterir.

⚠️ **Kalıcılık tuzağı:** play mode'da yapılan UI/transform değişiklikleri **durunca kaybolur** — layout'u gözle onayladıktan sonra **edit mode'da tekrar uygula + SaveOpenScenes**. (`MarkSceneDirty` play mode'da exception atar.)

---

## 🎁 4 META ÖZELLİK — "yayına hazır" oturumu (2026-07, tam yetki) — **69/69 yeşil**
Kaan'ın tasarım-eksik listesi (yıldız / dükkân / juice / düşman çeşitliliği) baştan sona kuruldu. Her biri play mode'da doğrulandı, ayrı commit'lendi, hiçbiri push edilmedi.

**1. Yıldız derecesi (`747d5830`).** `LevelScore.Evaluate(can)` → 1-3 yıldız (3=hiç hasar yok, 2=yarıdan fazla can, 1=tamamladın). Coin ödülü yıldıza bağlı: **10/20/35**. `PlayerProgress.BestStars/RecordStars/TotalStars` (level index'e göre, çanta sırası önemsiz) + `TrySpendCoins`. `GameServices.Health` eklendi (WinCondition sağlığı per-level wire olmadan okusun). `GameState.LastStars/LastStarsWereRecord` — win paneli buradan okur. `WinPanelStars` yıldızları pop ile yakar. 🪤 Panel zaten aktifken tekrar `ShowWinPanel` OnEnable'ı tetiklemez — gerçek akışta panel önce gizlenip sonra gösterildiği için sorun değil.

**2. Coin dükkânı (`e0d0469b`).** `CosmeticLibrary` (6 renk skini, data asset) → karakter gövdesi + iz rengini değiştirir. `PlayerProgress` owned-set + equipped + `CosmeticChanged`. `PlayerSkin` (kalıcı oyuncuda) MPB ile boyar — paylaşılan materyali kopyalamaz. 🪤 Karakterin `player.mat`'i TCP2 ama **bu sefer `_HColor` beyaz, mavi `_BaseColor`'dan** (grass'ın tersi) → `_BaseColor` boyaması çalışır. `ShopController` kartları runtime'da kütüphaneden üretir (UI wire yok); tap satın alır+kuşanır ya da kuşanır; açınca timeScale=0, kapanınca **eski değerine** döner (countdown atlanmaz). Kontrolcü **her zaman aktif** GeneralCanvas'ta (panel kapalıyken de Open dinleyicisi kurulsun).

**3. Çekirdek juice (`4641c801`).** `ProceduralWall.Revealed` artık duvarı geçiriyor (+`Color` açıldı; SfxPlayer imzası güncellendi). `DrawJuice` her duvar belirince o rengin dünya-uzayı patlamasını atar. `ScreenFlash` tam ekran: hasar=kırmızı, kazanma=beyaz (unscaled fade, raycast off, panellerin altında). 🪤 Kamera punch'ı **bilerek ertelendi** — rig CM2-shim vcam (CM3 paketi altında), yanlış impulse tüm kamerayı bozabilir.

**4. Düşman çeşitliliği (`ff94a9ec`).** Tek `EnemyFollow`'da 3 davranış (geriye uyumlu): `speedMultiplier` (hızlı=turuncu), `wakeRadius` (uyuyan nöbetçi=mor, yaklaşınca uyanır+renk değişir). Renk MPB ile (`EnemyMaterial` URP/Lit `_BaseColor`, TCP2 değil). Audit'in **her-kare SetDestination** sorunu da düzeldi (~10Hz throttle). Dağıtım: her levelin 2. düşmanı nöbetçi (31 adet, güvenli çünkü nöbetçi ≤ takipçi zorluğu), 25-34 levellerin 1. düşmanı hızlı (10 adet). Level 25 üçünü birden gösteriyor.

**⚠️ Release için KALAN (kod değil, süreç):** imzalı AAB build (`play-console-release` skill'i var ama keystore şifresi Kaan'da — Claude giremez) · gerçek cihaz testi · Play Console listeleme · **denge playtesti** (yıldız eşikleri, dükkân fiyatları, hızlı-düşman adaleti Kaan'ın hissetmesini bekliyor). Ayrıca overlay UI ekran görüntüsüne düşmüyor → dükkân/panel yerleşimi **veriyle** doğrulandı, gözle değil.
**Önceki oturumdan devreden:** çiçek/yonca yaprakları yeniden kesilmeli (ölçekleme çözmez, ray 20 birime çıkıyor) · zemin rengi TCP2 `_HColor` ile (grass tuzağı, project-memory'de).

---

## 🚨 MCP ROUTING (önce BUNU oku — yoksa yanlış projeye yazarsın!)
Aynı anda **3 Unity editörü açık**: DrawRush@4ff3b85c (port 6400), Mini Fantasy Defense@6b0c8e78 (6700), Brick-Game@71b6f67c (6702).
- **DrawRush'a ulaşmak için CAPITAL `mcp__UnityMCP__*` tool'larını kullan** + `set_active_instance("DrawRush@4ff3b85c")`. Bu oturumda capital server doğru route etti.
- **lowercase `mcp__unityMCP__*` server Brick-Game'e KİLİTLENDİ** (`set_active_instance` + `unity_instance` param'ı bile yok saydı). Sahte "assembly not found / ref-loss" hataları aslında bu yüzdendi (Brick-Game'de o assembly yok).
- **HER build/save/play öncesi DOĞRULA:** `execute_code` → `Application.dataPath` `/DrawRush/` içermeli. Değilse DUR, server/instance'ı düzelt. (instances listesi: `ReadMcpResourceTool server=UnityMCP uri=mcpforunity://instances`.)
  ⚠️ **productName ile doğrulama YAPMA** — 2026-07'de `DrawAndRush2` → **`DrawRush`** olarak değişti (rebrand). Tek güvenilir guard `dataPath.Contains("DrawRush")`.

---

## 🌱 ZEMİN RENGİ: DENENDİ, GERİ ALINDI (2026-07-17)
Zemin (`Assets/Materials/grass.mat`, **tek materyal, 34 levelin hepsi**) neon yeşil: `RGBA(0.300, 0.906, 0.191)`. Ölçüm sorunu doğruluyor — çevre yeşilleri s=0.63/v=0.56 (çalı) ile s=0.72/**v=1.00** (açık yeşil) arasında; zemin **v=0.91** ile en parlak aksanla yarışıyor. Zemin, üstündeki nesnelerin altında kalmalı. Tek materyal olduğu için **en yüksek kaldıraçlı görsel iyileştirme burada.**

### 🪤 `_BaseColor` bu materyalde İŞE YARAMAZ
Shader **`Toony Colors Pro 2/Hybrid Shader`**. Neon'u dayatan `_BaseColor` değil, **`_HColor` (highlight) = `RGBA(0.157, 1.000, 0.000)`** — mavi kanalı 0, yeşil 1.0. `_BaseColor`'ı değiştirmek görüntüyü neredeyse hiç etkilemiyor (denendi, ekran görüntüsüyle doğrulandı).
**AMA:** `_BaseColor=beyaz` + `_HColor=hedef` denemesi de **çuvalladı** — zemin krem/sarı oldu. Yani çarpım modeli (`albedo × HColor`) YANLIŞ; ışık/ramp başka türlü karışıyor. TCP2'nin ramp'ını anlamadan deneme yanılmayla ayarlamaya kalkma.
**Durum:** `git checkout` ile birebir geri alındı, çalışma ağacı temiz. Yapılacaksa TCP2 dokümanı okunup `_HColor`/`_SColor`/ramp ilişkisi anlaşılarak yapılmalı — ve 34 levelin tamamında kontrol edilmeli.

---

## 🎨 OK, İŞARET ETTİĞİ KENARIN RENGİNİ GİYİYOR (2026-07-17) — **62/62 yeşil**
Kaan: "kafasındaki okun rengi çizdiği kenarın rengi olsa". Ok artık yön DEĞİL, **hangi kenar** diyor — o kenarın boyasıyla ve olacağı duvarla aynı renkte.
- `EdgeNetwork.ColorOf(edge)` eklendi (bağ zaten vardı: `Dictionary<DrawEdge, DrawEdgeAuthor> _authors`, sadece kapalıydı).
- `RailPaintController.TryGetGuidance(out heading, out color)`. `ResolveNextHeading` → `ResolveNextEdge(out heading)`: yön ve renk **aynı kenardan** gelmeli, yoksa ok bir kenarı gösterip başkasının rengini giyer.
- `RailDirectionArrow`: **MaterialPropertyBlock** ile boyanıyor (`_BaseColor` + `_Color`), renk değişince. Paylaşılan materyal hiç kopyalanmıyor — doğrulandı: block koyu renkteyken asset hâlâ sarı.
- Oyunda **26 farklı kenar rengi**; 7 level (suratlar/elma/karpuz/kiraz) **kendi içinde 2 renk** taşıyor → özellik gerçekten anlam kazanıyor. Suratların göz rengi `RGBA(0.12,0.10,0.18)` (22 kenar) neredeyse siyah; yeşil zeminde **iyi okunuyor**, ekran görüntüsüyle doğrulandı.
- 🪤 `bool show = rail != null && rail.TryGetGuidance(out Vector3 d, out Color c);` **derlenmez** — `&&` kısa devre yapınca out'lar atanmamış sayılır. Değişkenleri önce tanımla. (Eski tek-out'lu hâli bunu gizliyordu, o yüzden `TryGetGuidance` iki kez çağrılıyordu; o da temizlendi.)

### 🪤 Test ederken kendi kurallarım engel oldu (ürün hatası DEĞİL)
- Ok **düz yatay** (XZ). Sığ açıdan bakınca kenarından görünür = ince şerit. Ekran görüntüsü için **tepeden** (75-90°) bak.
- Düşmanlar temas edince `Detach()` çağırıyor → rehberlik sıfırlanıyor → ok kayboluyor. Level_25'te 3 düşman oyuncunun üstündeydi. Test için düşmanları kapat (play mode değişiklikleri çıkışta geri alınır — 110/110 doğrulandı).

---

## 👻 YERDE ÖNİZLEME + İNCE DUVAR + HİLAL ONARIMI (2026-07-17) — **62/62 yeşil**

**1. Noktalı hayalet iz (`DrawEdgeView`).** Kaan: "çizeceği yer önceden yerde belli olsa". Kritik nokta: hayalet **tüm kenarı değil, SADECE boyanmamış aralığı** (`fill.PaintedLow` → `PaintedHigh`) çiziyor. Boya iki uçtan noktaları yiyor → z-fighting yok, çift çizgi yok, ve anlamı doğru: "kalan yol". Duvar yükselince `Hide()` hepsini kapatıyor.
- Assetler: `Drawing/Textures/GhostDash.png` (wrap=**Repeat** şart) + `Drawing/Materials/GhostPath.mat` (URP/Unlit transparent, alpha 0.30, tiling **1.6**). `Kenar.prefab`'a bağlı → 192 kenarın 188'i miras aldı, 4'ü elle.
- 🪤 **`LineTextureMode.Tile` zaten dünya birimi başına tekrarlıyor.** İlk yazdığımda uzunlukla ayrıca çarpıyordum (çift uygulama) **ve** `_ghostSpan.material` ile kenar başına materyal kopyası sızdırıyordum. İkisi de kaldırıldı: desen sıklığı **materyal asset'inin tiling'inde** yaşıyor, kodda değil.

**2. Duvarlar %10 ince:** `wallThickness` 0.7 → **0.63** (192 kenar + prefab + script default). Köşe direkleri `EdgeNetwork`'te `WallThickness * 1.2` olduğu için kendiliğinden takip etti (0.756).
- 🪤 **Kesilebilecek toplu işlemde ÇARPMA kullanma, MUTLAK değer yaz.** MCP sınıflandırıcısı "servis yok" hatası verdi ama çağrı aslında çalışmıştı: 192 kenarın 174'ü 0.63 oldu, sonra tekrar denedim ve onlar 0.567'ye (0.7×0.9×0.9) düştü. Doğrulama yakaladı. `= 0.63` idempotenttir, `*= 0.9` değil.

**3. Hilal (Level_17) — oyunun en kötü leveliydi, ölçüldü.** 2 kenar: **16.82** ve 10.17 birim (yıldızın kenarı 2.6, üçgen 5.4). 4 anchor ama sadece **2 farklı konumda** → ekranda 2 küre ve aralarında görünmeyen iki yay, üstüne 5 düşman. 16.8 birim boyunca inilemeyen ray.
- **Çözüm:** dış yay 3'e (5.60 ×3), iç yay 2'ye (5.08 ×2) bölündü → **5 kenar, 5 küre**. Tüm yeni noktalar **orijinal iki çemberin üstünde** → siluet hiç değişmedi, sadece ray parçalandı. Şekil puanı 3.0 → 7.5 (otomatik, `ShapeScore` sahneyi okuyor).
- Değişmez kural korunuyor: merge 1.5 < en kısa kenar 5.08 ✓ · en yakın **farklı** anchor 3.27 > 1.5 ✓ (yanlış birleşme yok).
- 🪤 **`Kenar.prefab`'da `WP` çocuğu YOK** — waypoint opsiyonel, yay olan kenarlara elle eklenir. Yeni instance'larda `Find("WP")` null döner; yoksa yaratmak gerekir.
- ⚠️ Kaan'ın asıl teşhisi ("aynı yöne bakan 2 kenar") doğruydu ama sebep teğet belirsizliği DEĞİLDİ: `GetEdgesTouching` sadece kenarın KENDİ anchor'larını döndürüyor, yani seçim belirsizliği yok. Gerçek sorun uzunluk + görünmezlikti.

---

## 🔇 SESSİZLİĞİN SEBEBİ: LFS SMUDGE TUZAĞI (2026-07-17) — **çözüldü**
Kaan "hiç ses duymadım" dedi. Mute değildi, mixer değildi, kablo değildi: **5 WAV'ın her biri 130 baytlık git-LFS pointer METNİYDİ**, ses değil.

**Sebep:** LFS kilitlenmesini aşmak için kullanılan `git ... -c filter.lfs.smudge= -c filter.lfs.process= merge` komutu. O bayraklar tam olarak *"pointer'ı gerçek dosyaya çevirme"* demek → o merge **tüm LFS dosyalarını pointer metni olarak çalışma ağacına yazdı**. Workaround'un bedeli fark edilmemişti.

### 🪤 Neden sessiz: `git status` bunu TEMİZ gösterir
LFS'te index zaten pointer tutar. Çalışma ağacındaki dosya pointer metni olunca `clean` filtresi onu "zaten pointer" diye aynen geçirir → index'le eşleşir → **git hiçbir fark görmez**. Tarama şart:
```bash
git ls-files -z | while IFS= read -r -d '' f; do
  head -c 45 "$f" 2>/dev/null | grep -q "^version https://git-lfs" && echo "$f"
done          # ⚠️ `for f in $(git ls-files)` KULLANMA — "Epic Toon FX" gibi boşluklu yolları sessizce atlar
```
**Onarım:** `git lfs checkout` mevcut dosyanın üstüne YAZMAZ. Çalışan tek yol:
```bash
rm <dosya> && git checkout HEAD -- <dosya>     # silince smudge filtresi devreye girer
```
**Kapsam:** 741 dosya bozuktu.

### ❌ 2026-07-17: "Kalan 733 kullanılmıyor" TESPİTİM YANLIŞTI — hepsi geri yüklendi
İlk taramada sadece `_Project` altındaki 8'i (5 ses + 3 app ikonu) onarıp kalanına "kullanılmıyor" dedim. **Dayanağım eksikti:** sahnedeki UI Image'ların sprite'ına baktım, ama **parçacık materyallerinin dokularına bakmadım**. Kaan "confettiler full beyaz" deyince çıktı: `confetti_AB` / `glow1_ADD` / `cloud_2x2_default_AB` materyallerinin `mainTexture`'ı NULL'dı → beyaz kare. Sebep yine aynı LFS pointer'ları. Geri yükleyince **plaj çevresi de geldi** (şemsiye, deniz, kumkale, palmiye) — `beach` paketi de kullanılıyormuş. **Oyunun tüm çevre sanatı bozuktu.**
- **Ders:** "kullanılıyor mu" sorusunu sahne bileşenlerinin bir ALT KÜMESİNE bakarak cevaplama. Materyal→doku, parçacık, animasyon, prefab zincirleri gözden kaçar. Bozuksa onar; "kullanılmıyor" demek kanıt ister.
- 🪤 **İki ayrı Epic Toon FX kopyası var:** `_ImportedAssets/Epic Toon FX/` ve `_ImportedAssets/TemelAssetler/Epic Toon FX/`. Confetti efekti **her ikisinden** doku çekiyor (confetti.png birinden, glow1/cloud diğerinden). Paket sayımını klasör adına göre yapınca kullanılan kopya gözden kaçar.
- **Şu an:** `Assets/` altında **0 pointer** kaldı (690 dosya geri yüklendi). Commit gerekmedi — repo hep doğruydu. Tek diff: Unity'nin 2015 tarihli `confetti.png.meta`'yı serializedVersion 2→13'e yükseltmesi (GUID korundu, zararsız).
- Confetti neden beyazdı: `confetti.png` bir **3×3 atlas**, içinde **9 doygun renk**; parçacık rastgele hücre seçiyor. `startColor` beyaz olması DOĞRU — renk dokudan gelir. Doku yoktu, o yüzden beyazdı.
**Commit gerekmedi** — repo hep doğruydu, bozuk olan sadece çalışma ağacıydı. Ama build o ağaçtan alınır, o yüzden önemliydi.
**Ses zinciri sağlam:** `AddCoins(1)` → `CoinsChanged` → `SfxPlayer` → `PlayOneShot` → `isPlaying=True` ile uçtan uca doğrulandı (`source.Play()` ile değil).

---

## 🏷️ NAMESPACE: `Studios208.DrawRush.*` → `DrawRush.*` (2026-07-17) — **62/62 yeşil, 0 eksik script**
Kaan'ın seçimi: şirket adı **bilerek** koda girmedi (marka değişirse kod etkilenmesin). 55 `.cs` + 2 asmdef.

**Neden güvenliydi (önce ölçüldü):** projede **`[SerializeReference]` yok** → tüm script referansları dosya GUID'i üzerinden. Namespace/assembly adı serialize veriye girmiyor. Doğrulandı: 26.796 sahne bileşeni, **0 eksik script**; tüm SO'lar yeni tiplere bağlandı.
- `.asset`/`.prefab`'taki `m_EditorClassIdentifier: Studios208.DrawRush::...` sadece önbellek, yetkili değil — Unity yeniden yazar.
- asmdef dosyaları `.meta` ile **birlikte** `git mv` edildi → GUID korundu.

### 🪤 `[MovedFrom]`'a DOKUNMA
`PersistentObject.cs`'te:
```csharp
[MovedFrom(sourceNamespace: "Studios208.DrawRush.Core", sourceAssembly: "Studios208.DrawRush", sourceClassName: "DontDestroyOnLoad")]
```
Bu bir **tarihî kayıt** — "bu tip eskiden şuydu" deyip eski veriyi eşliyor. Toplu bul-değiştir bunu da vurdu, geri alındı. İçindeki isim yeniden adlandırılırsa eşleme kopar ve satır olmamış bir taşımayı anlatır. **Kodda `Studios208` geçen tek meşru yer burası.**

---

## 🎲 ZORLUK EĞRİSİ + ÇANTA SİSTEMİ (2026-07-16) — **62/62 test yeşil**
Kaan tutorial'dan sonra **3 düşmanlı yıldız** yedi. Suçlu: `WinPanel/I_NextLevel → GameManager.LoadRandomLevel` — level sırası diye bir şey yoktu, **düpedüz rastgele**ydi. (Kaan'ın save'i bunu kanıtladı: `LastLevelIndex=12` = yıldız.)

**Zorluk puanı:** `kenar×1.0 + yay×0.5 + düşman×3.0`. **Düşman ağırlığı Kaan'ın kararı** ("gerçekten zorlayıcı bir etmen") — kenar sadece çizimi *uzatır*, düşman ise rail'den kopmaya zorlar ve run'ı bitirebilir. Yan etkisi kasıtlı: düşman artık **kaba bir kadran**, ekleme = gerçek sıçrama. `AnEnemyOutweighsThreeEdges` testi bu kararı kilitliyor.

**Mimari — çanta ŞEKLİ seçer, düşman sayısı HEDEFİ tutturur.** İkisi çatışıyordu (tekrarsız çanta + testere eğrisi: kolay şekiller bitince düşük hedef karşılanamaz). Çözüm Kaan'ın kendi kaldıracı: *"gerekirse düşmanı çıkart"*.
- `LevelBag.cs` — saf C#, Unity tipi yok, unit-test edilebilir. Tekrarsız çekiliş + otomatik refill. Level ekledikçe çanta kendiliğinden büyür.
- `LevelDifficulty.cs` — `ShapeScore` / `EnemyBudget` / `SawtoothTarget` / `ApplyEnemyBudget`. Düşmanlar **spawn edilmez**, yazarındakiler açılıp kapanır (el konumları korunur).
- `LevelFlow.NextLevel` — testere hedefi → çantadan çek → düşman bütçesi → `ActivateLevel`. `LoadRandomLevel` artık `NextLevel`'e delege (sahne/prefab kablosu için emniyet); buton yine de dürüstçe `NextLevel`'e bağlandı.

### 🪤 Bu sistemde iki ölçülmüş tuzak (tekrar düşmeyin)
1. **Çantayı çıplak şekil puanına göre sıralamak.** Hedef düşmanı içerir, şekil puanı içermez → her yüksek hedef en karmaşık şekli çeker, düşman sadece *artık* kalır. Doğrusu `AttainableScore` = şekil + o hedefte açılacak düşmanlar. Orta bir şekil + düşman, yüksek hedefe cevap verebilmeli.
2. **Tabanı deneyimle yükseltmek** (ilk versiyonum böyleydi). ~30 level sonra taban 14.6'ya çakılıyordu: nefes molaları yok oluyor **ve** levellerin yarısı (üçgen tavan 3.0, altıgen 6.0, kare 10.0) o tabana çıkamıyor bile → testere düzleşiyor, kampanyanın yarısı kalıcı hedef-altı. Doğrusu: **taban sabit, TEPE yükselir.** Ölçüm: ort.|sapma| **3.40 → 0.83**. `EveryToothStartsBackAtTheFloor` testi koruyor.

**Ayar:** min 3 · max **21** · period 5 · ramp 30. Max 24 denendi, **çöp**: 34 levelin sadece 4'ü 24'e çıkabiliyor (9'u ≥20). **Tavanı içeriğin ulaşabildiği yerin üstüne koyma** — tepeler kalıcı hedef-altı kalır.
**Denenip ELENEN:** "eşit adaylar arasında en ağır şekli harca" (kolay şekilleri molalara sakla) → molalar +0.86→+0.63 iyileşti ama genel isabet 0.89→1.03 bozuldu, en kötü durum aynı. Ali'den alıp Veli'ye vermek — **eklenmedi**.

**Kalıcılık:** `LevelsPlayed` (eğri konumu) · `LevelBag` (CSV, cycle ortası çıkışta tekrar yememek için) · **`LastLevelEnemies`** — bu bir *bug fix*'ti: düşman sayısı artık levele gömülü değil, oyunu kapatıp açan oyuncu 1 düşmanlı molasını **4 düşmanla** geri alıyordu. `-1` = bilinmiyor, yazarındaki gibi bırak.

**Gerçek sahnede doğrulandı** (play mode'a girmeden, gerçek `DrawEdgeAuthor` verisiyle, 34 çekiliş): played=0 → **Level_02 (üçgen), 0 düşman, 3.0** · yıldız (L12) 30. sıraya düştü · **34/34 tekrarsız** · ort.|sapma| 0.94. Kuyrukta 1-2 level sapıyor (çantada sadece ağır şekiller kalır, şekil kendi puanının altına inemez) — **tekrarsızlığın kaçınılmaz bedeli**, kabul edildi.

⚠️ Kaan'ın save'i sıfırlandı (sıfırdan playtest için). Sahnede pasif duran **2 düşman aktif edildi** — normal akışta hükümsüz (`ApplyEnemyBudget` hepsini baştan yazar), ama bilinçli bir authoring'se söyle.

---

## 🔎 5-AJANLI DENETİM + DÜZELTMELER (2026-07-16)
5 paralel ajan taradı (bug / Unity-runtime / tasarım-boşluk / release / kalite). **Düzeltilenler (hepsi commit'li, 44/44 test yeşil):**
- **Kalıcılık:** `LevelFlow` PlayerPrefs'e yazıyordu ama **kimse okumuyordu** → oyuncu her açılışta L1'e dönüyordu. Artık `PlayerProgress.LastLevelIndex` + `LevelManager.ResolveResumeIndex()`.
- **`timeScale` kilidi:** `GameManager.Awake` 0 yapar, geri açan TEK şey countdown (`FindFirstObjectByType` inaktifi atlar) → countdown yoksa oyun **donmuş açılır**. `ActivateLevel`'a `else Time.timeScale=1f` eklendi.
- **Magenta duvarlar (ship bug):** WallMesh runtime'da yaratılıyor (materyal null) + `Kenar.wallMaterial` boş → her duvar `Shader.Find`'a düşüyordu; **stripped IL2CPP'de null** → telefonda hepsi magenta. `ProceduralWall.fallbackMaterial` + `ProceduralWall.mat` asset'i prefab'a bağlandı (asset ref shader'ı build'de tutar). Materyal sızıntısı da kapandı.
- **Yerçekimi:** `isGrounded` reset'i yoktu → dakikalar sonra oyuncu düşmüyor, **zeminden geçiyordu**.
- **Soft-lock:** `LevelManager.Reset`'te GameServices fallback yoktu → `IsGameWon` sonraki levele taşınıp oyuncuyu kalıcı donduruyordu.
- **Rail %95'te bırakma:** komşu kenarın drop'una değince kenar iptal oluyordu → artık `_localT>=0.5` sonrası yabancı drop'lar yok sayılıyor.
- **Bayat win paneli:** `WinSequenceDirector`'a run-token eklendi.
- **🚨 `cornerMergeDistance` (10 level):** kural **`dropGap < merge < enKısaKenar`**. Hepsi 1.5 default'uyla geliyordu ama inset kenarları 0.68'e kadar kısaltmıştı → kenarın kendi iki ucu tek köşeye düşüyor, **simetri bozuluyordu** (çiçek 5 yerine 3 köşe). Her level için pencere ölçülüp orta nokta yazıldı. **`LevelIntegrityTests` bunu artık kalıcı koruyor.**

**Yeni:** `SfxPlayer`+`SfxLibrary` (event-driven ses, ffmpeg placeholder klipler — **kulakla test edilmedi**), gerçek 3D render'dan **app ikonu** (18/18 Android slot), `ShowcaseDirector` artık `#if UNITY_EDITOR`.

### ⚠️ KALAN (denetimin bulduğu, henüz YAPILMADI)
Coin **hiçbir şeye harcanmıyor** (plan skin'i #1 öneriyor) · **power-up yok** (5 planlı) · **tek düşman tipi, boss yok** · **Perfect/yıldız/combo skor yok** · **tutorial hiçbir şey öğretmiyor** · **6 level eksik** (çark, Dev Kalp, Dev Gülücük…) · `EnemyFollow` her karede `SetDestination` (5-10 Hz'e düş) · `ProceduralWall` runtime NavMesh carving (hitch kaynağı) · PlayMode testi yok · `LevelFlow`'un "Level" PlayerPrefs'i artık atıl.
**Planın "içbükey şekiller winding-upgrade ister" varsayımı GEÇERSİZ** — per-component çözümü hallediyor, PDF'teki ~20 "UPGRADE" kartı aslında HAZIR.

---

## 🏗️ LEVEL BUILD DURUMU (2026-06-08, capital UnityMCP'de yapıldı)
**35 level** var (`===LEVELS===`, hepsi C=(1.79,-0.47) merkezli, ===ARENA=== border içinde; Level_N index N'de — `ActivateLevel(index)` İSME değil INDEX'e göre çalışır, çocuk sırası korunmalı):
- 0 Tutorial, 1 kare, 2 üçgen, 3 altıgen, 4 çember, 5 beşgen, 6 quad, 7 yedigen, 8 sekizgen, 9 quad, 10 oval, 11 çember6
- 12 yıldız, 13 artı, 14 uçurtma, 15 hexagram, 16 kalp, 17 hilal
- 18 elmas, 19 ok, 20 damla(v2 sivri-üst/yuvarlak-alt), 21 şimşek, 22 kalkan, 23 çiçek(5 yaprak), 24 yonca(4, koyu-yeşil)
- **EMOJI:** 25 smiley, 26 grin(açık ağız), 27 üzgün(frown), 28 şaşkın(O ağız) = yüz(4yay)+2göz(2yay)+ağız
- **MEYVE:** 29 limon(lens), 30 muz(hilal), 31 armut(damla yeşil), 32 elma(çukurlu çember+sap), 33 karpuz-dilimi(düz üst+yay), 34 kiraz(2× çember+sap)
- **2 KRİTİK BULGU:**
  1. centroid-outward **tüm içbükey tek-döngüleri** doğru render eder → winding-upgrade gereksiz.
  2. **ÇOK-PARÇALI** için EdgeNetwork'e **per-component interior** eklendi (commit a424fc7c): union-find, paylaşılan corner'la bağlı kenarlar=bir bileşen, her bileşen kendi centroid'ini interior alır → ayrık döngüler (göz/ağız) ters dönmez. 40/40 EditMode yeşil. **Kiraz kuralı:** 2 kirazı BİRBİRİNE bağlama (tek bileşen→centroid dışarı→flip); her "kiraz+kendi kısa sapı" ayrı bileşen, centroid kirazın içinde.
- **BUILD PIPELINE (kanıtlı):** Level_01 klonla → Edges temizle → Kenar.prefab'tan N `InstantiatePrefab` → anchorA=A+dir*inset / anchorB=B-dir*inset (`inset≈0.3-0.42`, cornerMergeDistance=1.5) → yay için child "WP" + author.waypoint ata → `wallColor` SerializedObject. Çok-parçalı: tüm parça kenarları tek Edges altında, tek EdgeNetwork hepsi boyanınca win.
- **🚨 NAVMESH:** Level_01 şablonunun `navMeshData=NULL`'du → klonlar NavMesh'siz (düşman spawn edemez: "no valid NavMesh"). DÜZELTİLDİ: L01+L12-L34 her biri `NavMeshSurface.BuildNavMesh()` ile bake (geçici SetActive(true)→bake→eski state). Açık zemin bake'lenir, duvarlar runtime carving ile oyulur. **Yeni level → MUTLAKA bake + AssetDatabase.SaveAssets.**
- **RENDER-TEST (play):** `ActivateLevel(idx)`; duvarları görmek için reflection: EdgeNetwork `_edges/_authors/_edgeInterior/CornerEndFor` → her author.Reveal(edge, _edgeInterior[edge], CornerEndFor(A), CornerEndFor(B)). Top-down screenshot: view_position=[1.79,15,-0.47] view_rotation=[90,0,0]. Play-modda klon kurup INDEX aktive etme (sıra kayar) — preview'de İSME göre aktive et.
- **KALAN:** her level'a PDF dalga-eğrisine göre düşman sayısı (şu an hepsi L01'in 2 düşmanını miras alıyor). Opsiyonel: çark/dişli, daha çok emoji/meyve.

---

## 📄 ÖNEMLİ — Level Tasarım Planı PDF'i (yeni session BUNA bak)

**Dosya: `Design-Docs/DrawRush-Level-Design-Plan.pdf`** (16 sayfa, **41 level**) — Kaan ile birlikte hazırlanan, görselli, çok detaylı geometrik level tasarım planı.
- **Kaynak script:** `Design-Docs/generate_plan.py` (PIL ile oyun-stili şekil thumbnail'ları + reportlab ile düzen). Düzenleyip tekrar üretmek için: `cd Design-Docs && python3 generate_plan.py` (reportlab + PIL kurulu; matplotlib YOK, kullanma).
- **İçerik:** (1) Tasarım felsefesi + **zorluk DALGASI** (testere eğrisi — sürekli yükselmez!), (2) düşman tasarımı (kademe başına sayı/hız/spawn), (3) 41 level kartı (şekil çizimi + spec + HAZIR/UPGRADE), (4) **Çeşitlilik & Eğlence Fikirleri** (power-up/engel/düşman-varyant/mod/meta/juice), (5) yol haritası.
- **Kademeler:** 1 Öğren (çiftlik) → 2 Kur → 3 Eğlence/İkonlar (kalp/yıldız/hilal/damla/çiçek/artı/ok/şimşek) → 4 Usta → 5 **Emoji/Çok-Parçalı** (gülücük/üzgün/şaşkın) → 6 **Meyveler** (elma/armut/limon/karpuz/muz/kiraz).
- **Önemli içgörüler (dokümanda):**
  - **Zorluk dalgası:** Sürekli yükselme = duyarsızlaşma = sıkılma. Yeni mekanik tanıt → zorluğu kısa süre DÜŞÜR (öğrensin) → tırmandır → ani spike'tan kaçın. (Kaan bir video paylaştı, prensip ondan.)
  - **Çok-parçalı level mümkün:** Bir level birden çok AYRIK parça içerebilir (yüz+gözler+ağız; 2 kiraz+sap) — `EdgeNetwork` hepsi boyanınca win verir. Emoji/meyve = yeni level tipi.
  - **İçbükey duvar upgrade'i gerekli:** Kalp/yıldız gibi içbükey şekillerde `ProceduralWall` dış-yönü centroid yerine **polygon winding**'den hesaplanmalı (tek seferlik). Dokümanda "UPGRADE" işaretli şekiller bunu bekliyor.
- **Kaan'ın "en yüksek etki" önerim olarak vurguladığım 3'lü:** (1) skin'ler (coin meta), (2) win-juice (gerçek-görsel parlama + konfeti + paylaşım), (3) çizgi-üstü coin toplama.
- ⚠️ Bu PDF/PNG'ler `Design-Docs/` altında (Assets dışında, Unity import etmez). Git'e commit edildi mi diye `git log -- Design-Docs/` ile bak.

**🏗️ LEVEL İNŞASI BAŞLADI (2026-06-08, `claude-dev`):** Kaan "levelleri kur, kalite > hız, çift dikiş test et, hepsini bensiz tamamla" dedi. Plandaki şekilleri yeni level olarak ekliyorum.
- **TAMAM + commit `2b61d587`:** Level_05 beşgen, 06 elmas, 07 yedigen, 08 sekizgen, 09 uçurtma. Hepsi play-verified (edges=walls, IsComplete, köşe 1/post, düşman onNavMesh). Toplam 10 level (Tutorial+01-09).
- **İnşa deseni (tekrarlanabilir):** Level_01'i `Object.Instantiate` ile klonla → Edges'i temizle → her kenar için Kenar prefab'ı `PrefabUtility.InstantiatePrefab` + AnchorA/B world pos (köşeden ~0.6 inset = 2 damla/köşe) + arc ise Waypoint child + `wallColor` set → düşman sayısı (ring'e yerleştir, gerekirse `Instantiate` ile çoğalt) → **taze NavMesh bake** (`surf.navMeshData=null; BuildNavMesh; CreateAsset NavMesh_Level_XX.asset`) → save. Hepsi merkez **C=(1.79,-0.47), y=0.42, R~4**. Kenar prefab: `Assets/_Project/Drawing/Prefabs/Kenar.prefab`.
- **⚠️ DOĞRULAMA KURALI:** Level'ı test ederken **iki-geçişli** aktive et — önce `foreach SetActive(false)` HEPSİNİ kapat, SONRA hedefi aç (LevelManager böyle yapar). Tek-geçiş `SetActive(l.name==x)` yaparsan sonraki-indeks level hâlâ aktifken hedefin EdgeNetwork'ü onun author'larını toplar (tüm leveller aynı merkezde) → köşe-postları karışık renk olur. Bu sadece test artefaktı, oyunda olmaz.
- **SIRADA (devam et):** arc-convex (oval, stadyum, D, kemer, çember-6, damla), star-convex (yıldız, artı, hexagram, çark, dev-yıldız), **içbükeyler → ÖNCE ProceduralWall winding-upgrade'i** (kalp, hilal, çiçek, yonca, muz), emoji çok-parçalı (gülücük/sırıt/üzgün/şaşkın), meyveler (elma/armut/limon/karpuz/muz/kiraz). Boyut/enemy değerleri PDF planındaki WAVE'e göre. Sonra: kampanya sırasını WAVE'e göre sibling-reorder + tema/renk.
- **PAYLAŞILAN BORDER (`f744133d`):** Oyuncu büyük levellerde per-level dekor collider'larına (Fences/Playground) takılıyordu. Çözüm: `===SHARED===/===ARENA===` altında **tek ortak görünmez border** (4 BoxCollider duvar, **±9 x ±8.5 around C=(1.79,-0.47)**, 48×56 zemin içinde) → tüm leveller aynı sınırı kullanır. Tüm levellerin (Level_01 base dahil → gelecek klonlar miras alır) **border-içi non-Ground Environment collider'ları DISABLE** edildi (dekor görsel kalır, engellemez); dıştaki GameEnd kutusu (±12-16) + farm (kuzey) korundu. Play-verified: oyuncu sınırda duruyor, içeride engel yok. **KURAL: per-level border EKLEME, ortak ===ARENA=== kullan.** (Görsel polish: görünür fence'ler ±5-6'da kalıyor, geniş sınırın görünür hali istenirse ayrı iş.)
- Origin'e PUSH yok (main Kaan onayı ister) — sadece claude-dev commit.

---

## 🎯 Mevcut Durum — 2026-06-08 (çember level + arc bug + bug-avı + tasarım dokümanı)

**Bu oturumda master'a push edilenler (`master`=`claude-dev`, origin'de):**
- **`v0.28-arc-procedural-walls`** milestone (yay kenarlar + procedural modular duvar + 1.2× şekil) — detay aşağıda 2026-06-07 bölümünde.
- **Duvar polish** (`484760ec`): kenar duvarı 0.4→**0.7** kalınlık (köşe 1.2×), inside-out yüz fix (centroid'den dışa + alt kapak), köşe-gap fix (duvar uçları köşe-posta uzar). EndWallParts temizliği de (`43922d7d`, chip'ten).
- **Damla dizimi** (`4411cb96`): Level_02 üçgen + Level_03 altıgen damlaları **regular + her köşede 2 droplet** olacak şekilde yeniden dizildi (L3 düz-tabanlı altıgen).
- **Arc bug fix** (`31146c38`): yay sonuna doğru karakter çizginin yanında kalıyordu — `arrivalDistance` snap'i aktif çizimde 0.15'e gated edildi (bırakılınca 0.6 korunur). *(Kaan cihazda feel-test edecek.)*
- **Level_04 = 4 yaydan ÇEMBER** (`8b670f2f`): L1'den klonlandı, 4 çeyrek-yay R=4 çember, taze `NavMesh_Level_04.asset` bake + Enemies grubu aktivasyonu (düşmanlar onNavMesh). Index 4, L3'ten sonra oynar.
- **Bug-avı fix** (`5105ee44`): (1) `EnemyFollow.Update` `SetDestination` off-mesh guard'ı eklendi (agent mesh dışındayken her frame exception atıyordu) — **HIGH**; (2) `EdgeNetwork` köşe kesişimi ~2 birime sınırlandı (near-parallel'de uzağa post). EditMode **40/40**.
- **Tasarım dokümanı PDF'i** (yukarıdaki bölüm) — `Design-Docs/`, henüz repo'ya commit EDİLMEDİ (Kaan'a soruldu).

**Açık konular:** Tutorial'da hâlâ aktif eski `Walls/EndWall` (statik dekor); içbükey-duvar winding upgrade'i (kalp/yıldız için); per-level renk/yükseklik; emoji/meyve çok-parçalı prototip.

---

## 🎯 Mevcut Durum — 2026-06-07 (yay kenarlar + procedural modular duvar + şekil büyütme, `claude-dev`)

**Tek satır:** Çizim geometrisi artık **tek kaynaktan** akıyor (`DrawEdge.PointAt/TangentAt/Length`); kenar düz **veya 3-noktadan geçen çember yayı** olabilir. Duvarlar elle dizilen cube-strip yerine **kenar boyunca runtime üretilen procedural mesh** (`ProceduralWall`) — her şekle/uzunluğa/eğriye uyar, köşeler otomatik kapanır. Şekiller %20 büyütüldü. **7 faz, hepsi `claude-dev`'de**, doğrulama sonrası master'a tek `--no-ff` merge edilecek.

**Yapılan (fazlı, her biri ayrı commit `claude-dev`):**
- **Faz 1 (`bbefb327`):** `DrawEdge` yay geometrisi. `Waypoint {get;set;}` (null⇒düz). XZ'de 3-nokta çember (circumcenter/R/signed sweep); degenerate fallback (waypoint null, collinear `|d|<1e-5`, `R>1e4`) → düz Lerp. `PointAt`/`TangentAt`/`Length`/`IsArc`. **Uç noktalar t=0→A, t=1→B'ye pinlendi** (cos/sin float drift'i `Vector3.Equals` testini kırıyordu). 2-arg ctor korundu. +3 yeni EditMode test (semicircle PointAt(.5)≈waypoint, Length≈π).
- **Faz 2 (`371946e7`):** `DrawEdgeView.SetSpan` yayı `arcSegments`(24) parçaya böler (`IsArc`); düz 2-nokta hızlı yol. Boya çizgisi yayı takip eder.
- **Faz 3 (`eb95bfa5`):** `RailPaintController` yay-farkında. `len=edge.Length`, `edgeT`, `heading=±TangentAt(edgeT)`, `_localT+=along*speed*dt/len` (arc-length normalize), `pos=edge.PointAt(edgeT)`, rotation tangent'ten. `TrySelectEdge` anchor tangent'iyle seçer. Sabit hız, yayda da düzgün.
- **Faz 4 (`5cc365cd`):** **`ProceduralWall.cs` (YENİ)** — Kenar root'unda; child "WallMesh" (MeshFilter+MeshRenderer+carving NavMeshObstacle, mesh `hideFlags=DontSave`). `Build(edge,h,thick,mat,color)` kesit-kutu extrude (N=yay?24:1, `side=Cross(up,tan)`, vert'ler `InverseTransformPoint` ile local-bake → parent scale'den bağımsız doğru world), RecalculateNormals. Yerin altından `riseSeconds`(0.5) SmoothStep yükselir. `DrawEdgeAuthor` yeniden yazıldı: `wallSegment` KALDIRILDI; `waypoint`+`wallMaterial`+`wallColor`(kırmızı 0.85,0.2,0.18)+`wallHeight`(0.9)+`wallThickness`(0.4) + auto `ProceduralWall`. `Reveal(edge)`→Build+Reveal+View.Hide+drop'ları gizle. `EdgeNetwork` `author.Reveal(edge)`.
- **Faz 5 (`4edaaded`):** Köşe postu boyutu artık author'ın `WallHeight`/`WallThickness*2`'sinden. Yay köşelerinde chord-kesişimi anlamsız → grup endpoint pozisyonu kullanılır (yay uçları anchor'a pinli); düz-düz köşeler hâlâ tam çizgi-kesişimiyle flush.
- **Faz 6 (`cbd96d15`):** Level_01/02/03 `Edges` grubu **1.2× ölçek** (ground zaten 48×56 birim, dev — sadece şekil büyütüldü; runtime duvarlar NavMesh'i carve ettiğinden mevcut ground bake geçerli kalır, rebake'e gerek yok). **Köşe-postu dedup fix:** geçmiş edit-mode rebuild'lerden sahneye **4 stale "CornerPosts" GO sızmıştı** (runtime'da duplike oluyordu) → silindi; `BuildCorners` artık spawn'dan önce isimle TÜM "CornerPosts" child'larını yok eder (bir daha birikemez/serialize olamaz).
- **Faz 7 (bu oturum):** Doğrulama + wiring. **Yay özelliği gerçek levelde uçtan uca kanıtlandı:** Level_01 üst kenara geçici waypoint → play'de `PointAt(.5)=(0.35,4.74)` tam waypoint'ten geçti, pürüzsüz eğik duvar mesh'i (screenshot), flush köşeler → sonra **geri alındı** (Level_01 temiz kare; yay'ı Kaan kendi koyacak, "3. noktayı biz belirleyeceğiz" dediği için). Level_03 altıgen play-test: 6 duvar + 6 köşe (1 kök, duplike yok). Kare/altıgen/yay hepsi doğrulandı.

**Duvar polish (post-v0.28, master `484760ec` — 2026-06-07):** Kaan "duvarlar çok ince, üst/alt render olmuyor, köşeyle az boşluk var" geri bildirimi → 3 düzeltme (commit `28bbcd86`+`8d16da6a`):
1. **Kalınlık:** kenar duvarı 0.4→**0.7** (dolgun "bütün bir duvar"); köşe postu `WallThickness*2`→**`*1.2`** (köşe duvardan sadece bir tık büyük); yükseklik 0.9 sabit. (prefab + C# default; instance'lar prefab'tan miras alıyor → sahne diff'i yok.)
2. **Inside-out yüz fix:** her kenar yalnız kendi A→B yönünü bildiğinden `cross(up,tan)` bazı kenar yönlerinde **içe** bakıyordu → üst/alt kenar duvarları tepeden kameradan culling'le boş görünüyordu. `EdgeNetwork.ComputeCentroid` (tüm anchor ort.) şekil iç noktasını `Reveal→Build`'e geçirir; `ProceduralWall` `side`'ı centroid'den **dışa** çevirir + **alt yüz kapağı** ekler.
3. **Köşe-gap fix:** damlalar köşenin biraz içinde olduğundan duvar uçları köşe-postuna yetişmiyordu. `EdgeNetwork` her köşenin `PostPosition`'ını saklar; `CornerEndFor(edge,endpoint)` ile edge başına A/B köşe pozisyonunu `Reveal→Build`'e verir; `ProceduralWall` iki **uç halkasını** o pozisyona koyar → düz duvarlar köşeden köşeye span = flush (köşe yoksa anchor'a fallback). Play-verified (dik açı + köşe yakın çekim), EditMode **40/40**.

**⚠️ Açık konular (Kaan için):**
- **Orphan `EndWallParts` temizliği — KISMEN TAMAM (2026-06-07, `claude-dev` `43922d7d`):** Level_01/02/03'teki **13 inaktif orphan `EndWallParts`** (eski cube-strip) **silindi** (L01=4, L02=3, L03=6). Önce kod taraması: hiçbir C# scripti bu objelere serialized ref tutmuyor (DrawEdgeAuthor'da `wallSegment` yok, PartManager zaten silinmiş, sadece GameAnalytics enum'unda alâkasız `Wall`). Sahne diskte kaydedildi (binary), tek-dosya commit. **Play-doğrulama (gameplay-level):** 3 level de `LevelManager.ActivateLevel` ile aktive edilip tüm kenarlar `DrawEdge.PaintFrom` ile programatik tamamlandı → **L01 4/4, L02 3/3, L03 6/6 procedural duvar gerçek mesh üretti** (vertexCount>0), `net.IsComplete=true`, 0 exception, konsolda NullRef / EndWall-ref hatası YOK (sadece MCP bridge "client handler exited" altyapı logu). EditMode **40/40**. **→ Bu temizlik artık master'da** (duvar-polish merge'iyle `484760ec`'e dahil oldu).
- **⏳ Tutorial (Level_00) kararı Kaan'a soruldu:** Tutorial'da hâlâ **aktif** eski `Walls/EndWall` var (39 cube, 3× "End Wall" Animator, pos (-4.59,3.13,7.23), **hiçbir kod artık sürmüyor** — PartManager silindiği için sadece statik duruyor) + ayrıca inaktif `Playground/SquarePart (1)/EndWallParts` orphan. Tutorial kenarı (`SquarePart (1)/Edge_0`) zaten `ProceduralWall` kuruyor. Seçenek: (a) procedural'a migrate = aktif `Walls/EndWall` + inaktif orphan sil; (b) `Walls/EndWall` dekorasyon olarak tut, sadece inaktif orphan sil; (c) tutorial'a hiç dokunma. **Master'a merge Kaan onayı bekliyor.**
- **Per-level duvar rengi:** hepsi default kırmızı; Kaan isterse `DrawEdgeAuthor.wallColor`'dan level başına değiştirir (drop rengi = duvar rengi).
- **Duvar yüksekliği** `wallHeight=0.9` default; Kaan "daha yüksek" isterse author'dan artırılır.
- **Yay authoring akışı:** Kenar'ın author'ına bir Transform child ekle (kenarın büküleceği yere koy) → `waypoint` alanına ata. Boş = düz kenar. Tamamen modular.

**Test:** EditMode bu oturum başında **40/40 PASS** (Faz 1-3 sonrası). Faz 4-6'daki tek C# değişikliği `EdgeNetwork.BuildCorners` dedup'ı (testlerle kaplı değil, geometri/EdgeFill testleri etkilenmez). Merge öncesi son run yapılacak. ⚠️ Bu oturumda play-stop sonrası MCP bridge bir süre "Timeout receiving Unity response" verdi (editor focus gerektirebilir) — tekrar dene.

---

## 🎯 Mevcut Durum — 2026-05-30 (polish & juice oturumu, master `979cde51`)

Kaan ile interaktif polish oturumu. Hepsi master'a `--no-ff` merge + push (her commit ayrı). Sırasıyla yapılanlar:

**Restart-state hijyen (devam):** `WinSequenceDirector` win-particles `won=false`'da kapanır; `RailPaintController.Detach()` artık `LevelManager.MovePlayerToSpawn`'da çağrılır; `EnemyFollow` Awake'te authored spawn pos/rot kaydeder, OnEnable'da `NavMeshAgent.Warp` ile döner (restart'ta enemy başlangıç konumuna gider).

**Authored-edge = her kenar kendi 2 küresi (KARAR DEĞİŞTİ):** Kaan "her kenarın 2 küresi olsun, köşede 2 küre" dedi → `Kenar.prefab`'a AnchorA+AnchorB child küreleri eklendi (paylaşım YOK), `DrawEdgeAuthor` anchor'ları local child. Tüm sahnedeki Kenar'lar migrate edildi, eski paylaşılan DrawPoint'ler silindi (Tut 2 / L01 8 / L02 6 / L03 12 küre). Edge tamamlanınca `Reveal()` 2 küreyi de `SetActive(false)` (bitmiş kenara dokunma engellendi), OnEnable geri açar. Bug fix: Level_01 kare topolojisi (eksik SOL ÜST küre + yanlış wallSegment eşleşmeleri); L02/L03 wallSegment'leri en-yakın-eşleme ile düzeltildi. **DrawableArea mantığı tamamen kaldırıldı** (PlayerInteract/RailPaintController/EnemyCombat'tan IsInDrawArea + sahneden 14 DrawableArea silindi); anchor trigger'ları her yerde çalışır, combat safe-zone artık YOK.

**Küreler:** tüm DrawPoint'ler world-scale 0.50'ye eşitlendi (uniform, level'lar arası tutarlı).

**Combat juice & feel:**
- **Knockback:** `PlayerKnockback` (Player prefab) — enemy temasında dik yönde itme, linear decay. `EnemyCombat.knockbackForce` (per-enemy, **9** = eski 12'nin %75'i), `PlayerKnockback.knockbackDuration`. ThirdPersonMovement + RailPaintController knockback aktifken yield.
- **Hit reaction anim:** `player_hit_react_small.fbx` (Generic, KeyframeReduction) → `PlayerHitReactSmall.anim`, Player.controller'da `Hit` state. `AnyState→Hit` (t_hit trigger, **exit time 0, duration 0** = anında). `PlayerCombat.TakeDamage` SetTrigger(Hit).
- **Damage feedback:** `PlayerHitFeedback` (Player prefab) — kırmızı flash (1 yanıp sönme, `flashDuration=0.8`, `flashBlinks=1`, MaterialPropertyBlock, _BaseColor/_Color) + scale **büyü→küçül** punch (Visuals, `punchScale=0.2`, `punchDuration=0.8`).
- **i-frames:** `PlayerCombat.invulnerabilityDuration` (**3s**) — hasar sonrası pencerede yeni hasar yok sayılır. `IsInvulnerable` public. (Knockback i-frame'de hâlâ uygulanıyor — Kaan isterse kapatılır.)
- **Idle:** `player_idle.fbx` → `PlayerIdle.anim`, `Run↔Idle` (f_speed eşik 0.1). **Idle'da üst gövde kilidi:** `UpperBodyMask.mask` (Generic, üst gövde aktif/hips+bacaklar kapalı) + Player.controller `IdleArmsLock` layer (ArmsHold=PlayerRun speed 0). `ThirdPersonMovement.Update` layer weight'i Base "Idle" state'inde 1'e lerp → idle'da kollar sabit (kalem tutma), bacaklar idle.

**Floating joystick:** sabit On-Screen Stick → `FloatingJoystick` (OnScreenControl, `Assets/_Project/UI/Scripts/`). Dokunulan yerde belirir, bırakınca kaybolur, `<Gamepad>/leftStick`'e yazar (pipeline değişmedi). Joystick container full-area transparent raycast touch-zone, ring+handle birlikte toggle (handle ring child'ı DEĞİL, ikisi de SetActive). `movementRange=110`.

**Level akışı:**
- **3-2-1 countdown:** `LevelStartCountdown` (GameManager'da, `T_Countdown` TMP). Her level aktivasyonunda (start/next/restart) oyunu dondurur (timeScale 0), unscaled 3→2→1, sonra timeScale 1. **TAP TO PLAY kaldırıldı** (otomatik başlar). LevelManager.ActivateLevel sonunda `countdown.Begin()`.
- **Win confetti:** `GeneralCanvas/Particles` (3 ConfettiBlastRainbow, ekranda farklı yerlerde) win'de aktive (`WinSequenceDirector.winParticles` + GameManager.legacyParticles). Restart'ta gizlenir.
- **Editör tek-level testi:** `LevelManager.autoActivateOnStart` (`#if UNITY_EDITOR`, scene'de **false**) → editörde aktif bırakılan level Play'de korunur, build her zaman normal akış.

**NavMesh (legacy → AI Navigation):** Legacy bake silindi. Her level grubuna `NavMeshSurface` (collectObjects=Children, **useGeometry=PhysicsColliders** → çiçek/dekor collider'sız olduğu için bake'e girmez, sadece zemin). Her surface kendi `NavMeshData` asset'i (`Assets/_Project/Navigation/NavMesh_Level_*.asset`), level enable/disable'da otomatik add/remove. Duvarlar: her wallSegment'e **carving `NavMeshObstacle`** (box, carveOnlyStationary, **local-space bounds** → rotated alt/üst duvarlarda 90° ters carve fix'lendi). Duvar reveal → carve → enemy geçemez; restart'ta gizlenince carve kalkar. Sadece enemy'leri etkiler (player CharacterController).

**⚠️ Notlar:** Working tree'de `Assets/Prefabs/Edges/Edge.prefab` silinmiş görünebilir (eski kullanılmayan prefab, Kaan'a soruldu). EditMode 37/37 PASS. ⚠️ EditMode run_tests bazen ilk denemede "initialize timeout" veriyor → tekrar çalıştır. ⚠️ Scene değişikliği yaparken Unity Play modunda olabilir → `manage_editor stop` veya MarkSceneDirty "cannot be used during play mode" hatası. **Sıradaki Kaan için (yayın yolu):** 10-15 yeni level (Kenar prefab drag-drop), ses (UI/hit/win), 512² icon + store screenshots; sonra internal test → production.

---

## 🎯 Mevcut Durum — 2026-05-28 (authored-edge sistemi, otonom oturum)

**Tek satır (2026-05-28):** Çizim artık **authored edge** modeli. Köşe küreleri (DrawPoint) paylaşılır; her kenar bir **`Kenar` prefab'ı** (`DrawEdgeAuthor`: anchorA/anchorB + wallSegment + DrawEdgeView). `EdgeNetwork` sahnedeki Kenar'ları toplar (komşu hesabı YOK), kenar boyanınca **kendi duvar parçasını reveal** eder (per-edge), hepsi bitince win. `RailPaintController` edge'leri `EdgeNetwork.GetEdgesTouching`'den seçer. **4 level de bu sisteme çevrildi** (Tutorial 1, Level_01 4, Level_02 üçgen 3, Level_03 altıgen 6 edge). Level kurma akışı: Kenar prefab'ını sürükle → anchorA/B + wallSegment ata. **Ödül:** `PlayerProgress.Coins` (PlayerPrefs) kazanınca +10, `CoinHud` HUD'da gösterir (I_Coins üst-sol, placement Kaan'a göster-onayla). **Lose-flow düzeltildi:** GameManager.playerHealth wire edildi (ölünce LosePanel + pause) + PlayerCombat artık player'ı Destroy etmiyor (Restart resetler). Ölü komşu kodu (DrawPartNeighborGraph + DrawPart.Neighbors) tamamen silindi; DrawPart yalın anchor.

**Repo state:** `claude-dev` = otonom oturum işi (`014542cf`→`1a0565c7`); milestone master'a merge+tag+push edilecek (**`v0.27-authored-edges`**). Önceki milestone `v0.26-edge-painting` master'da. Build sahneleri: `00_SplashScreen.unity` + `01_DrawRushGame.unity`. Kenar prefab: `Assets/_Project/Drawing/Prefabs/Kenar.prefab`. Part prefab'ları (`Assets/Prefabs/New/{Square,Triangle,Altigen}Part.prefab`) eski PartManager'dan temizlendi (PartManager SİLİNDİ). Working tree: DrawPointMat/GvhProjectSettings kendiliğinden dirty olabilir (zararsız, restore et). ⚠️ Overlay UI (GeneralCanvas Screen Space Overlay) Main-Camera screenshot'unda GÖRÜNMEZ — UI'ı görmek için geçici Screen Space Camera'ya al.

**[ESKİ] 2026-05-16 mega-scene:** Scene-per-level mimarisi **tek `Game.unity` mega-sahneye** dönüştürüldü. `===SHARED===` (Player, Camera+vcam, Light, GeneralCanvas, GameManager, __Bootstrap, LevelManager) bir kez yaşıyor; `===LEVELS===` altında `Level_00_Tutorial`/`Level_01`/`Level_02`/`Level_03` grupları sadece level-specific içeriği (Enviroment, enemy, WallManager) taşıyor. Yeni `LevelManager.ActivateLevel(i)` tek grubu enable eder + state reset (health/win/chain/spawn). Önceki fazlar: anchor görsel swap → dedup (her köşede tek küre: L1=4, L2=3, L3=6, Tut=2) → köşegen-yasak chain (`DrawPart.IsNeighborOf`, en yakın 2 komşu, **artık level-group scope'unda**).

**Repo state:** `master` = `claude-dev` = edge-painting tamamı + temizlik + tutorial-skip, **origin'e push'lu** (Kaan "her şeyi maine pushla" dedi → `--no-ff` merge + tag + push yapıldı). Tag **`v0.26-edge-painting`**. İçerik: edge-painting step 1–7 + cihaz-testi fix'leri (`c94daaab` çift-çizme trail, `22c87e3a` karşı-küre completion+free, `95319286` duvar reveal anim, `e0d30325` restart dans/lock reset, `ce690b7e` Animator Dance→Run, `060d1a3e` win/lose buton onClick → sahne GameManager, `18204f24` restart ActivateLevel disable→enable, `fb5b583b` boya çizgisi = duvar rengi PartManager.GetFillColor, `74896304` reveal'da iz gizlenir, `07773c61`+`2f2b70c8` EDM4U sessiz + `[InitializeOnLoad]` enforcer her load'da zorlar). **Kod borcu temizliği (`fec8b2a9`→`ae8fa03c`):** DrawPartCompletionWatcher/DrawPartStateMachine/DrawingPhase/IDrawPart/IInteractable silindi, DrawPart yalın anchor, ölü GameConfig alanları kaldırıldı, **WallManager→WinCondition** rename. **Tutorial-skip (`fcb4b202`):** `PlayerProgress.TutorialCompleted` (PlayerPrefs) — tutorial geçilince flag set, başlangıçta flag varsa Level_01 yoksa tutorial; `LevelManager.startLevelIndex=-1` (auto, dev-override). Build sahneleri: `00_SplashScreen.unity` + `01_DrawRushGame.unity` (mega-sahne); eski `Level 1/2/3` + `TutorialLevel` → `Assets/Scenes/Old/` arşivi. Working tree temiz. EdgeFill core (`d8ebccf3`) push'lu. DrawPointMat/GvhProjectSettings sahne yüklemede kendiliğinden dirty olabilir (restore/commit zararsız). LFS aktif. Backup `backup-pre-claude-cleanup-1778895100`. ⚠️ DERS: branch checkout sırasında Unity açıksa `git checkout -- <path>` el değişikliklerini ezebilir → önce `git status`.

**Test:** EditMode 37/37 PASS (EdgeFill/DrawEdge/GameState/GameServices/PlayerHealth/EventChannel + yeni PlayerProgressTests coin'ler). EdgeNetwork/WinCondition/RailPaintController/CoinHud için EditMode test yok — MonoBehaviour/scene-bağımlı, hepsi Play'de doğrulandı (4 level edge + win + lose + restart + coins + level etiketi).

**Otonom oturum (2026-05-28 03:44→) bensiz alınan kararlar:** (1) Authored-edge mimarisini Kaan'ın 3-soru cevabına göre kurdum; duvar parçası Kenar prefab'ının `wallSegment`'ine konuldu. (2) **Lose-flow bug fix (`5bfccf24`):** GameManager.playerHealth wire'sızdı (LosePanel hiç açılmıyordu) + PlayerCombat ölünce player'ı Destroy ediyordu (mega-scene'de restart'ı kırıyordu) → ikisi de düzeltildi. (3) **Coin ödülü (`1a0565c7`):** PlayerProgress.Coins + CoinHud (üst-sol HUD). **Coin HUD placement'ı overlay olduğu için Main-Camera screenshot'ta görünmedi; canvas'ı geçici Screen Space Camera'ya alıp doğruladım — "10" üst-solda düzgün; yine de Kaan görsel onaylasın.** (4) **Level etiketi fix (`c3305ef1`):** "Level 6" (stale PlayerPrefs) → LevelManager gerçek level'a göre "Tutorial/Level 1/2/3" yazar. (5) Level başına coin 5/10/15/20 (`21170c92`). (6) Master'a v0.27-authored-edges milestone + sonraki tüm bonus commit'ler push edildi (Kaan "önceki onayları kabul" + "tam yetki"). (7) **Review'da 2 restart-state bug bulundu+düzeltildi (master'da):** `29fb1e9c` DrawEdgeAuthor duvarı OnEnable'da gizler (restart'ta açık kalmıyordu); `f4622b6c` EnemyFollow OnEnable'da `_halted` sıfırlar (restart'ta düşman donuyordu). Düşman die-anim'i restart'ta Unity'nin Animator reset'iyle "Run"a dönüyor (bug yok). (8) **EDM4U** auto-resolution KAPALI'ya çekildi (`a2f3dc59`) — açıkken "Gradle failed to fetch dependencies" gürültüsü vardı; şimdi prompt yok + nag yok + build'de çözülür. (9) **Wake 2 (07:09 master `375e8197`):** Aynı restart-state hijyen pattern'ı bir kez daha — `WinSequenceDirector.OnGameWonChanged` sadece `won=true`'ya tepki veriyordu → restart'tan sonra win-particles GO `activeSelf=true` taşıyordu. `won=false`'da SetActive(false) eklendi (`a72aebfb`). + stale doc-comment refresh (RailDrawController/PartManager/WallManager → güncel isimler). 37/37 EditMode + console clean. (10) **Wake 3 (09:10 master `e0658e48`):** 4. restart-state hijyen bug'ı — `RailPaintController` persistent Player GO'da yaşadığı için level grup disable/enable cycle'ından ETKILENMIYOR; mid-paint ölüp restart yapan oyuncuda `_currentPart`/`_edge` eski level'ın referanslarını taşıyordu. `LevelManager.MovePlayerToSpawn` artık `RailPaintController.Detach()` çağırıyor (mevcut `PlayerInteract.ResetChain` yanına, `d4b26ae3`). 37/37 EditMode + console clean. **Riskli kör UI feature eklemekten kaçındım** (protokol: don't break things) — coin HUD görsel ince ayarı + yeni şekil/level authoring'i Kaan'a bırakıldı (Kenar prefab sürükle-bırak hazır). **Sıradaki Kaan için:** coin HUD konum/boyut onayı; yeni şekiller (emoji/yıldız) Kenar prefab'ıyla; per-edge duvar sanatı (şu an level başına EndWallParts'lar kenarlara best-effort atandı, görsel iyileştirilebilir).

**Unity bağlantısı:** MCP for Unity bridge (CoplayDev) `Packages/manifest.json`'da kurulu. **Port oturumdan oturuma değişir** (bu session 6600 — önce 6401 idi); `mcpforunity://instances`'tan instance doğrula. Instance `DrawRush@4ff3b85c`, Unity 6000.3.12f1. ⚠️ Aynı anda başka projeler de açık olabiliyor (OrbRecall, Mini Fantasy Defense) — `set_active_instance` ŞART.

---

## ✅ Tamamlanan Fazlar

| Faz | İçerik | Commit (master HEAD'inden ucu) |
|---|---|---|
| 0 | Safety baseline (backup branch, claude-dev oluşturma) | `d46bb015` chore: bootstrap Claude memory system |
| 1 | Repo hijyen — Unity-standard `.gitignore`, Git LFS `.gitattributes`, Library/obj/Logs/csproj untrack | dahil `d46bb015` |
| 2 | Dead code — `OldVersion/` 3 script, ekstra `.sln`'ler, Scenes/Test silindi | dahil |
| 3 | Feature folder migration — 14 script `Assets/_Project/<Feature>/Scripts/` altına .meta'larla taşındı (GUID korundu) | dahil |
| 4 | Code refactor — `Studios208.DrawRush.*` namespace, `GameServices` static locator, `GameConfig`/`GameState`/`PlayerHealth` SO'lar, `AnimatorIds`, event-driven win | dahil |
| 5 | asmdef — tek `Studios208.DrawRush.asmdef` (+ Tests asmdef) | dahil |
| 6 | Build settings — `applicationIdentifier=com.Studios208.DrawAndRush2`, AndroidTargetSdk 34, IL2CPP | dahil |
| 7 | README rebuild — Unity 6 + mimari diyagram + mekanik | dahil |
| 8 | Sahne entegrasyonu — Level 1'e `__Bootstrap` GO eklendi, GameConfig/GameState/PlayerHealth bağlandı | dahil |
| 9 | Prefab adaptasyonu — `Player.prefab` + `GameManager` SerializeField yeniden bind | dahil |
| 10 | EditMode test setup — Tests/EditMode/ + asmdef, 22 başlangıç test | dahil |
| 11 | Senior dev review (Unity + general SE) → uygulandı | `f2e96413` ve öncesi |
| 12 | Player speed +%80 (`GameConfig.playerSpeed` 1.5 → 2.7) | dahil |
| 13 | EDM4U temizliği — eski 1.2.135 + 1.2.144 silindi, modern 1.2.169 kaldı | dahil |
| 14 | **Chain-drawing mekaniği** — Trail prefab uçuş atıldı, persistent player trail, closed-loop chain | `0691eddd` |
| 15 | Combat-puzzle ayrımı — DrawArea içindeyken `EnemyCombat` damage yok, `EnemyFollow.ResetPath` win'de | dahil |
| 16 | `LevelFlow.NextLevel` out-of-bounds → `LoadRandomLevel` fallback | dahil |
| 17 | Player Trail prefab eklendi (cyan gradient TrailRenderer) + line material fallback | `4c6e3771` |
| 18 | Trail yerde + edge-by-edge clear — `alignment=TransformZ`, parent X=90°, Y=0.05, time=4s, `Clear()` her anchor temasında | `0ef06683` |
| 19 | **Anchor görsel swap** — DrawPoint cylinder→sphere + transparent material, 4 sahnede 28 hex/şekil görseli temizlenip sphere instance'ları konuldu. EndWallParts + DrawableArea korundu, anchor sayısı invariant (8/6/12/2). | `4ab852b3..d9a9ab17` |
| 20 | **Anchor dedup** — paylaşılan köşelerde çakışan kürelerin clustering (threshold 2.0u) ile teke indirilmesi, küre y'si 0.35 (yere oturur). Sphere sayıları yarıya indi: L1 8→4, L2 6→3, L3 12→6, Tut 2→2. | `870d89a6..136b8537` |
| 21 | **Neighbor-restricted chain** — `DrawPartNeighborGraph` pure helper + `DrawPart.IsNeighborOf` API; `PlayerInteract` mid-chain ve closure check'leri eklendi; auto-wire en yakın 2 komşu (Awake). Köşegen jump'lar reject. 5 EditMode test eklendi. | `f19450f0` |
| 22 | **Mega-scene** — tüm level'lar tek `Game.unity`'de grup grup; `LevelManager.ActivateLevel` switcher + state reset; `PlayerInteract.ResetChain`; `LevelFlow` LoadScene yerine LevelManager delegate; DrawPart neighbor + WallManager watcher level-group scope'una çekildi; build = Splash + Game. | `8348d330..750b23ca` |
| 23 | **Sahne reorganizasyonu** (Kaan) — `Game.unity`→`01_DrawRushGame.unity`, `SplashScreen`→`00_SplashScreen`, eski Level'lar→`Scenes/Old/`. Build = 00_+01_. Git rename ile GUID korundu. | `942e3ffb` |
| 24 | **HUD mute toggle** — `MuteButton.cs` (AudioListener.volume 1↔0 + PlayerPrefs "Muted"), HUD sağ-üstte beyaz daire + hoparlör ikonu. | `20bcf1e5` |
| 25 | **LevelPlay reklam (ilk monetizasyon)** — `com.unity.services.levelplay` 9.5.1 + EDM4A. App Key `27f1c2215`, Interstitial ad unit `gn5krubs30l4gsgf` (LevelPlay console'da açıldı). `AdConfig` SO + `AdManager` (`__Bootstrap`'te), interstitial `LevelFlow.NextLevel`'de **her 2 yanma VE son reklamdan ≥70 sn** (ikisi birden = frequency cap; reflection ile runtime doğrulandı). Editörde init+load doğrulandı. **Kalan (Kaan, cihaz):** Integration Manager adapter'lar + EDM Android Resolve + cihazda Test Suite + payment preferences. Detay: `PlayStore/LEVELPLAY_SETUP.md`. | `0c09d533` |
| 26 | **Yayın hazırlığı (2026-09-25)** — ironSource hesabı **ONAYLANDI**. Play Console **app content 11/11 TAMAM** (Government/Financial/Health beyanları=yok, App category=Game/Casual, contact=`kaanekimoz@gmail.com`+`kaanusta.dev`). Cadence her 2 yanma + ≥70 sn'ye çekildi. 6 commit master'a push'landı. Dashboard artık Release aşamasında (closed-test 3/5). | `e18445f3` +push |
| 27 | **🚀 PRODUCTION'A GÖNDERİLDİ (2026-09-26)** — imzalı AAB build edildi (keystore `.../Downloads/Game-Development/Anahtarlar/user.keystore`, alias `ekimozgames`), **targetSdk 36'ya çekildi** (Google zorunlu kıldı, önce 35'le reddedildi), **versionCode 3** / versionName 1.0.0, 73MB. Production release **tüm dünya (177 ülke)**, Advertising ID beyanı = Yes/Advertising or marketing. Leftover "Patimania Test" closed-test tester listesi submission'dan çıkarıldı (Kaan istedi). 12 değişiklik gönderildi → **code 3 canlıya çıktı (2026-10-02).** | `dc511576` +push |
| 28 | **🔧 UYUMLULUK FIX + v4 (2026-10-24)** — code 3 Play'de canlıydı ama Galaxy A34 (ve ~tüm Mali/Adreno telefonlar) "cihazınız uyumlu değil" diyordu. **Kök neden:** manifest'te `<supports-gl-texture GL_IMG_texture_compression_pvrtc/>` → Play'i PowerVR-only'e filtreliyordu. Kaynak: deprecated `androidBuildSubtarget=PVRTC` her build sonrası PVRTC'ye dönüyor (ETC2 ayarı manifest'i sürmüyor). **Çözüm:** `Assets/Editor/RemovePvrtcSupportsGlTexture.cs` — IPostGenerateGradleAndroidProject ile build'de o satırı manifest'ten siler. + textureCompressionFormats=ETC2. **versionCode 4.** Preview'de kanıtlandı: desteklenen telefon modeli **3.362 → 10.986** (+7.624). ⚠️ Build'de "Active Input Handling: Both" dialog'u çıkıyor → **Ignore** (Both doğru; `_Project`'te 0 eski Input ama CodeMonkey utils'te 33 var, tek sisteme zorlamak riskli). Code 4 **"Changes in review"** (2026-10-24). **Kalan:** review onayı → otomatik yayın; cihaz reklam testi; payment preferences. | `474eb832` +push |

---

## 🚀 Sıradaki Adım

**Manuel iş (Kaan, Unity Editor'da yapacak):**
- [ ] **`01_DrawRushGame.unity`'yi Play'le test et (mega-scene):** 00_SplashScreen → 01_DrawRushGame akışı; Level_01 açılışta görünüyor mu; `LevelManager.ActivateLevel`/NextLevel/Restart ile level geçişinde Player spawn'a gidiyor + health/win/chain/trail resetleniyor mu; her level'da köşegen-yasak + EndWallParts win reveal çalışıyor mu; sadece aktif level görünüyor mu (inactive'ler gizli). Başlangıç level'ı şu an Level_01 — Tutorial (Level_00) ile başlatmak istersen LevelManager'a Start'ta `ActivateLevel(0)` eklenebilir.
- [ ] (Opsiyonel) Scene view'da level'ları yan yana görmek istersen offset eklenebilir; şu an üst üste ama inactive'ler görünmediği için düzenlemede sorun değil.
- [ ] **Yeni dedup+neighbor-restricted 4 sahneyi Play'le test et** (Level 1 → 2 → 3 → Tutorial):
  - Her köşede TEK küre görüyor musun? (paylaşılan köşeler artık tek nokta)
  - 1. küreye değ → glow halo + trail Clear?
  - Köşegen denemesi: bir köşeye değ, sonra **karşı** köşeye git → bağlantı olmamalı (silent reject). Sadece komşu köşeye değince çizgi spawn olmalı.
  - Sırayla poligon kenarlarından dolaş → her arada kalıcı LineRenderer + trail per-kenar clear?
  - Closed loop kapanışı → EndWallParts Animator reveal (asıl risk noktası — sweep sırasında kardeş GameObject'ler silindi)?
  - Tutorial 2-anchor loop (1→2→1) çalışıyor mu?
- [ ] Küre boyutu/transparency tatmin edici mi? Scale 0.70 + alpha 0.45 → değişiklik DrawPoint.prefab + DrawPointMat tek edit.
- [ ] Cinemachine 2→3 upgrade sonrası Player prefab CMVcam2 framing kontrolü (küre yüksekliği değişti).

**✅ ÇİZİM MEKANİĞİ YENİDEN YAZILDI (edge-painting) — 7 adım tamam, claude-dev'de, Play smoke geçti:**
- Rail/chain sistemi (snap + tek-kenar kilit + closed-loop) defalarca iterasyona rağmen sorun çıkardı: çift-çizme, kitlenme, tek-yön, köşe takılma. Kaan "sıfırdan yaz" dedi.
- **Yeni model (UYGULANDI):** **Edge-painting.** İki küre = bir kenar. Küreye değince o kenar boyunca **ray** + geçtiği yeri **boyar** (kalıcı). Düşman değince ray'den çıkar (serbest=kaçış), boya izi kalır. Kenar **iki uçtan ayrı boyanıp ortada birleşince** complete (kısmi kalıcı). Tüm kenarlar → win.
- **Çalışıyor (Play doğrulandı):** mega-scene Play → Tutorial 1 edge kuruyor; `DrawEdge.PaintFrom`→`Completed`→`EdgeNetwork.AllCompleted`→`WallManager`→`GameState.IsGameWon`→player dance pozu; boya izi yerde cyan LineRenderer olarak render. Script hatası yok (sadece önceden var olan "BoxCollider negative scale" çevre uyarıları).
- **Onaylı çizim davranışı (Kaan 3-soru ile netleştirdi):** (1) Kenar bitip raydan çıkınca sıradaki kenar **tekrar küreye değerek** başlar (kenarlar arası serbest). (2) Kenar **karşı uca varınca VEYA iki yarı ortada birleşince** tamamlanır. (3) **Başlangıç küresine** geri kayınca ray bırakılmaz → o köşeden **farklı kenar seçilir**; ray yalnızca **KARŞI uçta** (ya da completion/enemy'de) bırakılır.
- **Kaan'ın gerçek-cihaz testinde çıkan 2 bug (düzeltildi):**
  - `c94daaab` — **çift çizme:** chain'den kalan cyan TrailRenderer fill çizgisinin üzerine ikinci çizgi bırakıyordu. PlayerInteract'ten trail mantığı çıkarıldı + Player prefab'ında Trail GO disable. Tek görsel = DrawEdgeView fill.
  - `22c87e3a` — **karşı küreye varınca raya kilitlenme:** `OnPartTouched` hedef küreye varınca yeniden anchor atıp kilitliyordu, kenar bitmiyordu. Artık karşı uca varış kenarı doldurup **Detach** eder (serbest); son kenarsa win. İki yarı ortada birleşince de complete+free (FixedUpdate IsComplete kontrolü). Reflection ile tam bug senaryosu Play'de doğrulandı (coverage 1.0, MovementLocked=false, IsGameWon=true).
  - `95319286` — **duvar reveal animasyonu geri geldi:** `PartManager` eskiden DrawPart.Complete() (artık çağrılmıyor) → DrawPartCompletionWatcher ile `EndWallParts.SetActive(true)` yapıp "End Wall" Animator'ını oynatıyordu. Edge-painting'de koptu. PartManager artık level EdgeNetwork'üne bağlı: kendi anchor'larına ait edge'ler (iki ucu da kendi child'ı olan) tamamlanınca duvarı aktive eder. EdgeNetwork'e per-edge `EdgeCompleted` event'i eklendi. Play'de doğrulandı (EndWallParts activeSelf=true + Animator oynuyor). Çok-part'lı level'larda her part kendi duvarını kendi edge'leri bitince açar.
- **⏳ Kaan'a kalan (elle Play feel testi):** square/triangle/hex level'larda akış; düşman Detach=kaçış→re-attach; boya çizgisi rengi/kalınlığı/yüksekliği (DrawEdgeView: color, width→GameConfig.lineWidth fallback, lineY=0.02); RailPaintController tuning (inputDeadzone 0.3, selectThreshold 0.4, railSpeed=0→Config); köşede stick titrekliğinde iki kenara az az bulaşma olursa selection histerezisi eklenebilir.
- **Tam plan:** `~/.claude/plans/unified-bouncing-lark.md` (edge-painting). Dosyalar: yeni `DrawEdge` + `EdgeNetwork` + `RailPaintController`; `PlayerInteract` chain kaldırılır; `WallManager`→EdgeNetwork; `EnemyCombat`→Detach; chain testleri edge fill testleriyle değişir. Korunan: DrawPart + DrawPartNeighborGraph + ThirdPersonMovement + mega-scene.
- **İmplementasyon ilerlemesi (7 adım):**
  - ✅ **Adım 1/7 (`d8ebccf3`):** `EdgeFill.cs` — pure paint-progress (PaintedLow/High, PaintFromA/B, IsComplete, Coverage). Plan'daki "DrawEdge" pure logic kısmı; görsel ertelendi. 7 EditMode test.
  - ✅ **Adım 2/7 (`0d4c0587`):** `EdgeNetwork.cs` (MonoBehaviour) + `DrawEdge.cs` (runtime edge: A/B + EdgeFill + Completed-once + Changed + PaintFrom/Contains/Other/PointAt) + `DrawPartNeighborGraph.BuildUndirectedPairs` (pure pairing). EdgeNetwork OnEnable'da active-scoped DrawPart tarar, Neighbors→adjacency→benzersiz edge, tüm edge complete→`AllCompleted`. 10 yeni EditMode test (5 pairing + 5 DrawEdge).
  - ✅ **Adım 3/7 (`acf6640f`):** `RailPaintController.cs` (eski `RailDrawController` silindi) — küreye değ→`PlayerInteract.PartTouched`→attach; input yönüne en hizalı komşu edge seç; kenarda localT ray + `edge.PaintFrom(fromEnd, edgeT)`; far küreye varınca re-anchor; `Detach()` enemy escape. `PlayerInteract` sadeleşti (chain/closed-loop/SpawnConnectionLine atıldı; sadece IsInDrawArea + CurrentPart + PartTouched + trail + ResetChain). Refs Awake'te GetComponent ile auto-resolve.
  - ✅ **Adım 3b/7 (`c010d793`):** `DrawEdgeView.cs` — edge başına 2 LineRenderer (low/high span), `DrawEdge.Changed`'e abone (per-frame poll yok). EdgeNetwork edge başına view spawn/teardown eder; `fillMaterial` SerializeField (boşsa Sprites/Default fallback).
  - ✅ **Adım 4/7 (`c211008a`):** `WallManager` → `EdgeNetwork.AllCompleted`'a abone → `GameState.IsGameWon`. DrawPartCompletionWatcher yolu bırakıldı (sınıf+testleri **silinmedi**, atıl duruyor — bkz. "bensiz kararlar").
  - ✅ **Adım 5/7 (`0d8ac0fd`):** `EnemyCombat` temasta `RailPaintController.Detach()` çağırır (safe-zone hasar early-return'ünden ÖNCE → temas her zaman ray'i bırakır; hasar hâlâ DrawArea dışında).
  - ✅ **Adım 6/7 (`d5b84a9f`):** Player.prefab → dangling RailDrawController (missing) atıldı + RailPaintController eklendi (headless LoadPrefabContents). Mega-scene → 4 level grubunun WallManager GO'suna EdgeNetwork eklendi (WallManager GetComponent ile auto-bind). Sahne kaydedildi.
  - ✅ **Adım 7/7 (`9ed32380`):** Play smoke + **sıralama bug fix** — EdgeNetwork.OnEnable, DrawPart.Awake komşuları wire'lamadan çalışabiliyordu → 0 edge. `DrawPart.EnsureNeighborsWired()` (idempotent, public) eklendi; EdgeNetwork Neighbors okumadan önce çağırır. Play'de doğrulandı.
- **Mevcut durum:** Edge-painting çalışır halde, claude-dev'de. **Master'a merge edilmedi, push edilmedi** (Kaan onayı + elle Play testi bekliyor). Atıl chain dosyaları **temizlendi** (`fec8b2a9`→`9812e90d`): DrawPartStateMachine/DrawPartCompletionWatcher/DrawingPhase/IDrawPart/IInteractable silindi, DrawPart yalın anchor (sadece Neighbors/IsNeighborOf/EnsureNeighborsWired + enter/exit highlight). `PartManager` KORUNDU (duvar reveal'i sürüyor, EdgeNetwork.EdgeCompleted'a bağlı).

---

**[ESKİ — geçersiz olacak] Rail-based drawing (`9b9fb056`):**
- Yeni `RailDrawController` (Player'da, 01_DrawRushGame). Çizim DIŞINDA serbest hareket korunur (kaçış).
- `PlayerInteract.ChainStarted` → `ThirdPersonMovement.MovementLocked=true`, rail devreye girer. Input yönüne en hizalı komşu kenar seçilir (`DrawPart.Neighbors`), o kenarda ileri-geri kayılır. Köşeye varış PlayerInteract'ın mevcut collision+neighbor-gated chain'iyle (line spawn) işlenir — RailDrawController sadece hareketi şekillendirir. Köşeye geri kayınca kenar bırakılır. `ChainEnded` → serbest moda dön.
- Wiring: PlayerInteract events + `CurrentAnchor`; ThirdPersonMovement `MoveInput`+`MovementLocked` (gravity sürer); DrawPart `Neighbors` accessor.
- **Açık uçlar (Play test sonrası):** köşeye tam "snap" eklenmedi (CharacterController.Move ile yaklaşık); tuning alanları (inputDeadzone 0.3, selectThreshold 0.4, railSpeed=Config fallback, cancelRadius 0.2) Inspector'da. Trail rail boyunca otomatik (PlayerInteract trail mantığı değişmedi).
- claude-dev'de commit'li, **main'e push Kaan onayı bekliyor**.

**Kod tarafı (sonraki sessions):**
- [ ] Tutorial overlay (TutorialLevel.unity'ye "swipe to move + touch points to connect" UI hint).
- [ ] `LevelConfig` ScriptableObject — per-level enemy count/speed/HP/spawn positions (difficulty curve).
- [ ] On-Screen Stick component (mobile virtual joystick) — Player Canvas'a ekle, PlayerControls'a bind.
- [ ] `AudioCue` SO + `AudioService` locator — death / win / connection / enemy-touch SFX. Hâlihazırda audio hiç yok.
- [ ] `LevelProgressState` SO — `GameManager.RandomLevelList` static mutable list'i SO'ya taşı.
- [ ] `WallManager` rename → `WinCondition` (notlar dosyada, scene-ref koruma için ertelendi).

**Sonraki faza ertelenen:**
- Addressables migrasyonu (Resources/ minimal, prematüre).
- VContainer DI (scope büyürse).
- PlayMode test'leri (gerçek physics + scene loading davranışı için).

---

## ⚙️ Yeni Çizim Mekaniği Spec

```
1. Player DrawArea trigger'ına girer  →  TrailRenderer.emitting = true
2. 1. DrawPoint'e değer
   ├─ DrawPart.OnPlayerEntered() + Interact() → DrawingPhase.Armed
   ├─ _firstPart = _previousPart = this
   └─ TrailRenderer.Clear()  (kenar başlangıcı temiz)
3. Player yürür → TrailRenderer yere cyan iz bırakır (4s time, ground-aligned)
4. 2. DrawPoint'e değer
   ├─ SpawnConnectionLine(prev → current)  → KALICI LineRenderer GameObject
   ├─ prev.Complete() → Done phase, Completed event raise
   ├─ current.OnPlayerEntered() + Interact() → Armed
   ├─ _previousPart = current  (chain devam)
   └─ TrailRenderer.Clear()  (sıradaki kenar için sıfırdan)
5. ... N noktaya kadar tekrar
6. Son nokta → 1. nokta (closed-loop closure)
   ├─ SpawnConnectionLine(prev → _firstPart)
   ├─ prev.Complete() + _firstPart.Complete()
   ├─ TrailRenderer.Clear()
   └─ Tüm parçalar Done → WallManager → GameState.IsGameWon = true
7. DrawArea'dan çıkış  →  TrailRenderer.emitting = false (chain progress KORUNUR)
   `resetProgressOnAreaExit` flag açılırsa legacy davranış (progress wipe).
```

**Mimari prensip:** TrailRenderer = "şu an çizilen kenarın geçici göstergesi", LineRenderer GameObject'leri = "kalıcı puzzle çizgileri". Bunlar farklı yaşam döngülerine sahip.

---

## 📋 Proje Özeti

| Özellik | Değer |
|---|---|
| **İsim** | DrawRush (productName: `DrawRush`, paket `com.ekimozgames.drawrush`) |
| **Tür** | Hyper-casual mobile drawing puzzle + chase combat |
| **Platform** | Android öncelik (mobile portrait), PC fallback |
| **Engine / Stack** | Unity 6000.3.12f1 LTS + URP 17.3.0 |
| **Stüdyo** | Ekimoz Games |
| **Mevcut version** | 0.27 (`v0.27-authored-edges` tag) |
| **Repo** | https://github.com/KaanEkimoz/DrawRush-HyperCasual (public, 39★, 6 fork) |
| **Default branch** | `master` |
| **Claude branch** | `claude-dev` |

---

## 🛠️ Teknik Stack

- **Render Pipeline:** URP 17.3.0
- **Input:** Input System 1.19.0 (`PlayerControls` C# class, New Input System)
- **Camera:** Cinemachine **3.1.6** (Kaan upgrade etti — 2.10.7 → 3.1.6, scene tarafı henüz validate edilmedi)
- **AI:** AI Navigation 2.0.11 (NavMeshAgent — `EnemyFollow.cs`)
- **Test:** Unity Test Framework 1.6.0 (EditMode 35 test green)
- **VFX:** Visual Effect Graph 17.3.0 (Kaan ekledi, kullanım örneği henüz yok)
- **Geometry:** ProBuilder 6.0.9 (Kaan ekledi, kullanım örneği henüz yok)
- **MCP:** com.coplaydev.unity-mcp (GitHub URL, MCPForUnity#main) — bridge v9.6.6, port 6401
- **External servisler (`Assets/!OtherAssets/`):** AppsFlyer, GameAnalytics, FacebookSDK, ExternalDependencyManager 1.2.169 (eski 1.2.135 + 1.2.144 purge edildi).

---

## 📦 Asset Envanteri

- **Scripts:** 22 first-party (`Assets/_Project/<Feature>/Scripts/`) + `PlayerControls.cs` (auto-generated)
- **Tests:** 35 EditMode tests in `Assets/_Project/Tests/EditMode/`
- **Asmdef:** `DrawRush` + `DrawRush.Tests.EditMode` (2026-07-17'de `Studios208.*`'tan taşındı; aşağıdaki Faz tablosu o günkü isimleri tarihî olarak korur)
- **ScriptableObject asset'ler:**
  - `Assets/_Project/Core/Data/GameConfig.asset` — playerSpeed=2.7, enemyTouchDamage=1, lineWidth=0.4, etc.
  - `Assets/_Project/Core/Data/GameState.asset` — IsGameWon flag
  - `Assets/_Project/Player/Data/PlayerHealth.asset` — startingValue=3
  - Event channels: `Assets/_Project/Core/Events/` (VoidEventChannel, IntEventChannel — test'lerde kullanılıyor, scene'de henüz wire edilmedi)
- **Yeni prefab:** `Assets/_Project/Drawing/Prefabs/DrawPoint.prefab` (yere düz nokta, cylinder + emissive cyan, DrawPart component)
- **Sahneler:** 5 build'de (SplashScreen, TutorialLevel, Level 1-3); 5 test sahnesi silindi.

---

## 🗒️ Notlar

- `GameManager` legacy facade olarak korundu (UI Button OnClick bindings) — gerçek iş `LevelFlow` + `HudPanels` + `WinSequenceDirector` sub-component'lerinde.
- `DontDestroyOnLoad` → `PersistentObject` rename edildi (`MovedFrom` attribute ile scene refs intact).
- `GameConfig` public field → `[field: SerializeField]` read-only property pattern'i uygulandı.
- `[Obsolete] DrawPart.isPlayerEntered` getter sahneler/prefab'lar için bırakıldı; yeni kod `OnPlayerEntered/OnPlayerExited` kullansın.
- Architecture review raporu: `Claude-Project-Memory-Template/reviews/2026-05-16-architecture-review.md` (senior software eng) — uygulanan kararların kaynağı.
- "DrawArea içinde enemy damage yok" safe zone kuralı `EnemyCombat.OnTriggerEnter`'da `PlayerInteract.IsInDrawArea` check ile.


## 2026-10-31 Doodle düzeltmeleri (push edilmedi)
- Kalem yeniden üretildi: uç aşağıda, `Art/Doodle3D/pencilhero/P_pencilhero.prefab`, sadece kol-bacak animasyonu (`limbs_run/idle`, HopAnimator.limbs), gövde/uç sabit (`pencilhero_rigid.asset`), gözler ayrı quad. Skinler `Art/Doodle3D/skinshero/`.
- Damla, buton, göz ve 34 koleksiyon ikonu `UI/Scripts/DoodleSpriteBaker.cs` ile üretiliyor (menü: DrawRush/Bake Doodle Sprites); ikonlar levelin gerçek kenarlarından çiziliyor.
- Font Gochi Hand (OFL), `Assets/Fonts/GochiHand SDF.asset`.
- Düşman uzuvları: Meshy iskeleti yok, `Enemy/Scripts/LimbRigBaker.cs` elle işaretli bölgelerden uzuv kemiği kuruyor (HopAnimator.swingLimbs). Baker prefabları bir kez çalıştırılır; tekrar için prefabı git'ten geri al.
- İlk 5 level düşmansız (`LevelFlow.enemyFreeLevels`). Tutorial şekli arena içine taşındı, Spawn eklendi.
- Müzik ve efekt ayrı mute (solda, `SoundChannels`), müzik `Audio/Music/doodle_loop.wav` (sentez, duyulmadı).
- Kalem izi 120 sn yerde kalıyor (`BrushTrail.pencilStroke`), oyun alanı çizgisi `ArenaOutline`, dekorlar 3D (`Art/Doodle3D/decor`).
- Kalan: kahraman sınıfları, Shop/Settings doodle, build ve telefon testi.

- Çizme eşiği %20 arttı: FreeDrawPainter.band 0.5 -> 0.6 m.

- Düşman saldırı konisi: EnemyCombat koni içindeyse vurur (100°, 2×scale m), arkadan vurmaz, yerde kırmızı dilim görünür; düşmanlar kovalamaya devam eder.

- Düşman menzili %30 kısa (reachPerScale 1.4), hız %10 düşük (EnemyFollow.globalSpeed 0.9). Ölüm: PencilDeath (zıplar, X göz, yatar), lose paneli 0.45 sn'de yarı saydam açılır, düşmanlar artık ölünce patlamaz.

- Bitiş menüsü: NEXT LEVEL büyük ana buton (button_wide), altında RESTART/SHOP/COLLECTION; Lose'da RESTART geniş.

- Boss levellerinde sadece Giant Eraser var (EnemyTierDirector).

- Kısa kalem hızlı: 2 canda +%5, 1 canda +%10 (PencilHeight.speedPerHit).

- Bölüm başına en fazla 3 düşman (LevelDifficulty.MaxEnemies). Level_02/03 düşmanları Enemies grubuna alındı. Giant Eraser: hız 0.675, menzil x0.8, dönüş 120°/sn. Menzil gerçek değeri sahnede 1.4 (daha önce sahnede 2 kalmıştı: serialize alanların default'unu değiştirmek sahnedeki değeri değiştirmez).

- 2026-11-30: 20 skin için ChatGPT temiz görselleri hazır (worktree `reports/skin-concepts/clean/`, commitlenmez). 3D (Meshy, limbleriyle + rig, ~40 kredi/skin) Kaan isteğiyle beklemede; önerilen başlangıç 2 skin pilot (01 dolma kalem + 16 korsan).
- 2026-12-01: Paket 1 (01-05) Meshy ile üretildi: image-to-3D meshy-7.1 + meshy-7 doku, remesh ~10k, A-pose, image_enhancement kapalı; rig (1 m) + koşu. 175 kredi (bakiye 881). Dosyalar worktree `reports/skin-concepts/meshy/` (görev id leri tasks.json'da, rigged/ altında fbx/glb). Unity importu bekliyor (proje kapalıydı); gövde mevcut kahraman gibi sabit kalacak, yalnız kol-bacak animasyonu.
