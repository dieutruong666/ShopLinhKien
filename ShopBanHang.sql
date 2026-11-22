-- =================================================
-- DATABASE SHOP BÁN HÀNG ÐI?N T? - ORACLE VERSION
-- Ð? chuy?n hoàn toàn t? SQL Server ? Oracle 19c+
-- =================================================

-- 1. T?o các SEQUENCE (thay cho IDENTITY)
CREATE SEQUENCE SEQ_KHACHHANG     START WITH 1 INCREMENT BY 1 NOCACHE;
CREATE SEQUENCE SEQ_NHANVIEN      START WITH 1 INCREMENT BY 1 NOCACHE;
CREATE SEQUENCE SEQ_LOAISANPHAM   START WITH 10 INCREMENT BY 1 NOCACHE;
CREATE SEQUENCE SEQ_NHACUNGCAP    START WITH 10 INCREMENT BY 1 NOCACHE;
CREATE SEQUENCE SEQ_KHO           START WITH 10 INCREMENT BY 1 NOCACHE;
CREATE SEQUENCE SEQ_SANPHAM       START WITH 100 INCREMENT BY 1 NOCACHE;
CREATE SEQUENCE SEQ_BAOHANH       START WITH 1 INCREMENT BY 1 NOCACHE;
CREATE SEQUENCE SEQ_HOADON        START WITH 1 INCREMENT BY 1 NOCACHE;
CREATE SEQUENCE SEQ_THANHTOAN     START WITH 1 INCREMENT BY 1 NOCACHE;
CREATE SEQUENCE SEQ_USERS         START WITH 1 INCREMENT BY 1 NOCACHE;

-- 2. T?o b?ng
CREATE TABLE KhachHang (
    MaKH       NUMBER PRIMARY KEY,
    HoTen      NVARCHAR2(100) NOT NULL,
    NgaySinh   DATE,
    SDT        NVARCHAR2(15) UNIQUE,
    Email      NVARCHAR2(100) UNIQUE,
    DiaChi     NVARCHAR2(200)
);

CREATE TABLE NhanVien (
    MaNV       NUMBER PRIMARY KEY,
    HoTen      NVARCHAR2(100) NOT NULL,
    ChucVu     NVARCHAR2(50),
    SDT        NVARCHAR2(15) UNIQUE,
    Email      NVARCHAR2(100) UNIQUE
);

CREATE TABLE LoaiSanPham (
    MaLoai     NUMBER PRIMARY KEY,
    TenLoai    NVARCHAR2(100) NOT NULL
);

CREATE TABLE NhaCungCap (
    MaNCC      NUMBER PRIMARY KEY,
    TenNCC     NVARCHAR2(100) NOT NULL,
    DiaChi     NVARCHAR2(200),
    SDT        NVARCHAR2(15),
    Email      NVARCHAR2(100)
);

CREATE TABLE Kho (
    MaKho      NUMBER PRIMARY KEY,
    TenKho     NVARCHAR2(100) NOT NULL,
    DiaChi     NVARCHAR2(200)
);

CREATE TABLE SanPham (
    MaSP       NUMBER PRIMARY KEY,
    TenSP      NVARCHAR2(100),
    MaLoai     NUMBER CONSTRAINT FK_SanPham_Loai REFERENCES LoaiSanPham(MaLoai),
    MaNCC      NUMBER CONSTRAINT FK_SanPham_NCC REFERENCES NhaCungCap(MaNCC),
    MaKho      NUMBER CONSTRAINT FK_SanPham_Kho REFERENCES Kho(MaKho),
    DonGia     NUMBER(18,2),
    SoLuong    NUMBER(10),
    HinhAnh    NVARCHAR2(255),
    MoTa       NCLOB
);

CREATE TABLE BaoHanh (
    MaBH       NUMBER PRIMARY KEY,
    MaSP       NUMBER CONSTRAINT FK_BaoHanh_SP REFERENCES SanPham(MaSP),
    ThoiHan    NUMBER(4), -- s? tháng
    DieuKien   NVARCHAR2(200)
);

