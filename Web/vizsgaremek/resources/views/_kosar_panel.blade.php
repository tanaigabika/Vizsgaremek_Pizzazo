{{-- Kosár panel (összes oldalon megjelenik, ha bejelentkezett) --}}
@auth
    <!-- Kosár panel -->
    <div class="kosar-fedolap" id="kosarFedolap" onclick="kosarBezar()"></div>
    <div class="kosar-panel" id="kosarPanel">
        <div class="kosar-fejlec">
            <h3>&#x1F6D2; Kosár</h3>
            <button class="kosar-x-gomb" onclick="kosarBezar()">&#x2715;</button>
        </div>
        <div class="kosar-tartalom" id="kosarTartalom">
            <div class="kosar-ures-uzenet"><p>A kosár üres.</p></div>
        </div>
        <div class="kosar-lab" id="kosarLab" style="display:none;">
            <div class="kosar-osszeg-sor">
                <span>Összesen:</span>
                <span><span id="kosarOsszeg">0</span> Ft</span>
            </div>
            <button class="kosar-rendeles-gomb" onclick="rendelesModalMegnyit()">Rendelés leadása</button>
            <button class="kosar-ures-gomb" onclick="kosarUrites()">Kosár ürítése</button>
        </div>
    </div>

    <!-- Rendelés modal -->
    <div class="rendeles-fedolap" id="rendelesFedolap" onclick="rendelesModalBezar()"></div>
    <div class="rendeles-modal" id="rendelesModal">
        <div class="rendeles-modal-fejlec">
            <h3>&#x1F4E6; Rendelés leadása</h3>
            <button class="rendeles-x-gomb" onclick="rendelesModalBezar()">&#x2715;</button>
        </div>
        <div class="rendeles-modal-tartalom">
            <div class="rendeles-osszeg-elonezet" id="rendelesOsszegElonezet"></div>

            <div class="rendeles-mezo-csoport">
                <label class="rendeles-label" for="szallitasiCim">&#x1F4CD; Szállítási cím</label>
                <input
                    type="text"
                    id="szallitasiCim"
                    class="rendeles-input"
                    placeholder="Pl. 1062 Budapest, Váci út 1."
                    maxlength="255"
                    autocomplete="street-address"
                >
                <div id="korabbi-cimek" style="display: none; margin-top: 8px; gap: 6px; display: flex; flex-direction: column;"></div>
                <span class="rendeles-hiba" id="cimHiba"></span>
            </div>

            <div class="rendeles-mezo-csoport">
                <label class="rendeles-label">&#x1F4B3; Fizetési mód</label>
                <div class="fizetes-radio-csoport">
                    <label class="fizetes-radio-label">
                        <input type="radio" name="fizetes" value="keszpenz" checked>
                        <span class="fizetes-radio-szoveg">&#x1F4B5; Készpénz</span>
                    </label>
                    <label class="fizetes-radio-label">
                        <input type="radio" name="fizetes" value="bankkartya">
                        <span class="fizetes-radio-szoveg">&#x1F4B3; Bankkártya</span>
                    </label>
                </div>
                <span class="rendeles-hiba" id="fizetesHiba"></span>
            </div>

            <div class="rendeles-modal-gomb-sor">
                <button class="rendeles-visszagomb" onclick="rendelesModalBezar()">Vissza</button>
                <button class="rendeles-leadgomb" id="rendelesLeadGomb" onclick="rendelestBekuld()">Rendelés megerősítése</button>
            </div>
        </div>
    </div>

    <!-- Rendelés sikeres modal -->
    <div class="rendeles-fedolap" id="sikerFedolap"></div>
    <div class="rendeles-modal rendeles-siker-modal" id="sikerModal">
        <div class="siker-tartalom">
            <div class="siker-ikon">&#x2705;</div>
            <h2>Rendelés leadva!</h2>
            <p id="sikerUzenet"></p>
            <button class="rendeles-leadgomb" onclick="sikerModalBezar()">Rendben</button>
        </div>
    </div>

    <!-- Toast értesítő -->
    <div class="kosar-toast" id="kosarToast"></div>
@endauth
