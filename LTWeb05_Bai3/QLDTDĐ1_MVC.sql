CREATE DATABASE QL_DTDD1;
GO
USE QL_DTDD1;
GO

CREATE TABLE Loai (
  MaLoai INT IDENTITY(1,1) PRIMARY KEY,
  TenLoai NVARCHAR(100) NOT NULL
);

CREATE TABLE SanPham (
  MaSP INT IDENTITY(1,1) PRIMARY KEY,
  TenSP NVARCHAR(200) NOT NULL,
  DuongDan NVARCHAR(300), -- file ảnh (tên ảnh hoặc đường dẫn)
  Gia DECIMAL(18,2) NULL,
  MoTa NVARCHAR(MAX) NULL,
  MaLoai INT NULL
);

ALTER TABLE SanPham
  ADD CONSTRAINT FK_SanPham_Loai FOREIGN KEY (MaLoai) REFERENCES Loai(MaLoai);

CREATE TABLE KhachHang (
  MaKH INT IDENTITY(1,1) PRIMARY KEY,
  HoTen NVARCHAR(200),
  DienThoai NVARCHAR(50),
  GioiTinh NVARCHAR(10),
  SoThich NVARCHAR(200),
  Email NVARCHAR(200),
  MatKhau NVARCHAR(200)
);

CREATE TABLE GioHang (
  MaGH INT IDENTITY(1,1) PRIMARY KEY,
  MaKH INT,
  MaSP INT,
  SoLuong INT,
  Ngay DATETIME
);
INSERT INTO Loai (TenLoai) VALUES
('Nokia'),('SamSung'),('Motorola'),('LG'),('Oppo'),('Iphone'),('BPhone');

INSERT INTO SanPham (TenSP, DuongDan, Gia, MoTa, MaLoai) VALUES
('N701','N70.jpg',2000000,'Nâng cấp BN',1),
('N72','N72.jpg',2100000,'Nâng cấp BN',1),
('GalaxyA6','GalaxyA6.jpg',5200000,'Nâng cấp',2),
('MotoE5','MotoE5.jpg',2300000,'Unlimited Extra',3),
('Iphone5S','Iphone5S.jpg',5000000,'Không nâng cấp',6);

