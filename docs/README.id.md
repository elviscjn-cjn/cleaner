<p align="center">
  <a href="../README.md">简体中文</a> ·
  <a href="README.en.md">English</a> ·
  <a href="README.zh-TW.md">繁體中文</a> ·
  <a href="README.ja.md">日本語</a> ·
  <a href="README.ko.md">한국어</a> ·
  <a href="README.es.md">Español</a> ·
  <a href="README.fr.md">Français</a> ·
  <a href="README.de.md">Deutsch</a> ·
  <a href="README.ru.md">Русский</a> ·
  <a href="README.pt.md">Português</a> ·
  <a href="README.it.md">Italiano</a> ·
  <a href="README.ar.md">العربية</a> ·
  <a href="README.hi.md">हिन्दी</a> ·
  <strong>Bahasa Indonesia</strong> ·
  <a href="README.vi.md">Tiếng Việt</a> ·
  <a href="README.th.md">ไทย</a> ·
  <a href="README.tr.md">Türkçe</a> ·
  <a href="README.pl.md">Polski</a> ·
  <a href="README.nl.md">Nederlands</a> ·
  <a href="README.uk.md">Українська</a>
</p>

# cleaner

**Pengelola Tugas Windows yang membersihkan aplikasi lalu memanggil kembali aplikasi latar belakang Anda dalam satu klik.**

cleaner adalah pengelola tugas Windows yang ringan dan ditulis dengan C# serta WPF. Selain memantau dan menghentikan proses, aplikasi ini dapat menutup perangkat lunak yang tidak diperlukan dalam satu klik berdasarkan daftar putih (whitelist), membersihkan sesi secara menyeluruh sebelum mematikan komputer, lalu meluncurkan kembali utilitas baki sistem (system tray) yang biasa Anda gunakan (metode input, tangkapan layar, penerjemah, pengatur volume, dll.) secara bersamaan setelah pembersihan—tanpa perlu membukanya satu per satu secara manual.

## Pratinjau Antarmuka

| Antarmuka Utama (Gelap) | Antarmuka Utama (Terang) |
| :---: | :---: |
| ![Antarmuka Utama Gelap](images/main-dark.png) | ![Antarmuka Utama Terang](images/main-light.png) |

| Antarmuka Bahasa Inggris | Dialog Daya & Pembersihan | Menu Cepat Baki Sistem |
| :---: | :---: | :---: |
| ![Antarmuka Bahasa Inggris](images/main-en.png) | ![Dialog Daya](images/power-dialog.png) | ![Menu Baki Sistem](images/tray-menu.png) |

## Fitur Utama

- **Pemantauan Proses Berjalan**: Menampilkan proses yang sedang berjalan pada sesi saat ini, dikelompokkan berdasarkan nama aplikasi (dapat diperluas), lengkap dengan judul jendela, PID, persentase CPU, penggunaan memori fisik, dan status perlindungan; klik judul kolom untuk mengurutkan berdasarkan memori, CPU, PID, atau status. Mendukung pencarian waktu nyata (`Ctrl+F`), filter status, pilih banyak dengan menyeret klik kiri, klik ganda untuk menambah atau menghapus dari daftar putih dengan cepat, menu klik kanan (hentikan proses, tambah/hapus dari daftar putih / daftar simpan pembersihan mendalam / perlindungan sistem, salin info proses, buka lokasi berkas), `Delete` untuk menghentikan pilihan (mendukung pembatalan cepat dengan meluncurkan ulang melalui bilah notifikasi setelah dihentikan), dan `F5` untuk menyegarkan.
- **Pembersihan Satu Klik**: Menutup semua aplikasi yang tidak termasuk dalam daftar putih dan daftar perlindungan sistem dalam satu klik. Anda dapat beralih antara mode "Tutup perlahan dulu → paksa hentikan saat waktu habis" (batas tunggu dapat diatur 500–4000 ms) dan "Paksa hentikan segera", serta mendukung penutupan semua jendela folder File Explorer sekaligus (tanpa memulai ulang taskbar) dan dialog pratinjau konfirmasi sebelum membersihkan, lalu menampilkan total memori yang dibebaskan setelah pembersihan selesai.
- **Pembersihan Mendalam**: Hanya mempertahankan proses dalam "Daftar Simpan Pembersihan Mendalam" dan proses inti yang dilindungi sistem (dapat juga dialihkan untuk menggunakan daftar putih biasa), cocok untuk membebaskan memori atau membersihkan sesi sebelum mematikan komputer.
- **Pulihkan Aplikasi Latar Belakang**: Meluncurkan secara berurutan dan senyap aplikasi latar belakang yang diaktifkan namun belum berjalan sesuai "Daftar Pemulihan Aplikasi Latar Belakang", mendukung pengubahan urutan pemulihan (geser atas/bawah), pengaturan jeda peluncuran bertahap (0 / 300 / 800 / 1500 ms), serta notifikasi yang jelas menyebutkan aplikasi dan penyebab saat peluncuran gagal; mendukung berkas `.exe` biasa (termasuk argumen peluncuran) maupun aplikasi UWP (`shell:AppsFolder\...`).
- **Dialog Pembersihan & Daya**: Mendukung mematikan atau memulai ulang komputer setelah pembersihan sesuai kebijakan, serta menyediakan opsi mematikan/memulai ulang langsung tanpa pembersihan. Anda dapat menyesuaikan metode pembersihan sebelum mati (Pembersihan Mendalam / Pembersihan Satu Klik / Tutup Folder Saja / Tanpa Pembersihan), hitung mundur penyangga (0 / 3 / 5 / 10 detik, dapat dibatalkan atau dijalankan segera kapan saja), jeda tulis ke disk setelah pembersihan (0 / 450 / 1000 / 2000 ms), serta opsi menyertakan parameter paksa `/f`.
- **Daftar Putih & Perlindungan dari Salah Tutup**:
  - Daftar putih, daftar simpan pembersihan mendalam, dan daftar perlindungan inti sistem mendukung wildcard `*` dan `?`, dilengkapi pengaktifan/penonaktifan per aturan, impor `.exe` melalui penjelajah berkas, penyuntingan klik ganda, penghapusan massal, dan pemulihan ke bawaan; setiap perubahan disinkronkan langsung ke berkas `.txt` di direktori yang sama.
  - 11 proses inti pencegah layar biru (`system`, `idle`, `registry`, `smss`, `csrss`, `wininit`, `winlogon`, `services`, `lsass`, `dwm`, serta `cleaner` itu sendiri) dilindungi secara permanen oleh kunci kernel dan tidak akan pernah dihentikan di mode mana pun.
