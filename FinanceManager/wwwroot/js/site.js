// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

document.addEventListener('DOMContentLoaded', () => {
    const navbar = document.querySelector('.app-navbar');
    const animatedElements = document.querySelectorAll('.card, .metric-card, .hero-card');
    const navLinks = document.querySelectorAll('.app-navbar .nav-link[href]');
    const currentPath = window.location.pathname.toLowerCase();

    const setNavbarState = () => {
        navbar?.classList.toggle('navbar-scrolled', window.scrollY > 10);
    };

    setNavbarState();
    window.addEventListener('scroll', setNavbarState, { passive: true });

    navLinks.forEach(link => {
        const href = link.getAttribute('href')?.toLowerCase();
        if (href && href !== '/' && currentPath.startsWith(href)) {
            link.classList.add('active');
        }

        if (href === '/' && currentPath === '/') {
            link.classList.add('active');
        }
    });

    animatedElements.forEach((element, index) => {
        element.classList.add('reveal-on-scroll');
        element.style.setProperty('--reveal-delay', `${Math.min(index * 65, 520)}ms`);
    });

    const observer = new IntersectionObserver(entries => {
        entries.forEach(entry => {
            if (entry.isIntersecting) {
                entry.target.classList.add('is-visible');
                observer.unobserve(entry.target);
            }
        });
    }, { threshold: 0.12 });

    animatedElements.forEach(element => observer.observe(element));

    document.querySelectorAll('.metric-card, .hero-card').forEach(card => {
        card.classList.add('tilt-card');

        card.addEventListener('pointermove', event => {
            const rect = card.getBoundingClientRect();
            const x = (event.clientX - rect.left) / rect.width - 0.5;
            const y = (event.clientY - rect.top) / rect.height - 0.5;
            card.style.setProperty('--tilt-x', `${(-y * 5).toFixed(2)}deg`);
            card.style.setProperty('--tilt-y', `${(x * 6).toFixed(2)}deg`);
        });

        card.addEventListener('pointerleave', () => {
            card.style.setProperty('--tilt-x', '0deg');
            card.style.setProperty('--tilt-y', '0deg');
        });
    });

    document.querySelectorAll('.btn').forEach(button => {
        button.addEventListener('pointerdown', () => button.style.transform = 'translateY(0) scale(.98)');
        button.addEventListener('pointerup', () => button.style.transform = '');
        button.addEventListener('pointerleave', () => button.style.transform = '');
    });
});
