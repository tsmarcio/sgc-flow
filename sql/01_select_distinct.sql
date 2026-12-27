-- Selecione a base AdventureWorks OLTP (ou o laboratório opcional).
-- Aula 01: SELECT
SELECT * FROM Person.Person;
SELECT Title FROM Person.Person;
SELECT * FROM Person.EmailAddress;

-- Marketing: pessoas cadastradas, conforme o exercício original.
SELECT FirstName, LastName
FROM Person.Person
ORDER BY FirstName, LastName;

-- Clientes cadastrados (pessoas associadas a Sales.Customer).
SELECT DISTINCT p.BusinessEntityID, p.FirstName, p.LastName
FROM Sales.Customer AS c
INNER JOIN Person.Person AS p ON p.BusinessEntityID = c.PersonID
ORDER BY p.FirstName, p.LastName, p.BusinessEntityID;

-- Aula 02: DISTINCT
SELECT DISTINCT FirstName FROM Person.Person ORDER BY FirstName;
SELECT DISTINCT LastName FROM Person.Person ORDER BY LastName;
SELECT DISTINCT FirstName, LastName FROM Person.Person ORDER BY FirstName, LastName;

-- Nomes mais frequentes dos clientes (uma pessoa por ID).
SELECT p.FirstName, COUNT(DISTINCT p.BusinessEntityID) AS QuantidadeClientes
FROM Sales.Customer AS c
INNER JOIN Person.Person AS p ON p.BusinessEntityID = c.PersonID
GROUP BY p.FirstName
ORDER BY QuantidadeClientes DESC, p.FirstName;
