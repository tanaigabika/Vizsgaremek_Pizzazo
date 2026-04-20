let _foszam = 2;
let _kivalasztottIdopont = null;

function foglalas_megnyit() {
    _kivalasztottIdopont = null;
    _foszam = 2;
    document.getElementById('foszamErtek').textContent = _foszam;
    document.getElementById('foszamHiba').textContent = '';
    document.getElementById('datumHiba').textContent = '';
    document.getElementById('idopontHiba').textContent = '';
    const datumInput = document.getElementById('foglalasDatum');
    if (datumInput) {
        const ma = new Date();
        const holnap = new Date(ma);
        holnap.setDate(ma.getDate() + 1);
        datumInput.min = ma.toISOString().split('T')[0];
        datumInput.value = '';
    }
    document.getElementById('idopontMezo').style.display = 'none';
    document.getElementById('idopontGrid').innerHTML = '';
    document.getElementById('foglalasFedolap').classList.add('aktiv');
    document.getElementById('foglalasModal').classList.add('aktiv');
}

function foglalas_bezar() {
    document.getElementById('foglalasFedolap').classList.remove('aktiv');
    document.getElementById('foglalasModal').classList.remove('aktiv');
}

function foglalas_sikerBezar() {
    document.getElementById('foglalas_sikerFedolap').classList.remove('aktiv');
    document.getElementById('foglalas_sikerModal').classList.remove('aktiv');
}

function hiba_bezar() {
    document.getElementById('hiba_Fedolap').classList.remove('aktiv');
    document.getElementById('hibaModal').classList.remove('aktiv');
}

function foszamChange(delta) {
    _foszam = Math.max(1, Math.min(20, _foszam + delta));
    document.getElementById('foszamErtek').textContent = _foszam;
}

function idopontGridRendel() {
    const datumInput = document.getElementById('foglalasDatum');
    const datum = datumInput ? datumInput.value : '';
    _kivalasztottIdopont = null;
    document.getElementById('idopontHiba').textContent = '';

    if (!datum) {
        document.getElementById('idopontMezo').style.display = 'none';
        return;
    }

    const d = new Date(datum + 'T00:00:00');
    const ma = new Date();
    ma.setHours(0, 0, 0, 0);
    
    // Ha a kiválasztott dátum a múltban van
    if (d < ma) {
        const grid = document.getElementById('idopontGrid');
        grid.innerHTML = '<span class="idopont-ures">Ezen a napon nincs foglalható időpont.</span>';
        document.getElementById('idopontMezo').style.display = 'flex';
        return;
    }

    const napIndex = d.getDay(); // 0=V, 1=H, 2=K, 3=Sze, 4=Cs, 5=P, 6=Szo

    let nyitasTol, nyitasIg;
    if (napIndex === 1 || napIndex === 2) { // H, K
        nyitasTol = 9 * 60; nyitasIg = 21 * 60;
    } else if (napIndex >= 3 && napIndex <= 5) { // Sze, Cs, P
        nyitasTol = 11 * 60; nyitasIg = 22 * 60;
    } else { // Szo, V
        nyitasTol = 12 * 60; nyitasIg = 24 * 60;
    }

    // Ha ma van a kiválasztott dátum, csak jövőbeli időpontok (minimum 2 óra múlva)
    let minIdopont = nyitasTol;
    if (d.toDateString() === ma.toDateString()) {
        const most = new Date();
        const jelenlegiPerc = most.getHours() * 60 + most.getMinutes();
        minIdopont = Math.max(nyitasTol, jelenlegiPerc + 120); // Minimum 2 óra múlva
    }

    const slots = [];
    for (let t = minIdopont; t < nyitasIg; t += 60) {
        const h = Math.floor(t / 60) % 24;
        slots.push(String(h).padStart(2,'0') + ':00');
    }

    const grid = document.getElementById('idopontGrid');
    if (slots.length === 0) {
        grid.innerHTML = '<span class="idopont-ures">Ezen a napon nincs foglalható időpont.</span>';
    } else {
        grid.innerHTML = slots.map(s =>
            `<button type="button" class="idopont-slot" onclick="idopontKivalaszt(this,'${s}')">${s}</button>`
        ).join('');
    }
    document.getElementById('idopontMezo').style.display = 'flex';
}

function idopontKivalaszt(btn, idopont) {
    document.querySelectorAll('#idopontGrid .idopont-slot').forEach(b => b.classList.remove('kivalasztott'));
    btn.classList.add('kivalasztott');
    _kivalasztottIdopont = idopont;
    document.getElementById('idopontHiba').textContent = '';
}

function foglalastBekuld() {
    let ervenyes = true;
    const datum = document.getElementById('foglalasDatum') ? document.getElementById('foglalasDatum').value : '';
    document.getElementById('foszamHiba').textContent = '';
    document.getElementById('datumHiba').textContent = '';
    document.getElementById('idopontHiba').textContent = '';

    if (_foszam < 1 || _foszam > 20) {
        document.getElementById('foszamHiba').textContent = 'Érvénytelen főszám!';
        ervenyes = false;
    }
    if (!datum) {
        document.getElementById('datumHiba').textContent = 'Kérjük válasszon dátumot!';
        ervenyes = false;
    }
    if (!_kivalasztottIdopont) {
        document.getElementById('idopontHiba').textContent = 'Kérjük válasszon időpontot!';
        ervenyes = false;
    }
    if (!ervenyes) return;

    const gomb = document.getElementById('foglalasLeadGomb');
    gomb.disabled = true;
    gomb.textContent = 'Feldolgozás...';

    const csrf = document.querySelector('meta[name="csrf-token"]');
    const megjegyzes = document.getElementById('foglalasMegjegyzes') ? document.getElementById('foglalasMegjegyzes').value.trim() : '';

    fetch('/foglalas/lead', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json',
            'X-CSRF-TOKEN': csrf ? csrf.content : ''
        },
        body: JSON.stringify({
            datum: datum,
            idopont: _kivalasztottIdopont,
            foszam: _foszam,
            megjegyzes: megjegyzes
        })
    })
    .then(r => r.json())
    .then(data => {
        gomb.disabled = false;
        gomb.textContent = 'Foglalás megerősítése';
        if (data.success) {
            foglalas_bezar();
            const napok = ['vasárnap', 'hétfőn', 'kedden', 'szerdán', 'csütörtökön', 'pénteken', 'szombaton'];
            const d = new Date(datum + 'T12:00:00');
            const datumStr = datum.split('-').reverse().join('.');
            document.getElementById('foglalas_sikerUzenet').innerHTML =
                `<b>Dátum:</b> ${datumStr}<br><b>Időpont:</b> ${_kivalasztottIdopont}<br><b>Személyek száma:</b> ${_foszam} fő${megjegyzes ? '<br><b>Megjegyzés:</b> ' + megjegyzes : ''}<br><br>Köszönjük a foglalást! Hamarosan visszaigazoljuk.`;
            document.getElementById('foglalas_sikerFedolap').classList.add('aktiv');
            document.getElementById('foglalas_sikerModal').classList.add('aktiv');
        } else {
            document.getElementById('hiba_uzenetMezo').innerHTML = data.error || 'Hiba történt a foglalás során.';
            document.getElementById('hiba_Fedolap').classList.add('aktiv');
            document.getElementById('hibaModal').classList.add('aktiv');
        }
    })
    .catch(() => {
        gomb.disabled = false;
        gomb.textContent = 'Foglalás megerősítése';
        alert('Hálózati hiba. Kérjük próbáld újra!');
    });
}
