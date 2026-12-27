
using FST_PORTAL.Models;
using Microsoft.Data.SqlClient;
using FST_PORTAL.Models;
using System.Data;
using System.Globalization;

namespace FST_PORTAL.Services;

public class ReportStore(
    IConfiguration config,
    IWebHostEnvironment env)
{
    private string Query(string file)
    {
        return File.ReadAllText(
            Path.Combine(env.ContentRootPath, "Sql", file)
        );
    }

    public async Task Load(
        Report page,
        CancellationToken token)
    {
        string? connection =
            config.GetConnectionString("DefaultConnection");

        if (string.IsNullOrWhiteSpace(connection))
        {
            page.Message = "Configure PortalDB connection string.";
            return;
        }

        await using var db = new SqlConnection(connection);

        await db.OpenAsync(token);

        // Step 1: Load company dropdown.
        using (var command =
            new SqlCommand(Query("Companies.sql"), db))
        {
            await using var rows =
                await command.ExecuteReaderAsync(token);

            while (await rows.ReadAsync(token))
            {
                page.Companies.Add(
                    new Company(
                        Convert.ToInt64(rows["CompanyId"]),
                        rows.GetString(1)
                    )
                );
            }
        }

        if (page.Companies.Count == 0)
        {
            page.Message = "No companies found.";
            return;
        }

        if (page.Message != null ||
            page.CompanyId is not long id)
        {
            return;
        }

        if (!page.Companies.Any(c => c.Id == id))
        {
            page.Message = "Select a valid company.";
            return;
        }

        if (id < int.MinValue || id > int.MaxValue)
        {
            page.Message = "Invalid company ID for stored procedure.";
            return;
        }

        // Step 2: Determine YearCount.
        int yearCount;

        using (var count =
            new SqlCommand(Query("YearCount.sql"), db))
        {
            count.Parameters.Add(
                "@CompanyId",
                SqlDbType.Int
            ).Value = (int)id;

            yearCount = checked(
                (int)Convert.ToInt64(
                    await count.ExecuteScalarAsync(token)
                )
            );
        }

        if (yearCount == 0)
        {
            page.Message = "No annual financial statements found.";
            return;
        }

        // Step 3: Call existing SP for all three groups.
        foreach (var sheet in page.Sheets)
        {
            using var command = new SqlCommand(
                "dbo.GetFinancialStatementCollection",
                db
            );

            command.CommandType = CommandType.StoredProcedure;

            command.Parameters.Add(
                "@CompanyId", SqlDbType.Int
            ).Value = (int)id;

            command.Parameters.Add(
                "@YearCount", SqlDbType.Int
            ).Value = yearCount;

            command.Parameters.Add(
                "@FSGroupId", SqlDbType.Int
            ).Value = sheet.GroupId;

            await using var reader =
                await command.ExecuteReaderAsync(token);

            while (await reader.ReadAsync(token))
            {
                if (reader["Year"] is DBNull)
                    continue;

                int year = Convert.ToInt32(reader["Year"]);

                if (year < 2019 || year > 2026)
                    continue;

                if (reader["IsVisible"] is DBNull ||
                    !Convert.ToBoolean(reader["IsVisible"]))
                {
                    continue;
                }

                string code =
                    Convert.ToString(reader["FSCode"]) ?? "";

                string? label =
                    Convert.ToString(reader["FSKey"])?.Trim();

                if (string.IsNullOrWhiteSpace(label))
                {
                    throw new InvalidDataException(
                        "Financial statement contains a missing particular."
                    );
                }

                int order = reader["FSOrder"] is DBNull
                    ? int.MinValue
                    : Convert.ToInt32(reader["FSOrder"]);

                bool highlighted =
                    reader["FSIsHighlighted"] is not DBNull &&
                    Convert.ToBoolean(reader["FSIsHighlighted"]);

                decimal? amount = reader["FSValue"] is DBNull
                    ? null
                    : Convert.ToDecimal(
                        reader["FSValue"],
                        CultureInfo.InvariantCulture
                    );

                page.AddRow(
                    sheet,
                    year,
                    code,
                    label,
                    order,
                    highlighted,
                    amount
                );
            }
        }

        if (page.Years.Count == 0)
        {
            page.Message =
                "No visible statements found for this company.";
        }
    }
}
