// Hamburger menü működése
document.addEventListener('DOMContentLoaded', function() {
    const hamburgerBtn = document.getElementById('hamburgerBtn');
    const mobilMenu = document.getElementById('mobilMenu');

    if (hamburgerBtn && mobilMenu) {
        hamburgerBtn.addEventListener('click', function() {
            mobilMenu.classList.toggle('active');
        });

        document.querySelectorAll('.navkozep button, .mobil-menu button')
    .forEach(btn => {
        btn.addEventListener('click', function () {

            const text = this.textContent.trim();

            if (text === 'Főoldal') window.location.href = '/';
            if (text === 'Rólunk') window.location.href = '/rolunk';
            if (text === 'GYIK') window.location.href = '/gyik';
            if (text === 'Bejelentkezés') window.location.href = '/login';
            if (text === 'Regisztráció') window.location.href = '/regisztracio';

        });
    });
    }
});

