@extends('layout')

@section('content')
    {{-- ÉTLAP --}}
        <h1 class="h2etlap">Étlap</h1>
        <h2 class="kategoria-cim">Akciós</h2>

        @foreach($termekek->where('pizza_id', '<=', 3) as $termek)
        <div class="akcios-row">
            <img src="{{ asset('img/pizzak' . $termek->pizza_id . '.jpg') }}"  class="pizzasor_kep">
            <section class="szoveg">
                <h2>{{ $termek->pizza_neve }} - {{ $termek->ara_32cm }}Ft</h2>
                <p>{{ substr($termek->leiras, 0, 110) }}...</p>
                <div class="popupkatt">
                    <button onclick="showDialog('dialog-{{ $termek->pizza_id }}')"><img src="{{ asset('img/play.png') }}" class="nyil"></button>
                </div>
            </section>
        </div>

        <dialog class="popupbelso" id="dialog-{{ $termek->pizza_id }}"> {{--Popup--}}
            <div class="jobbp">
                <div class="pizza-header">
                    <h2>{{ $termek->pizza_neve }} - <span class="current-price-{{ $termek->pizza_id }}">{{ $termek->ara_32cm }}</span>Ft</h2>
                    <button class="bezar-gomb" onclick="closeDialog('dialog-{{ $termek->pizza_id }}')" ><img src="{{ asset('img/x.png') }}" class="bezar"></button>
                </div>
                <hr>
                <img src="{{ asset('img/pizzak' . $termek->pizza_id . '.jpg') }}" class="popic">
                <p>{{ $termek->leiras }}</p>
            </div>
            <div class="meret-gomb">
                <h2>Válaszd ki a méretet:</h2>
                @foreach($termek->meretek_ara as $meret => $ar)
                    <button class="meretek" onclick="meretKivalaszt('{{ $termek->pizza_id }}', {{ json_encode($termek->pizza_neve) }}, {{ (int)$ar }}, {{ json_encode(str_replace(' ', '', $meret)) }}, event)">{{ str_replace(' ', '', $meret) }}</button>
                @endforeach
            </div>
            <div class="kosarba-szekcion" id="kosarba-szekcion-{{ $termek->pizza_id }}" style="display:none;">
                <button class="kosarba-pizza-gomb" onclick="extrasMegnyit('{{ $termek->pizza_id }}')">&#x1F6D2; Kosárba</button>
            </div>
            <input type="hidden" class="meret-adat-{{ $termek->pizza_id }}" value="{{ json_encode($termek->meretek_ara) }}">
        </dialog>
        @endforeach

        <h2 class="kategoria-cim">Pizzák</h2>

        @foreach($termekek->where('pizza_id', '>', 3)->where('pizza_id', '<', 37) as $termek)
        <div class="pizza-row">
            <img src="{{ asset('img/pizzak' . $termek->pizza_id . '.jpg') }}"  class="pizzasor_kep">
            <section class="szoveg">
                <h2>{{ $termek->pizza_neve }} - {{ $termek->ara_32cm }}Ft</h2>
                <p>{{ substr($termek->leiras, 0, 80) }}...</p>
                <div class="popupkatt">
                    <button onclick="showDialog('dialog-{{ $termek->pizza_id }}')"><img src="{{ asset('img/play.png') }}" class="nyil"></button>
                </div>
            </section>
        </div>

        <dialog class="popupbelso" id="dialog-{{ $termek->pizza_id }}">
            <div class="jobbp">
                <div class="pizza-header">
                    <h2>{{ $termek->pizza_neve }} - <span class="current-price-{{ $termek->pizza_id }}">{{ $termek->ara_32cm }}</span>Ft</h2>
                    <button class="bezar-gomb" onclick="closeDialog('dialog-{{ $termek->pizza_id }}')" ><img src="{{ asset('img/x.png') }}" class="bezar"></button>
                </div>
                <hr>
                <img src="{{ asset('img/pizzak' . $termek->pizza_id . '.jpg') }}" class="popic">
                <p>{{ $termek->leiras }}</p>
            </div>
            <div class="meret-gomb">
                @foreach($termek->meretek_ara as $meret => $ar)
                    <button class="meretek" onclick="meretKivalaszt('{{ $termek->pizza_id }}', {{ json_encode($termek->pizza_neve) }}, {{ (int)$ar }}, {{ json_encode(str_replace(' ', '', $meret)) }}, event)">{{ str_replace(' ', '', $meret) }}</button>
                @endforeach
            </div>            <div class="kosarba-szekcion" id="kosarba-szekcion-{{ $termek->pizza_id }}" style="display:none;">
                <button class="kosarba-pizza-gomb" onclick="extrasMegnyit('{{ $termek->pizza_id }}')">&#x1F6D2; Kosárba</button>
            </div>            <input type="hidden" class="meret-adat-{{ $termek->pizza_id }}" value="{{ json_encode($termek->meretek_ara) }}">
        </dialog>
        @endforeach

        <h2 class="kategoria-cim">Üdítők</h2>

        @foreach($uditok as $termek)
        <div class="pizza-row">
            <img src="{{ asset('img/uditok' . $termek->pizza_id . '.jpg') }}" class="pizzasor_kep">
            <section class="udito-szoveg">
                <h2>{{ $termek->pizza_neve }} – {{ $termek->ar }} Ft</h2>
                <p>{{ $termek->leiras }}</p>
                <button class="kosarba-gomb" onclick="termekKosarba('udito_{{ $termek->pizza_id }}', {{ json_encode($termek->pizza_neve) }}, {{ (int)$termek->ar }}, null, [], 'udito')">Kosárba</button>
            </section>
        </div>
        @endforeach

        <h2 class="kategoria-cim">Desszertek</h2>

        @foreach($desszertek as $termek)
        <div class="pizza-row">
            <img src="{{ asset('img/desszertek' . $termek->pizza_id . '.jpg') }}" class="pizzasor_kep">
            <section class="desszert-szoveg">
                <h2>{{ $termek->pizza_neve }} – {{ $termek->ar }} Ft</h2>
                <p>{{ $termek->leiras }}</p>
                <button class="kosarba-gomb" onclick="termekKosarba('desszert_{{ $termek->pizza_id }}', {{ json_encode($termek->pizza_neve) }}, {{ (int)$termek->ar }}, null, [], 'desszert')">Kosárba</button>
            </section>
        </div>
        @endforeach

