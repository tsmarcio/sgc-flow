-- Aula: ORDER BY, TOP, ASC e DESC.
SELECT ProductID, Name, ProductNumber
FROM Production.Product
ORDER BY ProductID ASC;

-- Solução apresentada na aula: os quatro menores IDs existentes.
SELECT TOP (4) Name, ProductNumber
FROM Production.Product
ORDER BY ProductID ASC;

-- Solução precisa se o enunciado exigir ProductID entre 1 e 4.
SELECT TOP (4) ProductID, Name, ProductNumber
FROM Production.Product
WHERE ProductID BETWEEN 1 AND 4
ORDER BY ProductID ASC;

-- Exemplo complementar: produtos mais caros, desempate por ID.
SELECT TOP (10) ProductID, Name, ListPrice
FROM Production.Product
ORDER BY ListPrice DESC, ProductID ASC;
