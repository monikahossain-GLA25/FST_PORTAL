
function financialReportFilename() {
    const today = new Date();

    const pad = value => String(value).padStart(2, '0');

    const date =
        today.getFullYear() + '-' +
        pad(today.getMonth() + 1) + '-' +
        pad(today.getDate());

    const company =
        (document.getElementById('exportButton')?.dataset.company || '')
            .trim()
            .replace(/[<>:"/\\|?*\x00-\x1F]/g, '_')
            .replace(/\s+/g, '_')
            .slice(0, 100)
            .replace(/[. ]+$/, '');

    return (company ? company + '_' : '') +
        'Financial_Reports_' + date + '.xlsx';
}
