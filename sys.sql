-- T?o thý m?c lýu file (n?u chýa có th? t?o trý?c trong Windows)
-- C:\Users\asus\Downloads\ShopBanHangDienTu

-- T?o Tablespace lýu ðúng vào thý m?c b?n mu?n
CREATE TABLESPACE Shop_DATA
  DATAFILE 'C:\Users\asus\Downloads\ShopBanHangDienTu\SHOP_DATA.dbf'
  SIZE 500M
  AUTOEXTEND ON NEXT 100M MAXSIZE UNLIMITED;

CREATE TABLESPACE Shop_INDEX
  DATAFILE 'C:\Users\asus\Downloads\ShopBanHangDienTu\SHOP_INDEX.dbf'
  SIZE 200M
  AUTOEXTEND ON NEXT 50M MAXSIZE UNLIMITED;

-- T?o user chính th?c
CREATE USER SHOPBANHANG IDENTIFIED BY Shop123456
  DEFAULT TABLESPACE SHOP_DATA
  TEMPORARY TABLESPACE TEMP
  QUOTA UNLIMITED ON SHOP_DATA
  QUOTA UNLIMITED ON SHOP_INDEX;

-- C?p quy?n ð?y ð? (dev nên c?p DBA cho ti?n)
GRANT DBA TO SHOPBANHANG;

-- Ki?m tra
SELECT username, default_tablespace FROM dba_users WHERE username = 'SHOPBANHANG';