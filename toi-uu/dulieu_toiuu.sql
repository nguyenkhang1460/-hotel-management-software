--toiuu
create database Qly_KSTU
-- Khách hàng
CREATE TABLE KHACHHANG (
    makh INT PRIMARY KEY IDENTITY, --mã tự động
    tenkh NVARCHAR(100),
    cccd VARCHAR(12) UNIQUE, -- ràng buộc k trùng
    sdt VARCHAR(15),

);

-- Nhân viên
CREATE TABLE NHANVIEN (
    manv INT PRIMARY KEY IDENTITY,
    tennv NVARCHAR(100),
    chucvu NVARCHAR(50), -- VD: Lễ tân, Quản lý
    sdt VARCHAR(15),
    cccd VARCHAR(100),
	taikhoan nVARCHAR(15),
    matkhau nVARCHAR(10),
);

-- Loại phòng
CREATE TABLE LOAIPHONG (
    maloai INT PRIMARY KEY IDENTITY,
    tenloai NVARCHAR(50), -- VD: VIP, Thường, family, đơn, đôi
	 gia DECIMAL(18,2)
);

-- Phòng
CREATE TABLE PHONG (
    maphong INT PRIMARY KEY IDENTITY,
    tenphong VARCHAR(10) UNIQUE, -- ràng buộc k trùng
    tinhtrang NVARCHAR(20), -- VD: Trống, Đã đặt, Hết
    maloai INT,
    FOREIGN KEY (maloai) REFERENCES LOAIPHONG(maloai)
);

-- Dịch vụ
CREATE TABLE DICHVU (
    madv INT PRIMARY KEY IDENTITY,
    tendv NVARCHAR(100),
    dongia DECIMAL(18,2),
	donvitinh nVARCHAR(20)
);

-- Đặt phòng
CREATE TABLE CTDATPHONG (
    mactdp INT PRIMARY KEY IDENTITY,
    makh INT,
    maphong INT,
    ngaydat DATETIME,
    ngayden DATE,
    ngaydi DATE,
    trangthai NVARCHAR(20), -- VD:  Chờ Thanh Toán, Chờ Nhận, Đã Hủy, Đã Thanh Toán
    FOREIGN KEY (makh) REFERENCES KHACHHANG(makh),
    FOREIGN KEY (maphong) REFERENCES PHONG(maphong)
);

-- Sử dụng dịch vụ
CREATE TABLE CTDICHVU (
    mactdv INT PRIMARY KEY IDENTITY,
    mactdp INT,
    madv INT,
    soluong INT,
    
    FOREIGN KEY (mactdp) REFERENCES CTDATPHONG(mactdp),
    FOREIGN KEY (madv) REFERENCES DICHVU(madv)
);

-- Hóa đơn
CREATE TABLE HOADON (
    mahd INT PRIMARY KEY IDENTITY,
    mactdp INT,
    ngaylap DATE,
    tongtien DECIMAL(18,2),
    htthanhtoan NVARCHAR(50), -- VD: Tiền mặt, Chuyển khoản
    FOREIGN KEY (mactdp) REFERENCES CTDATPHONG(mactdp)
);


INSERT INTO KHACHHANG (tenkh, cccd, sdt) VALUES
(N'Nguyễn Văn A', '012345678901', '0912345678'),
(N'Trần Thị B', '098765432109', '0987654321');

INSERT INTO NHANVIEN (tennv, chucvu, sdt, cccd, taikhoan, matkhau) VALUES
(N'Phạm Văn C', N'Lễ Tân', '0901122334', '123456789012', N'letan', N'123'),
(N'Lê Thị D', N'Quản Lý', '0911223344', '987654321098', N'admin', N'123');

INSERT INTO LOAIPHONG (tenloai, gia) VALUES
(N'VIP', 1200000.00),
(N'Thường', 600000.00);

INSERT INTO PHONG (tenphong, tinhtrang, maloai) VALUES
('P101', N'Trống', 1),
('P102', N'Trống', 2),
('P103', N'Trống', 2);

INSERT INTO DICHVU (tendv, dongia, donvitinh) VALUES
(N'Nước suối', 10000.00, N'Chai'),
(N'Giặt ủi', 50000.00, N'Kg'),
(N'Bữa sáng', 70000.00, N'Suất');

INSERT INTO CTDATPHONG (makh, maphong, ngaydat, ngayden, ngaydi, trangthai) VALUES
(1, 2, '2025-05-25 10:00:00', '2025-05-26', '2025-05-28', N'Chờ Nhận'),
(2, 3, '2025-05-24 15:00:00', '2025-05-25', '2025-05-30', N'Chờ Thanh Toán');

INSERT INTO CTDICHVU (mactdp, madv, soluong) VALUES
(1, 1, 5),
(1, 3, 2),
(2, 2, 3);

INSERT INTO HOADON (mactdp, ngaylap, tongtien, htthanhtoan) VALUES
(1, '2025-05-28', 1400000.00, N'Tiền mặt'),
(2, '2025-05-30', 1800000.00, N'Chuyển khoản');
