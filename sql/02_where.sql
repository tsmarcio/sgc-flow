-- Aula 04: WHERE, AND, OR, operadores de comparação.
SELECT * FROM Person.Person
WHERE LastName = 'Miller' AND FirstName = 'Anna';

SELECT ProductID, Name, Color FROM Production.Product
WHERE Color = 'Blue' OR Color = 'Black';

-- NULL não equivale a uma cor diferente de Red.
SELECT ProductID, Name, Color FROM Production.Product
WHERE Color <> 'Red';

SELECT ProductID, Name, ListPrice FROM Production.Product
WHERE ListPrice > 1500;

SELECT ProductID, Name, ListPrice FROM Production.Product
WHERE ListPrice > 1500 AND ListPrice < 5000;

-- Desafio 1: peças com Weight > 500 e <= 700, seguindo os valores brutos da aula.
SELECT Name, Weight, WeightUnitMeasureCode
FROM Production.Product
WHERE Weight > 500 AND Weight <= 700;

-- Se o requisito for literalmente em quilogramas, converter conforme a unidade.
WITH Pesos AS (
    SELECT Name, CASE WeightUnitMeasureCode
        WHEN 'KG' THEN Weight
        WHEN 'G' THEN Weight / 1000.0
        WHEN 'LB' THEN Weight * 0.45359237
        WHEN 'OZ' THEN Weight * 0.028349523125
        ELSE NULL END AS PesoKg
    FROM Production.Product
)
SELECT Name, PesoKg FROM Pesos WHERE PesoKg > 500 AND PesoKg <= 700;

-- Desafio 2: empregados casados e assalariados.
SELECT e.BusinessEntityID, p.FirstName, p.LastName, e.JobTitle
FROM HumanResources.Employee AS e
INNER JOIN Person.Person AS p ON p.BusinessEntityID = e.BusinessEntityID
WHERE e.MaritalStatus = 'M' AND e.SalariedFlag = 1;

-- Desafio 3: Peter Krebs. A primeira consulta identifica o registro.
SELECT BusinessEntityID, FirstName, LastName FROM Person.Person
WHERE FirstName = 'Peter' AND LastName = 'Krebs';

-- A segunda abordagem usa JOIN em vez de presumir BusinessEntityID = 26.
SELECT p.BusinessEntityID, p.FirstName, p.LastName, ea.EmailAddress
FROM Person.Person AS p
INNER JOIN Person.EmailAddress AS ea ON ea.BusinessEntityID = p.BusinessEntityID
WHERE p.FirstName = 'Peter' AND p.LastName = 'Krebs';