CREATE TABLE HoaDon (
    MaHD              NUMBER PRIMARY KEY,
    MaKH              NUMBER CONSTRAINT FK_HoaDon_KH REFERENCES KhachHang(MaKH),
    MaNV              NUMBER CONSTRAINT FK_HoaDon_NV REFERENCES NhanVien(MaNV),
    NgayLap           DATE DEFAULT SYSDATE NOT NULL,
    TongTien          NUMBER(18,2),
    TenNguoiNhan      NVARCHAR2(100),
    DiaChiGiaoHang    NVARCHAR2(255),
    SoDienThoai       NVARCHAR2(20),
    Ghichu            NVARCHAR2(1000)
);

CREATE TABLE ChiTietHoaDon (
    MaHD       NUMBER CONSTRAINT FK_CTHD_HoaDon REFERENCES HoaDon(MaHD),
    MaSP       NUMBER CONSTRAINT FK_CTHD_SanPham REFERENCES SanPham(MaSP) ON DELETE CASCADE,
    SoLuong    NUMBER(10) NOT NULL,
    DonGia     NUMBER(18,2) NOT NULL,
    PRIMARY KEY (MaHD, MaSP)
);

CREATE TABLE ThanhToan (
    MaTT       NUMBER PRIMARY KEY,
    MaHD       NUMBER CONSTRAINT FK_ThanhToan_HoaDon REFERENCES HoaDon(MaHD),
    HinhThuc   NVARCHAR2(50),
    NgayTT     DATE DEFAULT SYSDATE NOT NULL,
    SoTien     NUMBER(18,2)
);

-- B?ng Users (ðãng nh?p)
CREATE TABLE Users (
    SerId        NUMBER PRIMARY KEY,
    Username     NVARCHAR2(100) UNIQUE NOT NULL,
    PasswordHash NVARCHAR2(255) NOT NULL,
    FullName     NVARCHAR2(150),
    Role         NVARCHAR2(50) DEFAULT 'user' NOT NULL
);

-- ==============================================
-- NH?P D? LI?U M?U
-- ==============================================

-- LoaiSanPham
INSERT INTO LoaiSanPham (MaLoai, TenLoai) VALUES (1, N'Laptop');
INSERT INTO LoaiSanPham (MaLoai, TenLoai) VALUES (2, N'Ði?n tho?i');
INSERT INTO LoaiSanPham (MaLoai, TenLoai) VALUES (3, N'Tai nghe');

-- Kho
INSERT INTO Kho VALUES (1, N'Kho Trung Tâm', N'123 Nguy?n Vãn Linh, Q7, TP.HCM');
INSERT INTO Kho VALUES (2, N'Kho Hà N?i', N'45 Gi?i Phóng, Hà N?i');
INSERT INTO Kho VALUES (3, N'Kho Ðà N?ng', N'89 Ði?n Biên Ph?, Ðà N?ng');

-- NhaCungCap
INSERT INTO NhaCungCap VALUES (1, N'Samsung Vi?t Nam', N'B?c Ninh', N'0901234567', N'samsung@gmail.com');
INSERT INTO NhaCungCap VALUES (2, N'Apple Vi?t Nam', N'TP.HCM', N'0907654321', N'apple@gmail.com');
INSERT INTO NhaCungCap VALUES (3, N'Dell Vi?t Nam', N'TP.HCM', N'0911111111', N'dellvn@gmail.com');
INSERT INTO NhaCungCap VALUES (4, N'Asus Vi?t Nam', N'Ðà N?ng', N'0914445555', N'asusvn@gmail.com');
INSERT INTO NhaCungCap VALUES (5, N'MSI Vi?t Nam', N'Hà N?i', N'0952223333', N'msi@gmail.com');
INSERT INTO NhaCungCap VALUES (6, N'Logitech', N'Singapore', N'0939990000', N'logitech@gmail.com');

