# Bant Ustası: Algoritma Fabrikası

CET 441 Uzaktan Eğitim İlkeleri dersi için hazırlanan mini kurs. Konu: **Algoritmik Düşünmeye Giriş** (Introduction to Algorithmic Thinking). Hedef kitle 6. sınıf (11-12 yaş), kodlamaya yeni başlayan öğrenciler. Kurs Unity ile yapılmış bir oyun; öğrenci bir oyuncak fabrikasını blok kodlarla programlayarak algoritmik düşünmeyi öğrenir.

Proje tek kişilik. Yönerge gereği kurs **1 modül, 120 dakika**. Unity kullanıldığı için %20'ye kadar (5 puan) bonus hedefleniyor; bunun şartı "platform özelliklerinin etkili kullanımı".

## Dokümanlar
Ayrıntılar `Docs/` klasöründe. Bir işe başlamadan önce ilgili dokümanı oku:

| Dosya | İçerik |
| --- | --- |
| `Docs/GameDesign.md` | Hikâye, Defne, bölümler, görevler, bloklar, puanlama, kazanımlar |
| `Docs/UI.md` | Ekranlar, akış, görev ekranı yerleşimi, adım adım modu, Defne'nin tepkileri |
| `Docs/VisualDirection.md` | Cozy minyatür maket görünümü, ışık, palet, WebGL kısıtları |
| `Docs/TechnicalDesign.md` | Sahneler, klasörler, scriptler, veri yapısı, yapım katmanları ve şu anki durum |
| `Docs/Videos/` | Bölüm videolarının metinleri (seslendirme + ekran notları), anlatıcı Berkay |
| `Docs/References/` | Görsel referanslar (ör. `cozy-workshop.png`) |

## Teknik özet
- Unity 6.3 LTS (6000.3.8f1), URP, hedef platform **WebGL** (tarayıcıda, kurulumsuz).
- Yeni Input System (`activeInputHandler: 1`); `UnityEngine.Input` kullanma, `UnityEngine.InputSystem` kullan.
- İki sahne: `Hub` (ana ekran, fabrika maketi) ve `Task` (fabrika, bütün görevler). Görevler veriyle (`LevelData`) yüklenir; her görev için ayrı sahne yok.
- Kendi kodumuz `Assets/_Project/` altında; üçüncü parti `Assets/ThirdParty/` altında.
- Bölüm videoları `Video/` altında, Remotion (React) ile kodla üretilir; ayrıntı `Video/README.md`.

## Çalışma kuralları
- Kullanıcıyla **Türkçe** konuş. Oyundaki bütün metinler Türkçe ve 6. sınıf öğrencisinin anlayacağı sadelikte.
- `.unity` ve `.prefab` dosyalarını elle yazma. Sahne ve prefab kurmak için `Assets/_Project/Scripts/Editor/` altında menüden çalışan Editor scriptleri yaz (örnek: `TaskSceneBuilder`, menü: **Bant Ustası → …**). Kullanıcı menüden tek tıkla çalıştırır.
- Görsel işlerde `Docs/VisualDirection.md` içindeki **WebGL kısıtlarına** uy.
- Oynanabilirlik önce gelir: bant, masa, makineler ve kutular her zaman net okunmalı; dekor minimum.
- Önce çalışan gri kutu, sonra cila. Bir katman bitmeden görsel cilaya geçme (istisna: ışık ve atmosfer).
- GitHub'a (`haci-parker/Introduction-to-Algorithmic-Thinking`, `main`) yalnızca kullanıcı isterse commit ve push yap.
- Kod yazdıktan sonra Unity'de derlenip denenmediyse bunu açıkça söyle; derleme hatası çıkarsa kullanıcıdan Console ekran görüntüsü iste.
