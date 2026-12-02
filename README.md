# 🍔 Burger Rush: Dapur Chef 2D

Game simulasi memasak dan *time management* 2D bertema dapur restoran burger yang dibangun menggunakan **Unity 6 (`6000.6.11f1`)**.

🌐 **Main Langsung di Browser (WebGL):** [skyleprojects.itch.io/burgerrush](https://skyleprojects.itch.io/burgerrush)

---

## 🎮 Tentang Game

Di **Burger Rush: Dapur Chef 2D**, kamu berperan sebagai chef yang harus melayani pelanggan secepat dan seakurat mungkin sebelum kesabaran mereka habis:
- **Memanggang Daging**: Goreng patty burger di atas wajan panas dengan *timing* yang tepat — angkat saat matang sempurna dan jangan sampai gosong!
- **Meracik Burger**: Susun roti bawah, daging panggang, keju, selada, tomat, hingga roti tutup sesuai pesanan pelanggan (*Burger Klasik*, *Burger Keju*, *Burger Spesial*, hingga *Paket Kombo*).
- **Menyajikan Minuman**: Tuang segelas **Es Jeruk Segar** di stasiun minuman untuk melengkapi pesanan kombo.
- **Sistem Combo & Target Harian**: Layani pelanggan beruntun untuk membangun *Combo*, kumpulkan pendapatan hingga mencapai target harian (**Rp 150.000**), dan raih gelar **Master Chef Bintang 3**!

---

## 🕹️ Kontrol Permainan

| Input | Fungsi |
|-------|--------|
| **Klik Kiri Mouse / Tap** | Memasak daging di wajan, menambah topping burger, menuang minuman, dan menyajikan pesanan ke pelanggan |
| **Tombol `Layar Penuh (F11)`** | Mengaktifkan/menonaktifkan mode layar penuh |
| **Tombol `ESC`** | Membuka/menutup menu Pause |

---

## 🛠️ Struktur Source Code

```text
BurgerRush_GitHub/
├── Assets/
│   ├── Audio/              # Efek suara (sizzle, plop, ding, coin, buzz, win) & BGM
│   ├── Editor/
│   │   ├── SetupSceneAndBuild.cs   # Generator scene & konfigurasi UI lengkap
│   │   └── WebGLBuilder.cs         # Script automated build WebGL
│   ├── Prefabs/            # Prefab FloatingText (+Rp / feedback)
│   ├── Scenes/
│   │   └── SampleScene.unity       # Scene utama permainan
│   ├── Scripts/
│   │   ├── AssemblyPlate.cs        # Logika susunan lapisan burger & tombol topping
│   │   ├── CookingGameManager.cs   # Core game loop, timer, combo, uang & victory
│   │   ├── CookingPan.cs           # Logika memasak patty (mentah -> matang -> gosong)
│   │   ├── CustomerSlot.cs         # Sistem pelanggan, balon pesanan & kesabaran
│   │   ├── DrinkMachine.cs         # Mesin minuman Es Jeruk
│   │   ├── FloatingText.cs         # Animasi teks melayang
│   │   ├── FullscreenManager.cs    # Pengatur layar penuh (WebGL & Desktop)
│   │   ├── GameEnums.cs            # Definisi enum resep & status
│   │   └── SoundManager.cs         # Pengelola BGM & SFX
│   └── Sprites/            # Aset grafis 2D (dapur, bahan, pelanggan, ikon UI)
├── Packages/               # Konfigurasi Unity Package Manager (manifest.json)
├── ProjectSettings/        # Pengaturan project Unity 6
├── .gitignore              # Aturan ignore standar Unity (Library, Temp, Logs, Build)
└── README.md
```

---

## 🚀 Cara Membuka Project di Unity

1. Pastikan **Unity Hub** dan **Unity 6 (`6000.6.11f1`)** sudah terinstal.
2. Clone atau download repository ini.
3. Buka **Unity Hub** → klik **Add** → **Add project from disk** → pilih folder project ini.
4. Unity akan otomatis mengimpor `Assets/`, mengunduh paket dari `Packages/`, dan membuat ulang folder `Library/`.
5. Buka `Assets/Scenes/SampleScene.unity` lalu tekan **Play**!