-- SanPham
INSERT INTO SanPham VALUES (1, N'Dell XPS 13', 1, 3, 1, 32000000, 10, N'images/dellxps13.jpg', N'Laptop cao c?p...');
INSERT INTO SanPham VALUES (2, N'Asus ZenBook 14', 1, 4, 1, 26000000, 8, N'images/asuszenbook14.jpg', N'M?ng nh?...');
INSERT INTO SanPham VALUES (3, N'MacBook Air M3', 1, 2, 2, 33000000, 6, N'images/macbookairm3.jpg', N'Chip M3...');
INSERT INTO SanPham VALUES (4, N'MSI Gaming GF63', 1, 5, 2, 27000000, 7, N'images/msigf63.jpg', N'Laptop gaming...');
INSERT INTO SanPham VALUES (5, N'Samsung Galaxy S24', 2, 1, 3, 28000000, 15, N'images/galaxys24.jpg', N'Flagship...');
INSERT INTO SanPham VALUES (6, N'iPhone 15 Pro', 2, 2, 3, 35000000, 12, N'images/iphone15pro.jpg', N'Chip A17...');
INSERT INTO SanPham VALUES (7, N'Logitech G Pro X Headset', 3, 6, 1, 3500000, 20, N'images/logitechgprox.jpg', N'Tai nghe gaming...');
INSERT INTO SanPham VALUES (8, N'Apple AirPods Pro 2', 3, 2, 2, 6000000, 15, N'images/airpodspro2.jpg', N'Ch?ng ?n...');
INSERT INTO SanPham VALUES (9, N'Samsung Buds 2 Pro', 3, 1, 3, 4800000, 18, N'images/buds2pro.jpg', N'Tai nghe nh? g?n...');

-- BaoHanh
INSERT INTO BaoHanh VALUES (1, 1, 24, N'L?i main, bàn phím, màn h?nh');
INSERT INTO BaoHanh VALUES (2, 2, 24, N'L?i bàn phím, pin, ? c?ng');
INSERT INTO BaoHanh VALUES (3, 3, 36, N'L?i ph?n c?ng Apple');
INSERT INTO BaoHanh VALUES (4, 4, 24, N'L?i card ð? h?a, pin');
INSERT INTO BaoHanh VALUES (5, 5, 24, N'L?i màn h?nh, pin');
INSERT INTO BaoHanh VALUES (6, 6, 24, N'L?i Face ID, màn h?nh');
INSERT INTO BaoHanh VALUES (7, 7, 12, N'L?i mic ho?c dây cáp');
INSERT INTO BaoHanh VALUES (8, 8, 12, N'L?i Bluetooth ho?c pin');
INSERT INTO BaoHanh VALUES (9, 9, 12, N'L?i k?t n?i ho?c pin');

-- KhachHang
INSERT INTO KhachHang VALUES (SEQ_KHACHHANG.NEXTVAL, N'Nguy?n Vãn An', TO_DATE('1990-03-15','YYYY-MM-DD'), N'0901234567', N'nguyenvanan@gmail.com', N'12 Nguy?n Tr?i, Qu?n 1, TP.HCM');
INSERT INTO KhachHang VALUES (SEQ_KHACHHANG.NEXTVAL, N'Tr?n Th? B?nh', TO_DATE('1988-07-22','YYYY-MM-DD'), N'0912345678', N'tranthibinh@gmail.com', N'45 Lê L?i, Ðà N?ng');
INSERT INTO KhachHang VALUES (SEQ_KHACHHANG.NEXTVAL, N'Lê Hoàng Cý?ng', TO_DATE('1995-12-01','YYYY-MM-DD'), N'0923456789', N'lehoangcuong@gmail.com', N'78 Nguy?n Hu?, TP.HCM');
INSERT INTO KhachHang VALUES (SEQ_KHACHHANG.NEXTVAL, N'Ph?m Minh Ð?c', TO_DATE('1992-05-09','YYYY-MM-DD'), N'0934567890', N'phamminhduc@gmail.com', N'23 Phan Chu Trinh, C?n Thõ');
INSERT INTO KhachHang VALUES (SEQ_KHACHHANG.NEXTVAL, N'V? Th? H?nh', TO_DATE('1998-10-28','YYYY-MM-DD'), N'0945678901', N'vothihanh@gmail.com', N'99 Bà Tri?u, Hà N?i');

-- NhanVien
INSERT INTO NhanVien VALUES (SEQ_NHANVIEN.NEXTVAL, N'Lê Th? Nhung', N'Qu?n l?', N'0902001001', N'nhung.le@shop.vn');
INSERT INTO NhanVien VALUES (SEQ_NHANVIEN.NEXTVAL, N'Ph?m Vãn Tài', N'Bán hàng', N'0902001002', N'tai.pham@shop.vn');
INSERT INTO NhanVien VALUES (SEQ_NHANVIEN.NEXTVAL, N'Nguy?n Hoàng Anh', N'Kho', N'0902001003', N'anh.nguyen@shop.vn');
INSERT INTO NhanVien VALUES (SEQ_NHANVIEN.NEXTVAL, N'Tr?n Thanh Hýõng', N'Thu ngân', N'0902001004', N'huong.tran@shop.vn');

