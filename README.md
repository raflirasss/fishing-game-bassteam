# Bass Team

Game Unity 2D pixel art, hadiah perpisahan untuk Bass. Unity 6000.7.1f1, Windows x64.

Buka scene **`Assets/BassTeam/Scenes/Main.unity`**, tekan Play.

## Mau ubah apa, buka apa

Semua dilakukan di Unity Editor, tanpa menyentuh kode. **Ubah saat Play Mode mati.** Perubahan di scene saat Play Mode hilang begitu Play dihentikan.

| Mau ubah | Buka | Bagian |
|---|---|---|
| Kecepatan penanda, lebar zona, lama tunggu, tinggi lemparan | `Data/GameTuning` | semua angka di sana, ada penjelasan kalau kursor didiamkan di atasnya |
| Nama barang, surat, foto, voice note satu orang | `Data/People/{Nama}` | centang **Edited By Hand** sesudahnya |
| Voice note satu orang, tanpa lewat `Submissions/` | taruh filenya di `Audio/Voice/`, pasang di `Data/People/{Nama}` | centang **Edited By Hand**, lalu jalankan Import Submissions sekali untuk membuat waveform |
| Urutan orang di buku | `Data/Roster` | seret barisnya |
| Teks di layar (PRESS SPACE..., It got away!, judul, tombol) | scene, klik objeknya, lalu anaknya yang bernama `Text` | kotak Text |
| Teks "Not caught yet" | scene, `Book Panel` | Not Caught Text |
| Teks tombol fullscreen, ukuran jendela | scene, `Settings Panel` | Fullscreen button |
| Suara dan keras pelannya masing-masing | scene, `Game Audio` | Sounds |
| Volume musik saat baca surat | scene, `Game Menus` | Volume of music and water |
| Jumlah, warna, kecepatan confetti | scene, `Confetti` | |
| Getaran bar, kedip zona | scene, `Timing Bar` | Miss, Hit |
| Pantulan barang, tarikan pelampung | scene, `Fishing Effects` | Small movements |
| Tampilan semua tombol teks sekaligus (gambar, font, warna) | `Prefabs/Text Button` | posisi dan ukuran tetap diatur per tombol di scene |
| Tampilan semua tombol ikon, slider, atau slot buku sekaligus | `Prefabs/Icon Button`, `Slider`, `Book Slot` | sama |

`Data/`, `Audio/`, dan `Prefabs/` ada di `Assets/BassTeam/`. Untuk mencari objek di scene, ketik namanya di kotak pencarian panel Hierarchy.

## Memindahkan barang di layar

Seret saja di Scene view. Game membaca posisi dari scene dan membulatkannya ke pixel saat mulai.

- **Bobber**: tempat kail mendarat. Pilih juga `Ripple`, `Splash`, `Small Splash`, `Big Splash`, dan `Alert`, lalu geser bersamaan supaya cipratannya ikut.
- **Rod Tip** (anak dari `Rod`): ujung joran, tempat tali dimulai.
- **Caught Item**: posisi barang di atas kepala Bass.
- **Lake Area**: daerah kilau air.
- **Kotak teks** (`Cast Prompt`, `First Time Hint`, `Message`): lebarnya menyesuaikan teks. Untuk melihat hasilnya tanpa Play, klik kanan komponen Text Panel lalu **Fit to text**.

Supaya tetap tajam: ukuran font hanya **16 atau 32**, dan **Scale selalu 1**. Kalau mau lebih besar, ubah Width dan Height.

## Mengganti gambar dan suara

Timpa file di `Assets/BassTeam/Art/` atau `Assets/BassTeam/Audio/Sfx/` dengan nama yang sama. Selesai.

- Musik: taruh `music.ogg` di `Assets/BassTeam/Audio/Resources/`. Tanpa file itu game tetap jalan.
- Animasi adalah gambar berjajar ke kanan. Jumlah frame dihitung dari lebar gambar.
- Skrip di `tools/` hanya membuat gambar sementara. File yang sudah kamu ganti tidak ditimpa. Untuk mendapat versi sementaranya lagi, hapus filenya lalu jalankan `python tools/make_all.py`.

## Menu Bass Team

- **Import Submissions**: mengambil kiriman tim dari folder `Submissions/`. Aman diulang. Orang yang dicentang **Edited By Hand** tidak disentuh, dan urutan di Roster tidak berubah.
- **Check Setup**: mencari kolom yang kosong, objek yang terskala, orang tanpa slot, dan sejenisnya. Klik barisnya di Console untuk loncat ke objeknya. Jalankan ini setelah banyak mengubah.
- **Build Windows**: membuat `Build/Windows/BassTeam.exe`. Bertanya dulu kalau masih ada data DUMMY. Setelah itu buka `installer/BassTeam.iss` dengan Inno Setup dan pilih Compile untuk membuat `installer/Output/BassTeam-Setup.exe`.

## Menambah orang

1. Di `Data/People`, klik kanan, Create, Bass Team, Person. Isi namanya.
2. Tambahkan ke daftar di `Data/Roster`.
3. Kalau lebih dari 15 orang: duplikat satu `Slot` di `Book Panel`, geser, lalu tambahkan ke daftar **Slots** di `Book Panel`.
4. Jalankan **Check Setup**.

Mengurangi orang cukup dengan menghapus barisnya dari Roster. Slot yang tidak terpakai hilang sendiri.

## Kalau mengubah kode

Kode ada di `Assets/BassTeam/Scripts/`, satu file satu tugas. Mulai dari `FishingGame.cs` (alur mancing) atau `GameMenus.cs` (buku, surat, settings).

- Hubungan antar objek diisi lewat Inspector. Tidak ada singleton dan tidak ada pencarian objek lewat nama.
- Mengganti nama field `[SerializeField]` membuat isinya di Inspector kosong. Tambahkan `[FormerlySerializedAs("namaLama")]` di atasnya, atau isi ulang.
- Bentuk nama barang ("Jay's Kitchen Knife") dibuat di satu tempat: `PersonData.FullItemName`.
- Menambah suara: tambahkan ke `enum Sound` dan field-nya di `GameAudio.cs`.
- Setelah mengubah: Window, General, Test Runner, EditMode, Run All.

## Kalau ada yang rusak

- Game tidak mau jalan: baca baris merah pertama di Console, lalu jalankan **Check Setup**.
- Membatalkan semua perubahan pada satu file: `git checkout -- "path/filenya"`.
- Progres pemain tersimpan di `%USERPROFILE%\AppData\LocalLow\Bass Team\Bass Team\save.json`. Hapus untuk mulai dari nol, atau pakai Reset progress di settings.