- **Baki Sistem, Pintasan Global & Menu Desktop**: Mendukung memperkecil ke baki sistem saat ditutup, mulai otomatis secara senyap ke baki sistem saat Windows menyala, 5 pilihan kombinasi pintasan global untuk pembersihan satu klik, serta menambahkan pintasan "Pembersihan Mendalam" pada menu klik kanan di area kosong desktop Windows.
- **Ringan & Animasi**: Saat jendela diperkecil atau disembunyikan ke baki sistem, pembaruan dan animasi otomatis dijeda sekaligus membebaskan memori menganggur; dilengkapi tema gelap dan terang bawaan (beralih mulus dengan `Ctrl+T`, bawaan mengikuti tema sistem) serta antarmuka dwibahasa Mandarin Sederhana/Inggris (bawaan mengikuti bahasa sistem, dapat diubah di pengaturan dan disimpan ke `cleaner.ini`).

### Argumen Baris Perintah

| Argumen | Fungsi |
| --- | --- |
| `--clean` / `-s` | Menjalankan pembersihan satu klik tanpa antarmuka dan menampilkan notifikasi baki sistem setelah selesai |
| `--deepclean` / `--deep` | Menjalankan pembersihan mendalam tanpa antarmuka |
| `--autostart` / `--tray` | Langsung berjalan senyap di baki sistem saat dimulai |
| `--theme Light\|Dark` | Menentukan tema terang atau gelap untuk sementara |
| `--lang zh\|en` | Menentukan antarmuka Bahasa Mandarin atau Bahasa Inggris untuk sementara |

## Cara Membangun

Lingkungan eksekusi dan kompilasi: Windows 10 / 11, hanya memerlukan .NET Framework 4.x bawaan sistem tanpa perlu memasang Visual Studio.

```powershell
powershell -ExecutionPolicy Bypass -File src\build.ps1
```

Skrip ini memanggil `C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe` untuk menghasilkan `cleaner.exe` di direktori root repositori. Jika berkas ikon `src\app.ico` tidak ditemukan, skrip akan otomatis menjalankan `src\generate_logo.ps1` terlebih dahulu untuk membuatnya.

## Berkas Data

cleaner membaca dan menulis berkas konfigurasi pribadi berikut di direktori yang sama dengan berkas eksekusinya (sudah ditambahkan ke `.gitignore` dan tidak akan di-commit ke repositori):

| Berkas | Kegunaan |
| --- | --- |
| `cleaner.ini` | Pengaturan aplikasi (tema, bahasa, pintasan, kebijakan pembersihan & daya, dll.) |
| `白名单.txt` | Aturan aplikasi yang dipertahankan saat pembersihan satu klik |
| `深度保留名单.txt` | Aturan aplikasi yang dipertahankan saat pembersihan mendalam |
| `系统保护名单.txt` | Aturan perlindungan sistem yang dapat disesuaikan |
| `常驻恢复清单.txt` | Daftar aplikasi latar belakang yang akan dipulihkan; lihat contoh format di [examples/常驻恢复清单.example.txt](../examples/常驻恢复清单.example.txt) |
| `cleaner-error.log` | Log kesalahan saat peluncuran gagal |

Pada saat pertama kali dijalankan, berkas-berkas daftar akan dibuat secara otomatis menggunakan templat bawaan.

> Peningkatan dari versi lama "进程与软件清理管家": Saat pertama kali dijalankan, `清理管家配置.ini` lama akan otomatis disalin menjadi `cleaner.ini` (berkas lama tetap dipertahankan), sedangkan berkas-berkas daftar tetap menggunakan nama aslinya sehingga tidak perlu migrasi; saat Anda mengubah pengaturan "Mulai Otomatis" atau "Menu Klik Kanan Desktop" di versi baru, entri registri sisa dari versi lama juga akan ikut dibersihkan.

## Lisensi

Copyright (C) 2026 Elvis

Proyek ini berlisensi sumber terbuka di bawah [GNU General Public License v3.0 (GPL-3.0)](../LICENSE): Anda bebas menggunakan, memodifikasi, dan mendistribusikan ulang proyek ini, namun setiap versi modifikasi yang dipublikasikan harus turut merilis seluruh kode sumbernya di bawah lisensi GPL-3.0 yang sama.
