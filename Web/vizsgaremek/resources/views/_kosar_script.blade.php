{{-- Kosár JavaScript (globális, összes oldalon) --}}
@auth
<script>
    const isLoggedIn = {{ auth()->check() ? 'true' : 'false' }};

    function kosarMegnyit() {
        document.getElementById('kosarPanel').classList.add('aktiv');
        document.getElementById('kosarFedolap').classList.add('aktiv');
        if (isLoggedIn) kosarFrissit();
    }

    function kosarBezar() {
        document.getElementById('kosarPanel').classList.remove('aktiv');
        document.getElementById('kosarFedolap').classList.remove('aktiv');
    }

    function termekKosarba(kulcs, nev, ar, meret, extras, tipus) {
        if (!isLoggedIn) {
            toastMutat('A rendeléshez kérlek <a href="/bejelentkezes">jelentkezz be</a>!', 'hiba');
            return;
        }
        console.log('termekKosarba hívás:', { kulcs, nev, ar, meret, extras, tipus });
        
        fetch('/kosar/hozzaad', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
                'X-CSRF-TOKEN': document.querySelector('meta[name="csrf-token"]').content
            },
            body: JSON.stringify({ kulcs, nev, ar: parseInt(ar), meret: meret || null, extras: extras || [], tipus })
        })
        .then(r => {
            console.log('Válasz státusz:', r.status);
            return r.json();
        })
        .then(data => {
            console.log('Válasz adatok:', data);
            if (data.success) {
                kosarBadgeFrissit(data.count);
                renderKosar(data.cart, data.total);
                toastMutat('Kosárba került!', 'siker');
            } else {
                console.error('Hiba a hozzáadásnál:', data);
                toastMutat('Hiba a hozzáadásnál!', 'hiba');
            }
        })
        .catch(err => {
            console.error('Fetch hiba:', err);
            toastMutat('Hálózati hiba!', 'hiba');
        });
    }

    function kosarFrissit() {
        fetch('/kosar/adatok')
            .then(r => r.json())
            .then(data => {
                kosarBadgeFrissit(data.count);
                renderKosar(data.cart, data.total);
            });
    }

    function kosarBadgeFrissit(count) {
        document.querySelectorAll('.kosar-badge').forEach(b => {
            if (count > 0) {
                b.textContent = count;
                b.style.display = 'flex';
            } else {
                b.style.display = 'none';
            }
        });
    }

    function esc(str) {
        const div = document.createElement('div');
        div.appendChild(document.createTextNode(String(str || '')));
        return div.innerHTML;
    }

    function renderKosar(cart, total) {
        const tartalom = document.getElementById('kosarTartalom');
        const lab = document.getElementById('kosarLab');
        if (!cart || cart.length === 0) {
            tartalom.innerHTML = '<div class="kosar-ures-uzenet"><p>A kosár üres.</p></div>';
            lab.style.display = 'none';
            return;
        }
        lab.style.display = 'block';
        let html = '';
        cart.forEach(item => {
            const tetelAr = item.ar * item.mennyiseg;
            const meretDisplay = item.meret || '';
            const extrasDisplay = item.extras && item.extras.length > 0 ? ' + ' + item.extras.join(', ') : '';
            const meretFullDisplay = meretDisplay + extrasDisplay;
            const extrasJSON = JSON.stringify(item.extras || []).replace(/"/g, '&quot;');
            html += `<div class="kosar-tetel"
                data-kulcs="${esc(item.kulcs)}"
                data-nev="${esc(item.nev)}"
                data-ar="${item.ar}"
                data-meret="${esc(item.meret || '')}"
                data-extras='${extrasJSON}'
                data-tipus="${esc(item.tipus)}">
                <div class="kosar-tetel-info">
                    <div class="kosar-tetel-nev">${esc(item.nev)}</div>
                    ${meretFullDisplay ? `<div class="kosar-tetel-meret">${esc(meretFullDisplay)}</div>` : ''}
                </div>
                <div class="kosar-mennyiseg">
                    <button class="menny-gomb csokkent-gomb">&minus;</button>
                    <span class="menny-szam">${item.mennyiseg}</span>
                    <button class="menny-gomb novel-gomb">+</button>
                </div>
                <div class="kosar-tetel-ar">${tetelAr.toLocaleString('hu-HU')} Ft</div>
                <button class="kosar-torol-gomb torol-gomb">&times;</button>
            </div>`;
        });
        tartalom.innerHTML = html;
        document.getElementById('kosarOsszeg').textContent = total.toLocaleString('hu-HU');
    }

    function toastMutat(uzenet, tipus) {
        const toast = document.getElementById('kosarToast');
        toast.innerHTML = uzenet;
        toast.className = 'kosar-toast ' + tipus + ' lathato';
        clearTimeout(toast._timer);
        toast._timer = setTimeout(() => toast.classList.remove('lathato'), 3500);
    }

    function rendelesModalMegnyit() {
        const osszeg = document.getElementById('kosarOsszeg').textContent;
        document.getElementById('rendelesOsszegElonezet').innerHTML =
            `<div class="rendeles-osszeg-sor"><span>Rendelés összege:</span><span><b>${osszeg} Ft</b></span></div>`;
        document.getElementById('szallitasiCim').value = '';
        document.querySelectorAll('input[name="fizetes"]')[0].checked = true;
        document.getElementById('cimHiba').textContent = '';
        document.getElementById('fizetesHiba').textContent = '';

        // Előző szállítási címek lekérése
        fetch('/rendeles/previous-addresses')
            .then(r => r.json())
            .then(data => {
                const korabbaCimek = document.getElementById('korabbi-cimek');
                if (data.addresses && data.addresses.length > 0) {
                    let html = '<label style="font-size: 12px; color: #666; margin-bottom: 4px;">Korábban használt címek:</label>';
                    data.addresses.forEach(cim => {
                        html += `<button type="button" class="korabbi-cim-gomb" onclick="ezaCim('${esc(cim)}');" style="background: #f5f5f5; border: 1px solid #ddd; padding: 8px 10px; text-align: left; cursor: pointer; border-radius: 4px; font-size: 13px;">${esc(cim)}</button>`;
                    });
                    korabbaCimek.innerHTML = html;
                    korabbaCimek.style.display = 'flex';
                } else {
                    korabbaCimek.style.display = 'none';
                }
            });

        document.getElementById('rendelesFedolap').classList.add('aktiv');
        document.getElementById('rendelesModal').classList.add('aktiv');
        setTimeout(() => document.getElementById('szallitasiCim').focus(), 100);
    }

    function ezaCim(cim) {
        document.getElementById('szallitasiCim').value = cim;
        document.getElementById('szallitasiCim').focus();
    }

    function rendelesModalBezar() {
        document.getElementById('rendelesFedolap').classList.remove('aktiv');
        document.getElementById('rendelesModal').classList.remove('aktiv');
    }

    function sikerModalBezar() {
        document.getElementById('sikerFedolap').classList.remove('aktiv');
        document.getElementById('sikerModal').classList.remove('aktiv');
    }

    function rendelestBekuld() {
        const cim = document.getElementById('szallitasiCim').value.trim();
        const fizetes = document.querySelector('input[name="fizetes"]:checked');
        let ervenyes = true;

        document.getElementById('cimHiba').textContent = '';
        document.getElementById('fizetesHiba').textContent = '';

        if (!cim) {
            document.getElementById('cimHiba').textContent = 'A szállítási cím megadása kötelező!';
            document.getElementById('szallitasiCim').focus();
            ervenyes = false;
        }
        if (!fizetes) {
            document.getElementById('fizetesHiba').textContent = 'Kérjük válasszon fizetési módot!';
            ervenyes = false;
        }
        if (!ervenyes) return;

        const gomb = document.getElementById('rendelesLeadGomb');
        gomb.disabled = true;
        gomb.textContent = 'Feldolgozás...';

        fetch('/rendeles/lead', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
                'X-CSRF-TOKEN': document.querySelector('meta[name="csrf-token"]').content
            },
            body: JSON.stringify({
                szallitasi_cim: cim,
                fizetes_mod: fizetes.value
            })
        })
        .then(r => r.json())
        .then(data => {
            gomb.disabled = false;
            gomb.textContent = 'Rendelés megerősítése';
            if (data.success) {
                rendelesModalBezar();
                kosarBezar();
                kosarBadgeFrissit(0);
                renderKosar([], 0);
                const fizetesNev = fizetes.value === 'keszpenz' ? 'Készpénz' : 'Bankkártya';
                document.getElementById('sikerUzenet').innerHTML =
                    `<b>Cím:</b> ${esc(cim)}<br><b>Fizetési mód:</b> ${esc(fizetesNev)}<br><br>Köszönjük a rendelésed! Hamarosan felvesszük veled a kapcsolatot.`;
                document.getElementById('sikerFedolap').classList.add('aktiv');
                document.getElementById('sikerModal').classList.add('aktiv');
            } else {
                toastMutat(data.error || 'Hiba történt a rendelés leadásakor.', 'hiba');
            }
        })
        .catch(() => {
            gomb.disabled = false;
            gomb.textContent = 'Rendelés megerősítése';
            toastMutat('Hálózati hiba. Kérjük próbáld újra!', 'hiba');
        });
    }

    function kosarUrites() {
        if (!confirm('Biztosan kiüríted a kosarat?')) return;
        fetch('/kosar/ures', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json',
                'X-CSRF-TOKEN': document.querySelector('meta[name="csrf-token"]').content
            },
            body: JSON.stringify({})
        }).then(r => r.json()).then(data => {
            kosarBadgeFrissit(0);
            renderKosar([], 0);
        });
    }

    // DOMContentLoaded event listener: kosár tartalom interakció
    document.addEventListener('DOMContentLoaded', function () {
        const kosarTartalom = document.getElementById('kosarTartalom');
        if (kosarTartalom) {
            kosarTartalom.addEventListener('click', function (e) {
                const tetel = e.target.closest('.kosar-tetel');
                if (!tetel) return;
                const kulcs = tetel.dataset.kulcs;
                const csrf = document.querySelector('meta[name="csrf-token"]').content;
                
                // Azonosítsd a gomb típusát
                const btn = e.target.closest('button');
                if (!btn) return;

                console.log('Kosár gomb kattintva:', btn.className);

                if (btn.classList.contains('csokkent-gomb')) {
                    fetch('/kosar/csokkent', {
                        method: 'POST',
                        headers: { 'Content-Type': 'application/json', 'X-CSRF-TOKEN': csrf },
                        body: JSON.stringify({ kulcs })
                    }).then(r => r.json()).then(data => {
                        kosarBadgeFrissit(data.count);
                        renderKosar(data.cart, data.total);
                    });
                } else if (btn.classList.contains('novel-gomb')) {
                    console.log('+ gomb kattintva! Kulcs:', kulcs);
                    console.log('Adatok:', {
                        kulcs,
                        nev: tetel.dataset.nev,
                        ar: tetel.dataset.ar,
                        meret: tetel.dataset.meret,
                        extras: tetel.dataset.extras
                    });
                    termekKosarba(
                        kulcs,
                        tetel.dataset.nev,
                        parseInt(tetel.dataset.ar),
                        tetel.dataset.meret || null,
                        JSON.parse(tetel.dataset.extras || '[]'),
                        tetel.dataset.tipus
                    );
                } else if (btn.classList.contains('torol-gomb')) {
                    fetch('/kosar/torol', {
                        method: 'POST',
                        headers: { 'Content-Type': 'application/json', 'X-CSRF-TOKEN': csrf },
                        body: JSON.stringify({ kulcs })
                    }).then(r => r.json()).then(data => {
                        kosarBadgeFrissit(data.count);
                        renderKosar(data.cart, data.total);
                    });
                }
            });
        }

        if (isLoggedIn) kosarFrissit();
    });
</script>
@endauth
