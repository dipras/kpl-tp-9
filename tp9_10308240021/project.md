1. MEMBUAT PROJECT WEB API
Berhubung cara membuat project web api berbeda-beda untuk setiap bahasa pemrograman, langkahlangkah berikut hanya berlaku apabila dilakukan dengan menggunakan .NET dan Visual Studio. Untuk
IDE dan bahasa pemrograman lain, yang terpenting adalah nama project yang dibuat yaitu
“tpmodul8_NIM”.
A. Buka visual studio yang sudah terinstall dengan ASP.NET dan .NET 5.0 SDK atau setelahnya
B. Pilih New Project dan kemudian pilih ASP.NET Core Web API atau API (pastikan opsi ‘Enable
OpenAPI support’ tercentang).
C. Pastikan untuk memilih .NET versi 5.0 atau yang lebih baru.
D. Masukkan nama projek “tpmodul9_NIM”.
E. Langkah-langkah yang disertai gambar dapat dilihat pada link berikut ini (cukup dilihat pada
bagian “Create a Web API project”):
https://docs.microsoft.com/en-us/aspnet/core/tutorials/min-web-api?view=aspnetcore6.0&tabs=visual-studio
F. Setelah project tersebut selesai dibuat, coba run programnya, dan tunggu sampai program
selesai di-compile.
2. MELAKUKAN GIT COMMIT PADA PROJECT YANG DIBUAT
Task atau langkah-langkah yang perlu dikerjakan adalah sebagai berikut:
A. Buatlah github public repository kosong (pastikan bagian “Initialize this repository with” tidak
ada yang dicentang pada saat membuat repository baru) melalui https://github.com/
B. Melakukan inisialisasi git repository di folder project yang dibuat.
C. Pastikan untuk menambahkan file “.gitignore” baik manual atau dengan menggunakan visual
studio/IDE. Untuk project dengan C# dapat melihat referensi file “.gitignore” pada link berikut
ini:
https://github.com/github/gitignore/blob/main/VisualStudio.gitignore
D. Membuat commit untuk versi pertama dari project yang dibuat dengan pesan commit bebas.
E. Melakukan git push ke github repo.

3. IMPLEMENTASI WEB API
Dari master/main branch dan class utama, buatlah program/aplikasi web API dari spesifikasi sebagai
berikut ini:
A. API yang dibuat menggunakan data dari kelas Mahasiswa.
B. API yang dibuat mempunyai lokasi sebagai berikut ‘/api/mahasiswa’, URL domain boleh dari
port mana saja, misalnya https://localhost:5001/api/mahasiswa (port bebas)
C. Secara default, program yang dibuat memiliki array/list mahasiswa dari anggota kelompok anda
(tuliskan nama anda di urutan pertama/paling atas), contohnya:
i. Nama:“LeBron James”, Nim:“1302000001”
ii. Nama: “Stephen Curry”, Nim: “1302000002”
iii. dst.
D. Gunakan teknologi API sehingga program tersebut dapat menerima HTTP request sebagai
berikut:

i. GET /api/mahasiswa: mengembalikan output berupa list/array dari semua objek
mahasiswa yang tersimpan
ii. GET /api/mahasiswa/{index}: mengembalikan output berupa objek mahasiswa untuk
index ke-‘index'
iii. POST /api/mahasiswa: menambahkan objek mahasiswa baru dengan menyertakan
nama dan nim
iv. DELETE /api/mahasiswa/{index}: menghapus objek mahasiswa dengan index ke-
‘index’
E. Impementasi yang dibuat tidak menggunakan database, cukup disimpan sebagai suatu variable,
dan gunakan “static” di variable tersebut yang menyimpan list/array dari objek-objek mahasiswa

F. Dalam pembuatan program/aplikasi ini, anda dapat mengasumsikan bahwa input dari user
selalu benar dan sesuai dengan tipe data yang diharapkan.
4. MENDEMONSTRASI WEB API
Beberapa skenario yang harus dicoba untuk memastikan jika program telah berjalan dengan baik.
Buatlah dokumen yang berisi semua screenshot dari hasil uji coba scenario yang disebutkan pada list
berikut ini:
A. Mencoba “GET /api/mahasiswa” saat baru dijalankan (mengeluarkan list nama mahasiswa dan
nim anggota kelompok):

B. Menambahkan mahasiswa => Nama:“John Doe” dan NIM:“1302199999” dengan “POST
/api/mahasiswa
C. Cek list/array dari semua mahasiswa lagi dengan “GET /api/mahasiswa”, pastikan mahasiswa
yang baru ditambahkan sebelumnya ada di list mahasiswa:
D. Mencoba meminta mahasiswa dengan index 0,“GET /api/mahasiswa/0” yang seharusnya
mengeluarkan nama dan nim anda:
E. Menghapus objek mahasiswa dengan index ke-0 dengan “DELETE /api/mahasiswa/0”
F. Cek list/array dari semua mahasiswa sekali lagi dengan “GET /api/mahasiswa”, pastikan nama
anda sudah tidak muncul di list tersebut:

5. MELAKUKAN COMMIT
Pada branch master/main:
A. Lakukan commit dengan pesan “menambahkan API mahasiswa”.
B. Lakukan push ke github ke branch yang dibuat di bagian sebelumnya.

6. PENGUMPULAN FILE/TUGAS PENDAHULUAN
Kumpulkan semua file berikut dalam bentuk file zip/rar/7zip:
A. Source code dari project yang dibuat
B. File docx/pdf yang berisi:
i. Link github repository
ii. Screenshot hasil run (demonstrasi di bagian nomor 4)
iii. Penjelasan singkat dari kode implementasi yang dibuat (beserta screenshot dari
potongan source code yang dijelaskan).