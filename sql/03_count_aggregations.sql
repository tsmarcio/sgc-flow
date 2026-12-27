-- Quantidade total de produtos (inclui todas as linhas).
SELECT COUNT(*) AS TotalProdutos FROM Production.Product;
-- Quantidade com tamanho informado (podem existir repetições).
SELECT COUNT(Size) AS ProdutosComTamanho FROM Production.Product;
-- Quantidade de tamanhos distintos (ignora NULL).
SELECT COUNT(DISTINCT Size) AS TamanhosUnicos FROM Production.Product;
-- Quantidade de nomes e sobrenomes únicos separadamente.
SELECT COUNT(DISTINCT FirstName) AS NomesUnicos,
       COUNT(DISTINCT LastName) AS SobrenomesUnicos
FROM Person.Person;
-- Quantidade de combinações únicas de nome e sobrenome.
SELECT COUNT(*) AS NomesCompletosUnicos
FROM (SELECT DISTINCT FirstName, LastName FROM Person.Person) AS Nomes;

-- Funções de agregação.
SELECT MIN(ListPrice) AS MenorPreco, MAX(ListPrice) AS MaiorPreco,
       SUM(ListPrice) AS SomaPrecosLista, AVG(ListPrice) AS PrecoMedio
FROM Production.Product;
-- SUM(ListPrice) é soma de preços de catálogo, não faturamento.
SELECT Color, COUNT(*) AS Quantidade, AVG(ListPrice) AS PrecoMedio
FROM Production.Product
GROUP BY Color
ORDER BY Quantidade DESC;
