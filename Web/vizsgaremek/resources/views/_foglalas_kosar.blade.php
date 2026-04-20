{{-- Asztalfoglalás modal --}}
<div class="foglalas-fedolap" id="foglalasFedolap" onclick="foglalas_bezar()"></div>
<div class="foglalas-modal" id="foglalasModal">
    <div class="foglalas-modal-fejlec">
        <h3>&#x1F4C5; Asztalfoglalás</h3>
        <button class="foglalas-x-gomb" onclick="foglalas_bezar()">&#x2715;</button>
    </div>
    <div class="foglalas-tartalom">
        @auth
        {{-- Bejelentkezett: foglalási form --}}
        <div id="foglalasForm">
            <div class="foglalas-mezo-csoport">
                <label class="foglalas-label">&#x1F465; Hány főre szeretne foglalni?</label>
                <div class="foszam-valaszto">
                    <button class="foszam-btn" type="button" onclick="foszamChange(-1)">&#x2212;</button>
                    <span class="foszam-ertek" id="foszamErtek">2</span>
                    <button class="foszam-btn" type="button" onclick="foszamChange(1)">+</button>
                    <span style="font-size:14px;color:#777;">(1–20 fő)</span>
                </div>
                <span class="foglalas-hiba" id="foszamHiba"></span>
            </div>

            <div class="foglalas-mezo-csoport">
                <label class="foglalas-label" for="foglalasDatum">&#x1F4C6; Melyik napra?</label>
                <input
                    type="date"
                    id="foglalasDatum"
                    class="foglalas-input"
                    onchange="idopontGridRendel()"
                >
                <span class="foglalas-hiba" id="datumHiba"></span>
            </div>

            <div class="foglalas-mezo-csoport" id="idopontMezo" style="display:none;">
                <div class="idopont-cimlap">&#x23F0; Válasszon időpontot</div>
                <div class="idopont-grid" id="idopontGrid"></div>
                <span class="foglalas-hiba" id="idopontHiba"></span>
            </div>

            <div class="foglalas-mezo-csoport">
                <label class="foglalas-label" for="foglalasMegjegyzes">&#x1F4DD; Megjegyzés <span style="font-weight:normal;color:#999;">(opcionális)</span></label>
                <input
                    type="text"
                    id="foglalasMegjegyzes"
                    class="foglalas-input"
                    placeholder="pl. ablak melletti asztal, születésnap…"
                    maxlength="255"
                >
            </div>

            <div class="foglalas-gomb-sor">
                <button class="foglalas-visszagomb" onclick="foglalas_bezar()">Mégsem</button>
                <button class="foglalas-leadgomb" id="foglalasLeadGomb" onclick="foglalastBekuld()">Foglalás megerősítése</button>
            </div>
        </div>
        @else
        {{-- Nem bejelentkezett --}}
        <div class="foglalas-bejelentkezes-uzenet">
            <span class="fi-lock">&#x1F512;</span>
            <p>Az asztalfoglaláshoz kérlek <strong>jelentkezz be</strong>!</p>
            <a href="/bejelentkezes" class="foglalas-bejelentkezes-gomb">Bejelentkezés</a>
        </div>
        @endauth
    </div>
</div>

{{-- Sikeres foglalás modal --}}
<div class="foglalas-fedolap" id="foglalas_sikerFedolap"></div>
<div class="foglalas-modal foglalas-siker-modal" id="foglalas_sikerModal">
    <div class="siker-tartalom">
        <div class="foglalas-siker-ikon">&#x2705;</div>
        <h2>Foglalás rögzítve!</h2>
        <p id="foglalas_sikerUzenet"></p>
        <button class="foglalas-leadgomb" onclick="foglalas_sikerBezar()">Rendben</button>
    </div>
</div>

{{-- Hiba modal --}}
<div class="foglalas-fedolap" id="hiba_Fedolap"></div>
<div class="foglalas-modal foglalas-siker-modal" id="hibaModal">
    <div class="siker-tartalom">
        <div class="foglalas-siker-ikon" style="font-size: 56px; color: #d32f2f;">&#x26A0;</div>
        <h2 style="color: #d32f2f;">Hiba</h2>
        <p id="hiba_uzenetMezo"></p>
        <button class="foglalas-leadgomb" style="background-color: #d32f2f;" onclick="hiba_bezar()">Rendben</button>
    </div>
</div>