@endsection

@section('nav_links')
    <a href="/"><button>Főoldal</button></a>
    <a href="/rolunk"><button>Rólunk</button></a>
    <a href="/gyik"><button>GYIK</button></a>
@endsection
@section('extra_js')
    <!-- Pizza-specifikus JavaScript -->
    <script>
    function showDialog(id) {
        document.getElementById(id).showModal();
    }

    function closeDialog(id) {
        document.getElementById(id).close();
    }

    let _pendingPizza = null;

    function meretKivalaszt(termekId, termekNev, ar, meret, event) {
        const buttons = event.target.parentElement.querySelectorAll('.meretek');
        buttons.forEach(btn => btn.classList.remove('selected'));
        event.target.classList.add('selected');
        document.querySelector('.current-price-' + termekId).textContent = ar;
        _pendingPizza = { termekId, termekNev, ar: parseInt(ar), meret };
        document.querySelectorAll('.kosarba-szekcion').forEach(s => s.style.display = 'none');
        const szekcion = document.getElementById('kosarba-szekcion-' + termekId);
        if (szekcion) szekcion.style.display = 'block';
    }

    function extrasMegnyit(termekId) {
        if (!isLoggedIn) {
            toastMutat('A rendeléshez kérlek <a href="/bejelentkezes">jelentkezz be</a>!', 'hiba');
            return;
        }
        document.getElementById('extrasPizzaNev').textContent =
            _pendingPizza ? (_pendingPizza.termekNev + ' · ' + _pendingPizza.meret) : '';
        document.querySelectorAll('.extra-checkbox').forEach(cb => cb.checked = false);

        // Kívánság pizza (id=12): kötelező ingyenes feltétek mód
        const isKivansag = _pendingPizza && String(_pendingPizza.termekId) === '12';
        const nemKerGomb = document.querySelector('.extras-nem-ker-gomb');
        const kosarbaGomb = document.querySelector('.extras-kosarba-gomb');
        const kivansagInfo = document.getElementById('kivansagExtrasInfo');
        const kivansagHiba = document.getElementById('kivansagExtrasHiba');

        if (isKivansag) {
            nemKerGomb.style.display = 'none';
            kivansagInfo.style.display = 'block';
            kosarbaGomb.disabled = true;
        } else {
            nemKerGomb.style.display = '';
            kivansagInfo.style.display = 'none';
            kosarbaGomb.disabled = false;
        }
        if (kivansagHiba) kivansagHiba.textContent = '';

        // Ár címkék visszaállítása
        document.querySelectorAll('.extra-checkbox[data-ar="150"]').forEach(cb => {
            cb.closest('.extra-item').querySelector('.extra-ar').textContent = '+150 Ft';
        });
        document.querySelectorAll('.extra-checkbox[data-ar="500"]').forEach(cb => {
            cb.closest('.extra-item').querySelector('.extra-ar').textContent = '+500 Ft';
        });

        extrasFrissitAr();
        document.getElementById('extrasModal').showModal();
    }

    function extrasBezar() {
        document.getElementById('extrasModal').close();
    }

    function extrasFrissitAr() {
        if (!_pendingPizza) return;

        const isKivansag = String(_pendingPizza.termekId) === '12';
        const FREE_150 = isKivansag ? 2 : 0;
        const FREE_500 = isKivansag ? 1 : 0;

        const checked150 = document.querySelectorAll('.extra-checkbox[data-ar="150"]:checked');
        const checked500 = document.querySelectorAll('.extra-checkbox[data-ar="500"]:checked');

        // Ár: ingyenes keretbe eső feltétek nem számítanak
        const paid150 = Math.max(0, checked150.length - FREE_150) * 150;
        const paid500 = Math.max(0, checked500.length - FREE_500) * 500;
        const extraOsszeg = isKivansag ? (paid150 + paid500) : 0;

        if (!isKivansag) {
            let sum = 0;
            document.querySelectorAll('.extra-checkbox:checked').forEach(cb => {
                sum += parseInt(cb.dataset.ar);
            });
            document.getElementById('extrasOsszeg').textContent =
                (_pendingPizza.ar + sum).toLocaleString('hu-HU');
        } else {
            document.getElementById('extrasOsszeg').textContent =
                (_pendingPizza.ar + extraOsszeg).toLocaleString('hu-HU');

            // Ár címkék frissítése
            document.querySelectorAll('.extra-checkbox[data-ar="150"]').forEach(cb => {
                const arSpan = cb.closest('.extra-item').querySelector('.extra-ar');
                if (cb.checked) {
                    const idx = Array.from(checked150).indexOf(cb);
                    arSpan.textContent = idx < FREE_150 ? 'Ingyenes' : '+150 Ft';
                } else {
                    arSpan.textContent = checked150.length < FREE_150 ? 'Ingyenes' : '+150 Ft';
                }
            });
            document.querySelectorAll('.extra-checkbox[data-ar="500"]').forEach(cb => {
                const arSpan = cb.closest('.extra-item').querySelector('.extra-ar');
                if (cb.checked) {
                    const idx = Array.from(checked500).indexOf(cb);
                    arSpan.textContent = idx < FREE_500 ? 'Ingyenes' : '+500 Ft';
                } else {
                    arSpan.textContent = checked500.length < FREE_500 ? 'Ingyenes' : '+500 Ft';
                }
            });

            // Számláló és validáció
            const info = document.getElementById('kivansagExtrasInfo');
            info.innerHTML = 'Alap feltét: <b>' + checked150.length + '/2</b> · Prémium feltét: <b>' + checked500.length + '/1</b>';
            const hibaDiv = document.getElementById('kivansagExtrasHiba');
            const kosarbaGomb = document.querySelector('.extras-kosarba-gomb');
            if (checked150.length < FREE_150 || checked500.length < FREE_500) {
                kosarbaGomb.disabled = true;
                const h = [];
                if (checked150.length < FREE_150) h.push((FREE_150 - checked150.length) + ' alap feltét');
                if (checked500.length < FREE_500) h.push((FREE_500 - checked500.length) + ' prémium feltét');
                hibaDiv.textContent = 'Válassz még ' + h.join(' és ') + '!';
            } else {
                kosarbaGomb.disabled = false;
                hibaDiv.textContent = '';
            }
        }
    }

    function extrasKosarba() {
        if (!_pendingPizza) return;

        const isKivansag = String(_pendingPizza.termekId) === '12';
        const FREE_150 = isKivansag ? 2 : 0;
        const FREE_500 = isKivansag ? 1 : 0;

        if (isKivansag) {
            const c150 = document.querySelectorAll('.extra-checkbox[data-ar="150"]:checked');
            const c500 = document.querySelectorAll('.extra-checkbox[data-ar="500"]:checked');
            if (c150.length < FREE_150 || c500.length < FREE_500) return;
        }

        const kivalasztott = [];
        let free150left = FREE_150;
        let free500left = FREE_500;
        document.querySelectorAll('.extra-checkbox:checked').forEach(cb => {
            const ar = parseInt(cb.dataset.ar);
            let finalAr = ar;
            if (ar === 150 && free150left > 0) { finalAr = 0; free150left--; }
            else if (ar === 500 && free500left > 0) { finalAr = 0; free500left--; }
            kivalasztott.push({ id: cb.value, nev: cb.dataset.nev, ar: finalAr });
        });
        _extrasKosarbaVegrehajt(kivalasztott);
    }

    function extrasNemKer() {
        if (!_pendingPizza) return;
        _extrasKosarbaVegrehajt([]);
    }

    function _extrasKosarbaVegrehajt(kivalasztott) {
        const p = _pendingPizza;
        const extraAr = kivalasztott.reduce((s, e) => s + e.ar, 0);
        const kulcsExtraResz = kivalasztott.length > 0
            ? '_' + kivalasztott.map(e => e.id).sort().join('_') : '';
        const kulcs = 'pizza_' + p.termekId + '_' + p.meret.replace(/\s/g, '') + kulcsExtraResz;
        const extrasArray = kivalasztott.map(e => e.nev);
        extrasBezar();
        closeDialog('dialog-' + p.termekId);
        termekKosarba(kulcs, p.termekNev, p.ar + extraAr, p.meret, extrasArray, 'pizza');
    }
    </script>

    <!-- Extrák modal -->
    <dialog class="extras-modal" id="extrasModal">
        <div class="extras-fejlec">
            <h3>&#x1F355; Extra feltétek</h3>
            <button class="extras-x-gomb" onclick="extrasBezar()">&#x2715;</button>
        </div>
        <div class="extras-tartalom">
            <div class="extras-pizza-nev" id="extrasPizzaNev"></div>

            <div class="extras-csoport">
                <div class="extras-csoport-cim">+150 Ft / feltét</div>
                <label class="extra-item">
                    <input type="checkbox" class="extra-checkbox" value="kukorica" data-ar="150" data-nev="Kukorica" onchange="extrasFrissitAr()">
                    <span>Kukorica</span><span class="extra-ar">+150 Ft</span>
                </label>
                <label class="extra-item">
                    <input type="checkbox" class="extra-checkbox" value="sajt" data-ar="150" data-nev="Sajt" onchange="extrasFrissitAr()">
                    <span>Sajt</span><span class="extra-ar">+150 Ft</span>
                </label>
                <label class="extra-item">
                    <input type="checkbox" class="extra-checkbox" value="gomba" data-ar="150" data-nev="Gomba" onchange="extrasFrissitAr()">
                    <span>Gomba</span><span class="extra-ar">+150 Ft</span>
                </label>
                <label class="extra-item">
                    <input type="checkbox" class="extra-checkbox" value="jalapeno" data-ar="150" data-nev="Jalapéño" onchange="extrasFrissitAr()">
                    <span>Jalapéño &#x1F336;&#xFE0F;</span><span class="extra-ar">+150 Ft</span>
                </label>
                <label class="extra-item">
                    <input type="checkbox" class="extra-checkbox" value="olivabogyó" data-ar="150" data-nev="Olívabogyó" onchange="extrasFrissitAr()">
                    <span>Olívabogyó</span><span class="extra-ar">+150 Ft</span>
                </label>
                <label class="extra-item">
                    <input type="checkbox" class="extra-checkbox" value="paradicsom" data-ar="150" data-nev="Paradicsom" onchange="extrasFrissitAr()">
                    <span>Paradicsom</span><span class="extra-ar">+150 Ft</span>
                </label>
            </div>

            <div class="extras-csoport">
                <div class="extras-csoport-cim">+500 Ft / feltét</div>
                <label class="extra-item">
                    <input type="checkbox" class="extra-checkbox" value="csirke" data-ar="500" data-nev="Csirke" onchange="extrasFrissitAr()">
                    <span>Csirke &#x1F357;</span><span class="extra-ar">+500 Ft</span>
                </label>
                <label class="extra-item">
                    <input type="checkbox" class="extra-checkbox" value="sonka" data-ar="500" data-nev="Sonka" onchange="extrasFrissitAr()">
                    <span>Sonka</span><span class="extra-ar">+500 Ft</span>
                </label>
                <label class="extra-item">
                    <input type="checkbox" class="extra-checkbox" value="pepperoni" data-ar="500" data-nev="Pepperoni" onchange="extrasFrissitAr()">
                    <span>Pepperoni</span><span class="extra-ar">+500 Ft</span>
                </label>
                <label class="extra-item">
                    <input type="checkbox" class="extra-checkbox" value="bacon" data-ar="500" data-nev="Bacon" onchange="extrasFrissitAr()">
                    <span>Bacon &#x1F953;</span><span class="extra-ar">+500 Ft</span>
                </label>
            </div>

            <div class="kivansag-extras-info" id="kivansagExtrasInfo" style="display:none;"></div>
            <div class="kivansag-extras-hiba" id="kivansagExtrasHiba"></div>

            <div class="extras-osszeg-sor">
                <span>Végösszeg:</span>
                <b><span id="extrasOsszeg">0</span> Ft</b>
            </div>

            <div class="extras-gomb-sor">
                <button class="extras-nem-ker-gomb" onclick="extrasNemKer()">Nem kérek extrát</button>
                <button class="extras-kosarba-gomb" onclick="extrasKosarba()">&#x1F6D2; Kosárba</button>
            </div>
        </div>
    </dialog>
@endsection
