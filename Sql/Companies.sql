
SELECT
    c.Id AS CompanyId,
    c.NameENG AS CompanyName

FROM dbo.Company AS c

WHERE NULLIF(LTRIM(RTRIM(c.NameENG)), '') IS NOT NULL

AND EXISTS
(
    SELECT 1
    FROM dbo.FinancialStatementItem AS i

    WHERE i.CompanyID = c.Id
      AND i.QuarterId = 5
      AND i.[Year] BETWEEN 2019 AND 2026
)

ORDER BY c.NameENG, c.Id;
