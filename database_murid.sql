-- Script SQL: Kelas + Auth (JWT)
-- Database: PostgreSQL (modulapi)
-- Nama: Roihan Nadzif - 242410102028

-- Drop tabel lama
DROP TABLE IF EXISTS peran_person;
DROP TABLE IF EXISTS peran;
DROP TABLE IF EXISTS kelas;

-- Tabel kelas (ditambah kolom username & password)
CREATE TABLE kelas (
    id_kelas      SERIAL PRIMARY KEY,
    nama          VARCHAR(100) NOT NULL,
    nis           VARCHAR(20)  NOT NULL,
    ttl           VARCHAR(100) NOT NULL,
    jenis_kelamin VARCHAR(10)  NOT NULL,
    alamat        TEXT         NOT NULL,
    username      VARCHAR(50),
    password      VARCHAR(100)
);

-- Tabel peran
CREATE TABLE peran (
    id         SERIAL PRIMARY KEY,
    nama_peran VARCHAR(50) NOT NULL
);

-- Tabel peran_person (FK ke kelas dan peran)
CREATE TABLE peran_person (
    id       SERIAL PRIMARY KEY,
    id_kelas INT REFERENCES kelas(id_kelas),
    id_peran INT REFERENCES peran(id)
);

-- Isi data peran
INSERT INTO peran (nama_peran) VALUES
    ('admin'),
    ('users');

-- Data murid
INSERT INTO kelas (nama, nis, ttl, jenis_kelamin, alamat) VALUES
('Ahmad Rizky Pratama',  '2024001', 'Jakarta, 15 Maret 2008',       'L', 'Jl. Merdeka No.1, Jakarta'),
('Bunga Citra Lestari',  '2024002', 'Bandung, 22 Juli 2008',        'P', 'Jl. Sudirman No.5, Bandung'),
('Cahyo Nugroho',        '2024003', 'Surabaya, 10 Januari 2008',    'L', 'Jl. Diponegoro No.12, Surabaya'),
('Dina Marlina',         '2024004', 'Semarang, 5 September 2008',   'P', 'Jl. Pemuda No.3, Semarang'),
('Eko Saputra',          '2024005', 'Yogyakarta, 18 November 2008', 'L', 'Jl. Malioboro No.7, Yogyakarta');

-- 1 user admin
INSERT INTO kelas (nama, nis, ttl, jenis_kelamin, alamat, username, password) VALUES
('Administrator', '0000000', 'Jember, 1 Januari 2000', 'L', 'Jl. Admin No.1, Jember', 'admin', 'admin123');

-- Assign role admin
INSERT INTO peran_person (id_kelas, id_peran)
    SELECT k.id_kelas, p.id
    FROM   kelas k, peran p
    WHERE  k.username = 'admin'
      AND  p.nama_peran = 'admin';

-- Verifikasi
SELECT k.id_kelas, k.nama, k.username, pn.nama_peran
FROM   kelas k
INNER JOIN peran_person pp ON k.id_kelas  = pp.id_kelas
INNER JOIN peran        pn ON pp.id_peran = pn.id;
