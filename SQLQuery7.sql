USE [PROJEİHALEDB];
GO

INSERT INTO dbo.Kullanicilar (kullaniciAd, sifre, Role)
VALUES
    ('admin', '1234', 'Admin'),
    ('user1', '1234', 'User');
GO

SELECT * FROM dbo.Kullanicilar;