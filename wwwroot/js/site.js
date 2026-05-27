// Sidebar toggle
const toggle = document.getElementById('sidebarToggle');
const sidebar = document.getElementById('sidebar');
if (toggle && sidebar) {
    toggle.addEventListener('click', () => sidebar.classList.toggle('open'));
    document.addEventListener('click', e => {
        if (sidebar.classList.contains('open') && !sidebar.contains(e.target) && !toggle.contains(e.target))
            sidebar.classList.remove('open');
    });
}

// Auto-dismiss toasts
document.addEventListener('DOMContentLoaded', () => {
    const toast = document.querySelector('.alert-toast');
    if (toast) setTimeout(() => { toast.style.opacity = '0'; toast.style.transform = 'translateX(120px)'; toast.style.transition = 'all .4s'; setTimeout(() => toast.remove(), 400); }, 4000);
});

// File upload handler
function handleFileSelect(input, zoneId, previewId) {
    const zone = document.getElementById(zoneId);
    const preview = document.getElementById(previewId);
    const ph = document.getElementById('ph_' + zoneId.replace('zone_', ''));

    if (input.files && input.files[0]) {
        const file = input.files[0];
        const sizeInMB = (file.size / (1024 * 1024)).toFixed(2);
        if (file.size > 10 * 1024 * 1024) {
            alert(`File too large (${sizeInMB}MB). Maximum allowed is 10MB.`);
            input.value = '';
            return;
        }
        const nameEl = preview.querySelector('.file-name');
        const statusEl = preview.querySelector('.file-status');
        if (nameEl) nameEl.textContent = file.name;
        if (statusEl) statusEl.textContent = `${sizeInMB}MB — Ready to upload`;
        if (ph) ph.style.display = 'none';
        preview.style.display = 'flex';
        zone.classList.add('has-file');
    }
}

// Drag and drop
document.addEventListener('DOMContentLoaded', () => {
    document.querySelectorAll('.upload-zone').forEach(zone => {
        zone.addEventListener('dragover', e => { e.preventDefault(); zone.classList.add('drag-over'); });
        zone.addEventListener('dragleave', () => zone.classList.remove('drag-over'));
        zone.addEventListener('drop', e => {
            e.preventDefault();
            zone.classList.remove('drag-over');
            const input = zone.querySelector('input[type="file"]');
            if (input && e.dataTransfer.files.length) {
                input.files = e.dataTransfer.files;
                const zoneId = zone.id;
                const previewId = 'preview_' + zoneId.replace('zone_', '');
                handleFileSelect(input, zoneId, previewId);
            }
        });
    });

    // IFSC uppercase
    const ifsc = document.querySelector('input[name="IfscCode"]');
    if (ifsc) ifsc.addEventListener('input', function() { this.value = this.value.toUpperCase(); });
});
