ALTER TABLE dbo.kullaniciprofil
ADD Role VARCHAR(50) NOT NULL
    CONSTRAINT DF_kullaniciprofil_Role DEFAULT ('User');
GO

-- İstediğiniz hesabı Admin yapın (örneğin ahmet)
UPDATE dbo.kullaniciprofil
SET Role = 'Admin'
WHERE kullaniciAd = 'ahmet';

SELECT kullaniciID, kullaniciAd, Role
FROM dbo.kullaniciprofil;