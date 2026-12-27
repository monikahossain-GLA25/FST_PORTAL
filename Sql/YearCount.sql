
SELECT COUNT_BIG(*)

FROM dbo.FinancialStatementItem

WHERE CompanyID = @CompanyId
  AND QuarterId = 5
  AND [Year] >= 2019;
