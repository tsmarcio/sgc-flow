-- Execute apenas na base sintética criada pelo arquivo 00.
IF DB_NAME() <> N'LaboratorioAulasSql'
    THROW 50010, 'Selecione a base LaboratorioAulasSql para rodar estes testes.', 1;

IF (SELECT COUNT(*) FROM Production.Product) <> 6
    THROW 50011, 'Contagem de produtos inesperada.', 1;
IF (SELECT COUNT(Size) FROM Production.Product) <> 4
    THROW 50012, 'Contagem de tamanhos preenchidos inesperada.', 1;
IF (SELECT COUNT(DISTINCT Size) FROM Production.Product) <> 3
    THROW 50013, 'Contagem de tamanhos distintos inesperada.', 1;
IF (SELECT COUNT(*) FROM Production.Product WHERE Weight > 500 AND Weight <= 700) <> 3
    THROW 50014, 'Filtro de peso bruto inesperado.', 1;
IF (SELECT COUNT(*) FROM Production.Product WHERE ProductID BETWEEN 1 AND 4) <> 4
    THROW 50015, 'Filtro de identificadores inesperado.', 1;
IF (SELECT COUNT(*) FROM HumanResources.Employee WHERE MaritalStatus='M' AND SalariedFlag=1) <> 1
    THROW 50016, 'Filtro de funcionários inesperado.', 1;
IF NOT EXISTS (
    SELECT 1 FROM Person.Person p
    JOIN Person.EmailAddress ea ON ea.BusinessEntityID=p.BusinessEntityID
    WHERE p.FirstName='Peter' AND p.LastName='Krebs' AND ea.EmailAddress='peter.krebs@example.test'
)
    THROW 50017, 'Busca de e-mail inesperada.', 1;

SELECT N'Todos os testes do laboratório passaram.' AS Resultado;
