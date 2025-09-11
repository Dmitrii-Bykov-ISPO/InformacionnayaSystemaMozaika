CREATE DATABASE [ИнформационнаяСистемаМозайка];
GO

USE [ИнформационнаяСистемаМозайка];
GO

CREATE TABLE Partner (
    PartnerID INT IDENTITY PRIMARY KEY NOT NULL,
    Type NVARCHAR(100) NOT NULL,
    CompanyName NVARCHAR(255) NOT NULL,
    LegalAddress NVARCHAR(255) NOT NULL,
    INN NVARCHAR(50) NOT NULL,
    DirectorFullName NVARCHAR(255) NOT NULL,
    PhoneNumber NVARCHAR(50) NULL,
    Email NVARCHAR(100) NULL,
    Logo VARBINARY(MAX) NULL,
    CurrentRating DECIMAL(10,2) NULL
);

CREATE TABLE Dealer (
    DealerId INT IDENTITY PRIMARY KEY NOT NULL,
    INN NVARCHAR(50) NOT NULL,
    Type NVARCHAR(100) NOT NULL,
    Name NVARCHAR(255) NOT NULL
);

CREATE TABLE Package (
    Id INT IDENTITY PRIMARY KEY NOT NULL,
    Width DECIMAL(10,2) NOT NULL CHECK (Width > 0),
    Length DECIMAL(10,2) NOT NULL CHECK (Length > 0),
    Height DECIMAL(10,2) NOT NULL CHECK (Height > 0)
);

CREATE TABLE Material (
    MaterialId INT IDENTITY PRIMARY KEY NOT NULL,
    Type NVARCHAR(100) NOT NULL,
    Name NVARCHAR(255) NOT NULL,
    PackageSize INT NOT NULL CHECK (PackageSize >= 0),
    UnitOfMeasurement NVARCHAR(50) NOT NULL,
    Description NVARCHAR(255) NULL,
    Image VARBINARY(MAX) NULL,
    Price DECIMAL(10,2) NOT NULL CHECK (Price > 0),
    MinimalAmount DECIMAL(10,2) NOT NULL CHECK (MinimalAmount > 0)
);

CREATE TABLE Product (
    ProductArticle INT IDENTITY PRIMARY KEY NOT NULL,
    Type NVARCHAR(100) NOT NULL,
    Name NVARCHAR(255) NOT NULL,
    Description NVARCHAR(MAX) NULL,
    Image VARBINARY(MAX) NULL,
    MinimalPriceForPartner DECIMAL(10,2) NOT NULL CHECK (MinimalPriceForPartner > 0),
    PackageId INT NOT NULL FOREIGN KEY REFERENCES Package(Id),
    WeightWithoutPackage DECIMAL(10,2) NOT NULL CHECK (WeightWithoutPackage > 0),
    WeightWithPackage DECIMAL(10,2) NOT NULL CHECK (WeightWithPackage > 0),
    QualitySertificate VARBINARY(MAX) NULL,
    QualityStandards NVARCHAR(255) NULL,
    TimeToCreate TIME NOT NULL,
    PrimeCost DECIMAL(10,2) NOT NULL CHECK (PrimeCost > 0),
);

CREATE TABLE Workshop (
    WorkshopId INT IDENTITY PRIMARY KEY NOT NULL,
    Address NVARCHAR(255) NOT NULL,
    ProductArticle INT NOT NULL FOREIGN KEY REFERENCES Product(ProductArticle)
);

CREATE TABLE ProductMaterials (
    Material	 INT NOT NULL FOREIGN KEY REFERENCES Material(MaterialId),
    ProductArticle	 INT NOT NULL FOREIGN KEY REFERENCES Product(ProductArticle),
    MaterialAmount Decimal(10,2) NOT NULL CHECK (MaterialAmount >= 0),
    PRIMARY KEY (Material, ProductArticle)
);


CREATE TABLE Employee (
    EmployeeId INT IDENTITY PRIMARY KEY NOT NULL,
    FullName NVARCHAR(255) NOT NULL,
    Bday DATE NOT NULL CHECK (Bday > '1900-01-01'),
    PassportData NVARCHAR(50) NULL,
    BankRequisites NVARCHAR(255) NULL,
    HasFamily BIT NOT NULL,
    HealthStatus NVARCHAR(50) NULL CHECK (HealthStatus IN ('Болен', 'Здоров')),
    WorkshopId INT NULL FOREIGN KEY REFERENCES Workshop(WorkshopId)
);

