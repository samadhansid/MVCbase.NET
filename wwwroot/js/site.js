/* ==========================================================================
   MVCbase.NET — Site JavaScript
   Mirrors PHP's public/assets/js/script.js
   ========================================================================== */

// Service Worker Registration (PWA support)
if ('serviceWorker' in navigator) {
    navigator.serviceWorker.register('/sw.js').catch(() => { });
}

// Auto-dismiss notifications after 5 seconds
document.addEventListener('DOMContentLoaded', () => {
    const alerts = document.querySelectorAll('.alert');
    alerts.forEach((alert, index) => {
        setTimeout(() => {
            alert.style.transition = 'opacity 0.4s ease, transform 0.4s ease';
            alert.style.opacity = '0';
            alert.style.transform = 'translateY(-8px)';
            setTimeout(() => alert.remove(), 400);
        }, 4000 + (index * 500));
    });
});
