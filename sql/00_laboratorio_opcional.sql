-- OPCIONAL. Cria uma base independente exclusivamente para estudo.
-- Execute este arquivo somente se NÃO tiver AdventureWorks OLTP.
-- O script não altera AdventureWorks nem apaga bancos ou tabelas existentes.
USE master;
GO
IF DB_ID(N'LaboratorioAulasSql') IS NULL
    CREATE DATABASE LaboratorioAulasSql;
GO
USE LaboratorioAulasSql;
GO
IF SCHEMA_ID(N'Person') IS NULL EXEC(N'CREATE SCHEMA Person');
IF SCHEMA_ID(N'Production') IS NULL EXEC(N'CREATE SCHEMA Production');
IF SCHEMA_ID(N'HumanResources') IS NULL EXEC(N'CREATE SCHEMA HumanResources');
IF SCHEMA_ID(N'Sales') IS NULL EXEC(N'CREATE SCHEMA Sales');
GO
-- Se as tabelas existirem, não sobrescreva o conteúdo.
IF OBJECT_ID(N'Person.Person', N'U') IS NOT NULL
   OR OBJECT_ID(N'Person.EmailAddress', N'U') IS NOT NULL
   OR OBJECT_ID(N'Production.Product', N'U') IS NOT NULL
   OR OBJECT_ID(N'HumanResources.Employee', N'U') IS NOT NULL
   OR OBJECT_ID(N'Sales.Customer', N'U') IS NOT NULL
BEGIN
    THROW 50001, 'As tabelas de demonstração já existem. Selecione a base e rode as aulas 01-04.', 1;
END;
BEGIN TRY
    BEGIN TRANSACTION;
    CREATE TABLE Person.Person (
        BusinessEntityID int NOT NULL PRIMARY KEY,
        FirstName nvarchar(50) NOT NULL,
        LastName nvarchar(50) NOT NULL,
        Title nvarchar(8) NULL
    );
    CREATE TABLE Person.EmailAddress (
        BusinessEntityID int NOT NULL REFERENCES Person.Person(BusinessEntityID),
        EmailAddressID int IDENTITY(1,1) NOT NULL PRIMARY KEY,
        EmailAddress nvarchar(100) NOT NULL
    );
    CREATE TABLE Production.Product (
        ProductID int NOT NULL PRIMARY KEY,
        Name nvarchar(100) NOT NULL,
        ProductNumber nvarchar(25) NOT NULL UNIQUE,
        Color nvarchar(15) NULL,
        Size nvarchar(10) NULL,
        Weight decimal(12,2) NULL,
        WeightUnitMeasureCode nchar(3) NULL,
        ListPrice decimal(12,2) NOT NULL CHECK (ListPrice >= 0)
    );
    CREATE TABLE HumanResources.Employee (
        BusinessEntityID int NOT NULL PRIMARY KEY REFERENCES Person.Person(BusinessEntityID),
        JobTitle nvarchar(80) NOT NULL,
        MaritalStatus nchar(1) NOT NULL CHECK (MaritalStatus IN ('M', 'S')),
        SalariedFlag bit NOT NULL
    );
    CREATE TABLE Sales.Customer (
        CustomerID int NOT NULL PRIMARY KEY,
        PersonID int NULL REFERENCES Person.Person(BusinessEntityID)
    );

    -- Todos os dados abaixo são exemplos sintéticos, não registros reais.
    INSERT INTO Person.Person VALUES
        (1,'Anna','Miller','Ms.'),(2,'Peter','Krebs',NULL),
        (3,'Anna','Silva',NULL),(4,'Lucas','Miller',NULL),
        (5,'Maria','Souza',NULL),(6,'Anna','Miller',NULL);

    INSERT INTO Person.EmailAddress (BusinessEntityID, EmailAddress) VALUES
        (1,'anna.miller@example.test'),(2,'peter.krebs@example.test'),
        (3,'anna.silva@example.test'),(4,'lucas.miller@example.test');

    INSERT INTO Production.Product VALUES
        (1,'Engrenagem A','P-001','Blue','M',500,'G',100),
        (2,'Motor B','P-002','Black','L',550,'KG',2500),
        (3,'Eixo C','P-003','Red','M',700,'G',1600),
        (4,'Chapa D','P-004','Black',NULL,701,'KG',5000),
        (10,'Painel E','P-010',NULL,'S',600,'LB',800),
        (11,'Suporte F','P-011','Blue',NULL,NULL,NULL,50);

    INSERT INTO HumanResources.Employee VALUES
        (1,'Analista','M',1),(4,'Técnico','S',1),(5,'Operador','M',0);
    INSERT INTO Sales.Customer VALUES (1,1),(2,2),(3,3),(4,6),(5,NULL);

    COMMIT TRANSACTION;
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO
