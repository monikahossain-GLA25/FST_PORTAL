
function exportFilteredData() {
    const wb = XLSX.utils.book_new();

    const selectedYears = Array.from(
        document.querySelectorAll('#yearCheckboxes input:checked')
    ).map(cb => cb.value);

    const selectedTypes = Array.from(
        document.querySelectorAll('#statementTypes input:checked')
    ).map(cb => cb.id);

    if (selectedYears.length === 0 || selectedTypes.length === 0) {
        alert('Please select at least one year and one statement type.');
        return;
    }

    const statements = {
        balanceSheet: {
            id: 'balanceData',
            name: 'Balance Sheet'
        },
        incomeStatement: {
            id: 'incomeData',
            name: 'Income Statement'
        },
        cashFlow: {
            id: 'cashflowData',
            name: 'Cash Flow'
        }
    };

    selectedTypes.forEach(type => {
        const tableBody =
            document.getElementById(statements[type].id);

        const headerRow =
            tableBody.parentElement.querySelector('thead tr');

        const headers = Array.from(headerRow.cells)
            .map(cell => cell.textContent.trim());

        // Determine the indices of the selected years
        const yearIndices = selectedYears
            .map(year => headers.indexOf(year))
            .filter(index => index !== -1);

        // Prepare worksheet data
        const wsData = [];

        const header = ['Particulars', ...selectedYears];

        wsData.push(header);

        Array.from(tableBody.rows).forEach(row => {
            const rowData = [
                row.cells[0].textContent.trim()
            ];

            yearIndices.forEach(index => {
                rowData.push(
                    row.cells[index]?.textContent.trim() || ''
                );
            });

            wsData.push(rowData);
        });

        // SHEET JS PART
        const ws = XLSX.utils.aoa_to_sheet(wsData);

        XLSX.utils.book_append_sheet(
            wb,
            ws,
            statements[type].name
        );
    });

    XLSX.writeFile(wb, financialReportFilename());
}
