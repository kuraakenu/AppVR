# Mountain Village VR

Mountain Village VR merupakan aplikasi eksplorasi lingkungan virtual berbasis Android yang dikembangkan menggunakan Unity dan Google Cardboard. Pengguna dapat menjelajahi desa bergaya low-poly melalui sistem teleportasi berbasis tatapan tanpa memerlukan controller tambahan.

## Fitur

- Lingkungan virtual berupa pegunungan, hutan, rumah, dan danau.
- Tampilan stereoskopis dan head tracking menggunakan Google Cardboard.
- Delapan titik teleportasi dengan navigasi berbasis graph.
- Gaze-based teleportation: menatap marker selama 2 detik untuk berpindah lokasi.
- Marker berbentuk floating diamond dengan animasi melayang dan berputar.
- Feedback visual berupa perubahan warna cyan, kuning, dan hijau.
- Marker lokasi yang ditempati disembunyikan; hanya tujuan yang terhubung dengan lokasi saat ini yang ditampilkan.
- Navigasi dua arah sesuai konfigurasi rute.

## Teknologi

| Teknologi | Keterangan |
| --- | --- |
| Unity | 6000.6.4f1 |
| Google Cardboard XR Plugin | 1.36.0 |
| Render Pipeline | Universal Render Pipeline (URP) |
| Bahasa pemrograman | C# |
| Platform | Android |
| Scripting Backend | IL2CPP |
| Arsitektur | ARM64 |
| Graphics API | OpenGLES3 |

## Cara Menggunakan

1. Instal APK pada smartphone Android yang mendukung head tracking Cardboard.
2. Buka aplikasi dalam orientasi landscape dan pasang smartphone pada VR Box atau Google Cardboard.
3. Gerakkan kepala untuk melihat lingkungan virtual.
4. Arahkan pandangan ke marker cyan selama dua detik.
5. Marker berubah warna sebagai indikator proses teleportasi.
6. Setelah berpindah, pilih salah satu marker tujuan berikutnya yang tersedia.

## Sistem Navigasi

Navigasi menggunakan graph, dengan setiap titik menyimpan daftar titik tujuan yang terhubung. Sistem membatasi teleportasi berdasarkan daftar tersebut, bukan hanya jarak antartitik.

Contoh ilustrasi hubungan antartitik (bukan konfigurasi rute final):

```mermaid
graph LR
    A --- B
    A --- C
    C --- D
```

Jika pengguna berada di A, hanya B dan C yang tersedia. Setelah berpindah ke C, hanya A dan D yang tersedia.

## Script Utama

| Script | Fungsi |
| --- | --- |
| `GazeTeleport.cs` | Mendeteksi tatapan dengan raycast, menghitung dwell time, memindahkan Player, memberikan feedback warna, dan membatasi visibilitas serta akses marker. |
| `TeleportNode.cs` | Menyimpan daftar `connectedPoints` untuk setiap titik teleportasi. |
| `FloatingMarker.cs` | Mengatur animasi melayang dan rotasi marker. |

Struktur objek teleportasi:

```text
TeleportPoint
├── Cube          # Marker, Renderer, Box Collider, FloatingMarker
└── LandingPoint  # Posisi pendaratan
```

Komponen `TeleportNode` dipasang pada parent `TeleportPoint`. Daftar seluruh node dideteksi otomatis saat aplikasi berjalan, sedangkan `Starting Points` dan `Connected Points` dikonfigurasi melalui Inspector.

## Menjalankan Project di Unity

1. Buka folder project melalui Unity Hub menggunakan versi Unity yang sesuai.
2. Pastikan URP dan Google Cardboard XR Plugin tersedia.
3. Buka scene `Asli`.
4. Pastikan referensi Player, Main Camera, dan Starting Points pada `GazeTeleport` sudah terisi.
5. Tekan Play untuk memeriksa visibilitas marker dan konfigurasi navigasi.

## Build Android

1. Buka **File → Build Profiles** dan pilih Android.
2. Pastikan scene `Asli` terdaftar dalam Scene List.
3. Pastikan Cardboard aktif pada XR Plug-in Management untuk Android.
4. Gunakan IL2CPP, ARM64, dan OpenGLES3.
5. Klik **Build** untuk menghasilkan APK.
6. Instal APK secara manual pada smartphone jika instalasi melalui ADB gagal.

## Preview

<!-- Tambahkan screenshot environment dan tampilan VR Android di sini. Contoh:
![Environment](docs/images/environment.png)
![Android VR](docs/images/android-vr.png)
-->

## Aset dan Kredit

- Unity Technologies — Unity dan Universal Render Pipeline.
- Google — Google Cardboard XR Plugin.
- Pure Poly — Free Low Poly Nature Forest.
- Aset tambahan dari Unity Asset Store mengikuti lisensi masing-masing aset.

## Tujuan Pengembangan

Project ini dikembangkan sebagai tugas perkuliahan Virtual Reality untuk menerapkan pembuatan lingkungan virtual, interaksi berbasis tatapan, navigasi teleportasi, dan deployment aplikasi VR pada perangkat Android.
