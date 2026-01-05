# 🎧 Dynamic Audio Manager (Unity)

A **modular, enum-driven, runtime-safe Audio Management System** for Unity that supports:

* 🎵 Background Music (BGM) with **Play / Pause / Switch**
* 🔊 Game SFX (pooled)
* 🖱️ UI SFX
* 📦 ScriptableObject-based audio library
* 🌍 Spatial (3D) and non-spatial (2D) audio
* 🧪 Runtime audio testing via dropdown UI
* ♻️ Object pooling for SFX
* 🚀 Singleton access from any script

---

## 📁 Project Structure

```
Audio/
├── AbstractAudioHandler.cs
├── AudioHUDManager.cs
├── MusicAudioHandler.cs
├── SFXAudioHandler.cs
├── AudioLibrarySO.cs
├── AudioTester.cs
├── Constants.cs
```

---

## 🧠 Core Concepts

### 1️⃣ AudioHUDManager (Singleton)

* Central entry point for **all audio playback**
* Persists across scenes (`DontDestroyOnLoad`)
* Owns:

  * Music handler (BGM)
  * SFX handler (pooled)
* Safe to call from **any script**

```csharp
AudioHUDManager.Instance.PlaySFX(SFXType.GunShoot);
```

---

### 2️⃣ AudioLibrarySO (ScriptableObject)

All audio is defined in **one place** and mapped via enums.

Supports:

* `SFXType`
* `UISFXType`
* `BGMType`

📌 **Create one via:**

```
Right Click → Create → IGR → Audio Library
```

Assign audio clips to enum entries in the Inspector.

---

## 🎮 How to Use in Any Script

### ▶️ Play Background Music

```csharp
AudioHUDManager.Instance.PlayMusic(BGMType.Gameplay);
```

### ⏸ Pause Music

```csharp
AudioHUDManager.Instance.PauseMusic();
```

### ⏹ Stop Music

```csharp
AudioHUDManager.Instance.StopMusic();
```

---

### 🔊 Play Game SFX

```csharp
AudioHUDManager.Instance.PlaySFX(SFXType.Blast);
```

---

### 🖱️ Play UI SFX

```csharp
AudioHUDManager.Instance.PlayUISFX(UISFXType.ButtonClick);
```

---

## 🔁 Background Music Toggle Logic

The system automatically supports:

| State                  | Result               |
| ---------------------- | -------------------- |
| No music playing       | ▶️ Play selected BGM |
| Same BGM selected      | ⏸ Pause              |
| Different BGM selected | 🔁 Stop & play new   |
| Resume after pause     | ▶️ Resume            |

This logic is implemented in `AudioTester.cs`.

---

## 🌍 Normal Audio vs Spatial (3D) Audio

### 🔹 Normal (2D) Audio

Used for:

* UI sounds
* Menu sounds
* Non-positional effects

```csharp
AudioHUDManager.Instance.PlaySFX(SFXType.CollectObject);
```

Internally:

* `AudioSource.spatialBlend = 0`

---

### 🔹 Spatial (3D) Audio (Recommended Extension)

To enable **3D positional sound**, modify `SFXAudioHandler`:

```csharp
source.spatialBlend = 1f;   // 3D sound
source.minDistance = 1f;
source.maxDistance = 15f;
```

### 🔊 Play Spatial Audio at a Position

Add this helper method to `AudioHUDManager`:

```csharp
public void PlaySpatialSFX(SFXType type, Vector3 position, float volume = 1f)
{
    var clip = audioLibrary.GetSFX(type);
    if (clip == null) return;

    var tempObj = new GameObject("SpatialSFX");
    tempObj.transform.position = position;

    var src = tempObj.AddComponent<AudioSource>();
    src.clip = clip;
    src.spatialBlend = 1f;
    src.volume = volume;
    src.Play();

    Destroy(tempObj, clip.length);
}
```

### Usage:

```csharp
AudioHUDManager.Instance.PlaySpatialSFX(
    SFXType.AstaroidCollision,
    transform.position
);
```

---

## 🧪 Runtime Audio Tester (Optional)

`AudioTester.cs` provides:

* Runtime dropdowns for:

  * BGM
  * Game SFX
  * UI SFX
* Play buttons for each
* Ideal for:

  * Designers
  * QA
  * Audio balancing

Just attach it to a Canvas UI with:

* `TMP_Dropdown`
* `Button`

---

## ⚙️ Performance & Safety

✔ Object pooling for SFX
✔ No `Update()` loops
✔ No per-frame allocations
✔ No UI Toolkit dependency
✔ Safe null guards
✔ Scene-safe singleton

---

## 🚀 Extending the System

You can easily add:

* 🎚️ Volume sliders per channel
* 🎶 Fade-in / fade-out BGM
* 🔀 Randomized SFX variants
* 🎧 Audio mixers
* 🔊 Occlusion / reverb zones

---

## ✅ Requirements

* Unity 2021+ (recommended)
* TextMeshPro (for AudioTester UI)
* No additional packages required

---

## 📜 License

Free to use, modify, and extend in personal or commercial projects.

---

## 🙌 Credits

Built as a **modular, production-ready audio framework** designed for:

* Games
* Prototypes
* Tooling
* Audio debugging

