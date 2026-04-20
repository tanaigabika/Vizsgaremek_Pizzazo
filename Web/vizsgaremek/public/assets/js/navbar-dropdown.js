function toggleProfilDropdown(event) {
    event.stopPropagation();
    const dropdown = document.getElementById('profilDropdownMenu');
    if (dropdown) {
        dropdown.classList.toggle('aktiv');
    }
}

document.addEventListener('click', function(event) {
    const dropdown = document.getElementById('profilDropdownMenu');
    const btn = document.querySelector('.profil-avatar-btn');
    
    if (dropdown && !dropdown.contains(event.target) && !btn?.contains(event.target)) {
        dropdown.classList.remove('aktiv');
    }
});

