create table kullaniciprofil
(
kullaniciID int primary key,
kullaniciAd varchar(50) not null,
sifre varchar(50) not null,

);

Insert into kullaniciprofil (kullaniciID, kullaniciAd, sifre) values (1, 'ahmet', '1234');