CREATE TABLE AccessLevel (
    LevelId INT IDENTITY PRIMARY KEY NOT NULL,
    Door NVARCHAR(100) NOT NULL
);

CREATE TABLE EmployeeAccessLevel (
    EmployeeAccessLevelId INT IDENTITY PRIMARY KEY NOT NULL,
    LevelId INT NOT NULL FOREIGN KEY REFERENCES AccessLevel(LevelId),
    EmployeeId INT NOT NULL FOREIGN KEY REFERENCES Employee(EmployeeId)
);

CREATE TABLE EmployeeMoveHistory (
    EmployeeMoveHistoryId INT IDENTITY PRIMARY KEY NOT NULL,
    EmployeeAccessLevelId INT NOT NULL FOREIGN KEY REFERENCES EmployeeAccessLevel(EmployeeAccessLevelId),
    Date DATETIME NOT NULL CHECK (Date > '2000-01-01'),
    MoveType INT NOT NULL CHECK (MoveType IN (0,1))
);

CREATE TABLE Storage (
    StorageId INT IDENTITY PRIMARY KEY NOT NULL,
    Address NVARCHAR(255) NOT NULL
);

CREATE TABLE MaterialOnStorage (
    MaterialOnStorageId INT IDENTITY PRIMARY KEY NOT NULL,
    MaterialId INT NOT NULL FOREIGN KEY REFERENCES Material(MaterialId),
    StorageId INT NOT NULL FOREIGN KEY REFERENCES Storage(StorageId),
    ReservedAmount DECIMAL(10,2) NOT NULL CHECK (ReservedAmount >= 0),
    TotalOnStorage DECIMAL(10,2) NOT NULL CHECK (TotalOnStorage >= 0),
    FreeLeft DECIMAL(10,2) NOT NULL CHECK (FreeLeft >= 0)
);

CREATE TABLE Applications (
    ApplicationsId INT IDENTITY PRIMARY KEY NOT NULL,
    PartnerId INT NOT NULL FOREIGN KEY REFERENCES Partner(PartnerId),
    Date DATETIME NOT NULL CHECK (Date > '2000-01-01'),
    ProductArticle INT NOT NULL FOREIGN KEY REFERENCES Product(ProductArticle),
    ProductAmount INT NOT NULL CHECK (ProductAmount >= 0),
    DeliveryDate DATETIME NOT NULL CHECK (DeliveryDate > '2000-01-01'),
    Cost DECIMAL(10,2) NOT NULL CHECK (Cost >= 0),
    ManagerId INT NOT NULL FOREIGN KEY REFERENCES Employee(EmployeeId),
    Status INT NOT NULL CHECK (Status IN (0,1,2,3,4,5,6,7)) 
);

CREATE TABLE SellLocations (
    LocationId INT IDENTITY PRIMARY KEY NOT NULL,
    PartnerId INT NOT NULL FOREIGN KEY REFERENCES Partner(PartnerId),
    LegalAddress NVARCHAR(255) NOT NULL
);

CREATE TABLE SellHistory (
    SellId INT IDENTITY PRIMARY KEY NOT NULL,
    PartnerId INT NOT NULL FOREIGN KEY REFERENCES Partner(PartnerId),
    ProductArticle INT NOT NULL FOREIGN KEY REFERENCES Product(ProductArticle),
    Amount INT NOT NULL CHECK (Amount >= 0),
    Date DATETIME NOT NULL CHECK (Date > '2000-01-01')
);

CREATE TABLE RatingHistory (
    RatingId INT IDENTITY PRIMARY KEY NOT NULL,
    PartnerId INT NOT NULL FOREIGN KEY REFERENCES Partner(PartnerId),
    Before DECIMAL(10,2) NOT NULL CHECK (Before >= 0),
    After DECIMAL(10,2) NOT NULL CHECK (After >= 0),
    Amount DECIMAL(10,2) NOT NULL CHECK (Amount >= 0), 
    Date DATETIME NOT NULL CHECK (Date > '2000-01-01')
);

CREATE TABLE SupplyHistory (
    SupplyId INT IDENTITY PRIMARY KEY NOT NULL,
    MaterialOnStorageId INT NOT NULL FOREIGN KEY REFERENCES MaterialOnStorage(MaterialOnStorageId),
    DealerId INT NOT NULL FOREIGN KEY REFERENCES Dealer(DealerId),
    Amount DECIMAL(10,2) NOT NULL CHECK (Amount > 0),
    Date DATETIME NOT NULL CHECK (Date > '2000-01-01')
);