-- Users (ðãng nh?p)
INSERT INTO Users (SerId, Username, PasswordHash, FullName, Role)
VALUES (SEQ_USERS.NEXTVAL, 'admin', '123456', N'Qu?n tr? viên', 'Admin');  -- sau này dùng BCrypt
-- ====================================================
-- PROCEDURE, FUNCTION, TRIGGER ? Oracle style
-- ====================================================

-- Ví d? 1 Procedure: Thêm khách hàng
CREATE OR REPLACE PROCEDURE sp_ThemKhachHang (
    p_HoTen   IN NVARCHAR2,
    p_SDT     IN NVARCHAR2,
    p_Email   IN NVARCHAR2,
    p_DiaChi  IN NVARCHAR2 DEFAULT NULL
) AS
    v_count NUMBER;
BEGIN
    SELECT COUNT(*) INTO v_count FROM KhachHang WHERE SDT = p_SDT OR Email = p_Email;
    IF v_count > 0 THEN
        RAISE_APPLICATION_ERROR(-20001, 'Khách hàng ð? t?n t?i (SDT ho?c Email trùng)');
    END IF;

    INSERT INTO KhachHang (MaKH, HoTen, SDT, Email, DiaChi)
    VALUES (SEQ_KHACHHANG.NEXTVAL, p_HoTen, p_SDT, p_Email, p_DiaChi);

    DBMS_OUTPUT.PUT_LINE('Thêm khách hàng thành công');
END;
/

-- Ví d? 2 Function: Tính t?ng ti?n hóa ðõn
CREATE OR REPLACE FUNCTION fn_TinhThanhTien(p_MaHD IN NUMBER)
RETURN NUMBER
IS
    v_TongTien NUMBER := 0;
BEGIN
    SELECT SUM(SoLuong * DonGia) INTO v_TongTien
    FROM ChiTietHoaDon
    WHERE MaHD = p_MaHD;

    RETURN NVL(v_TongTien, 0);
END;
/

-- Trigger t? ð?ng c?p nh?t TongTien khi thêm/s?a/xóa ChiTietHoaDon
CREATE OR REPLACE TRIGGER trg_UpdateTongTien
AFTER INSERT OR UPDATE OR DELETE ON ChiTietHoaDon
FOR EACH ROW
DECLARE
    v_MaHD NUMBER;
BEGIN
    IF INSERTING OR UPDATING THEN
        v_MaHD := :NEW.MaHD;
    ELSE
        v_MaHD := :OLD.MaHD;
    END IF;

    UPDATE HoaDon
    SET TongTien = fn_TinhThanhTien(v_MaHD)
    WHERE MaHD = v_MaHD;
END;
/

-- Trigger ki?m tra s? lý?ng t?n kho khi thêm/s?a ChiTietHoaDon
CREATE OR REPLACE TRIGGER trg_CheckTonKho
BEFORE INSERT OR UPDATE ON ChiTietHoaDon
FOR EACH ROW
DECLARE
    v_SoLuongTon NUMBER;
BEGIN
    SELECT SoLuong INTO v_SoLuongTon FROM SanPham WHERE MaSP = :NEW.MaSP;

    IF :NEW.SoLuong > v_SoLuongTon THEN
        RAISE_APPLICATION_ERROR(-20002, 'S? lý?ng t?n kho không ð?!');
    END IF;
END;
/

-- Cursor Procedure m?u: Báo cáo t?n kho (gi?ng SQL Server)
CREATE OR REPLACE PROCEDURE sp_BaoCaoTonKho
AS
    CURSOR cur_TonKho IS
        SELECT MaSP, TenSP, SoLuong FROM SanPham ORDER BY MaSP;
    v_TrangThai NVARCHAR2(50);
BEGIN
    FOR rec IN cur_TonKho LOOP
        IF rec.SoLuong <= 0 THEN
            v_TrangThai := N'H?t hàng';
        ELSIF rec.SoLuong < 5 THEN
            v_TrangThai := N'S?p h?t';
        ELSE
            v_TrangThai := N'C?n hàng';
        END IF;

        DBMS_OUTPUT.PUT_LINE('M?: ' || rec.MaSP || ' | ' || rec.TenSP || ' | SL: ' || rec.SoLuong || ' | ' || v_TrangThai);
    END LOOP;
END;
/
-- Commit
COMMIT;

