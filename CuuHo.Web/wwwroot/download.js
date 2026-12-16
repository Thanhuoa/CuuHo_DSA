window.cuuhoDownload = (name, bytes) => {
    const a = document.createElement('a');
    const blob = new Blob([bytes], {type: name.endsWith('.json') ? 'application/json' : 'application/zip'});
    const url = URL.createObjectURL(blob);
    a.href = url; a.download = name; document.body.appendChild(a); a.click(); a.remove();
    setTimeout(() => URL.revokeObjectURL(url), 30000);
};
