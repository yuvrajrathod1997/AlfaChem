// Navbar shadow on scroll
const nav = document.querySelector('.site-nav');
window.addEventListener('scroll', () => {
    nav.classList.toggle('scrolled', window.scrollY > 10);
});

// Live filter for product tables
const filter = document.getElementById('tableFilter');
if (filter) {
    const rows = Array.from(document.querySelectorAll('#productTable tbody tr'));
    const count = document.getElementById('tableCount');
    filter.addEventListener('input', () => {
        const q = filter.value.trim().toLowerCase();
        let shown = 0;
        rows.forEach(r => {
            const hit = r.textContent.toLowerCase().includes(q);
            r.style.display = hit ? '' : 'none';
            if (hit) shown++;
        });
        count.textContent = shown + (shown === 1 ? ' product' : ' products');
    });
}

// Reveal on scroll (respects reduced motion)
if (!window.matchMedia('(prefers-reduced-motion: reduce)').matches) {
    const io = new IntersectionObserver((entries) => {
        entries.forEach(e => { if (e.isIntersecting) { e.target.classList.add('in'); io.unobserve(e.target); } });
    }, { threshold: 0.12 });
    document.querySelectorAll('.offer-card, .cat-card, .cat-row, .spec-tile, .dark-tile, .cert-item').forEach(el => {
        el.classList.add('reveal');
        io.observe(el);
    });
}
