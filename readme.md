# 🐤 Flappy Bird Clone (Unity + C#)

A simple **Flappy Bird-style game** built using **Unity Engine** and **C#**, designed to run on both **Windows (PC)** and **Android devices**.

---

## 🎮 Features

* Smooth player controls (tap / click to flap)
* Endless gameplay with increasing difficulty
* Randomized pipe spawning
* Collision detection and game over system
* Score tracking system
* Cross-platform support (Windows & Android)
* Lightweight and beginner-friendly project

---

## 🛠️ Built With

* 🎯 Game Engine: Unity
* 💻 Language: C#
* 📱 Platforms:

  * Windows (Standalone Build)
  * Android (APK)

---

## 📂 Project Structure

```
FlappyBird/
│
├── Assets/
│   ├── Scripts/
│   │   ├── Player.cs
│   │   ├── PipeSpawner.cs
│   │   ├── PipeMove.cs
│   │   ├── GameManager.cs
│   │
│   ├── Scenes/
│   │   ├── MainScene.unity
│   │
│   ├── Prefabs/
│   ├── Sprites/
│   ├── Audio/
│
├── ProjectSettings/
├── Packages/
```

---

## 🚀 How to Run

### ▶️ In Unity Editor

1. Open project in Unity Hub
2. Load `MainScene`
3. Click **Play**

---

### 🖥️ Build for Windows

1. Go to `File > Build Settings`
2. Select **PC, Mac & Linux Standalone**
3. Click **Switch Platform**
4. Click **Build**
5. Run the generated `.exe` file

---

### 📱 Build for Android

1. Install Android Build Support in Unity Hub
2. Go to `File > Build Settings`
3. Select **Android**
4. Click **Switch Platform**
5. Connect your device or build APK:

   * Click **Build APK**
6. Install on your Android device

---

## 🎯 Controls

| Platform | Action        |
| -------- | ------------- |
| PC       | Space / Click |
| Android  | Tap Screen    |

---

## 🧠 Game Logic Overview

* **Player Movement**: Applies upward force on input using Rigidbody2D
* **Pipes**: Spawn at intervals and move left continuously
* **Collision Detection**: Ends game on hit
* **Scoring**: Increment score when passing pipes

---

## 📌 Future Improvements

* Add sound effects and background music
* Add main menu & restart button
* Implement difficulty scaling
* Add leaderboard system
* Add animations

---

## 🐞 Known Issues

* Physics may vary slightly across devices
* Needs optimization for low-end Android devices

---

## 🙌 Credits

Inspired by the original **Flappy Bird** game by Dong Nguyen.

---

## 📄 License

This project is open-source and free to use for learning purposes.

---

## 💡 Author

Developed by *[Juned Jamal]*

---
