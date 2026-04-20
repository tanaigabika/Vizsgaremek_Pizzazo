<style>
/* ============================================================
   ASZTALFOGLALÁS IKON
   ============================================================ */
.foglalas-ikon-container {
    position: relative;
    cursor: pointer;
    display: inline-flex;
    align-items: center;
    justify-content: center;
}
.foglalas-ikon-container svg {
    width: 32px;
    height: 32px;
    color: #2e2e2e;
    transition: color 0.2s;
}
.foglalas-ikon-container:hover svg {
    color: #993333;
}

/* ============================================================
   ASZTALFOGLALÁS MODAL
   ============================================================ */
.foglalas-fedolap {
    display: none;
    position: fixed;
    inset: 0;
    background: rgba(0,0,0,0.55);
    z-index: 1200;
}
.foglalas-fedolap.aktiv { display: block; }

.foglalas-modal {
    position: fixed;
    top: 50%;
    left: 50%;
    transform: translate(-50%, -50%) scale(0.94);
    width: 540px;
    max-width: calc(100vw - 24px);
    max-height: 90vh;
    overflow-y: auto;
    background: #fff;
    border-radius: 14px;
    z-index: 1201;
    box-shadow: 0 8px 40px rgba(0,0,0,0.22);
    opacity: 0;
    pointer-events: none;
    transition: opacity 0.22s ease, transform 0.22s ease;
}
.foglalas-modal.aktiv {
    opacity: 1;
    pointer-events: auto;
    transform: translate(-50%, -50%) scale(1);
}
.foglalas-modal-fejlec {
    display: flex;
    justify-content: space-between;
    align-items: center;
    padding: 18px 22px;
    background-color: #993333;
    color: white;
    position: sticky;
    top: 0;
    z-index: 1;
}
.foglalas-modal-fejlec h3 { margin: 0; font-size: 20px; }
.foglalas-x-gomb {
    background: none; border: none; color: white;
    font-size: 22px; cursor: pointer; padding: 0; line-height: 1;
}
.foglalas-x-gomb:hover { opacity: 0.75; }

.foglalas-tartalom { padding: 22px 24px; }

/* Nem bejelentkezett üzenet */
.foglalas-bejelentkezes-uzenet {
    text-align: center;
    padding: 30px 10px;
}
.foglalas-bejelentkezes-uzenet .fi-lock {
    font-size: 48px;
    display: block;
    margin-bottom: 14px;
}
.foglalas-bejelentkezes-uzenet p {
    font-size: 17px;
    color: #444;
    margin-bottom: 18px;
}
.foglalas-bejelentkezes-gomb {
    display: inline-block;
    padding: 11px 28px;
    background-color: #993333;
    color: white;
    text-decoration: none;
    border-radius: 8px;
    font-weight: bold;
    font-size: 15px;
}
.foglalas-bejelentkezes-gomb:hover { background-color: #7a2828; color: white; }

/* Mezők */
.foglalas-mezo-csoport {
    margin-bottom: 18px;
    display: flex;
    flex-direction: column;
    gap: 6px;
}
.foglalas-label {
    font-weight: bold;
    font-size: 14px;
    color: #333;
}
.foglalas-input, .foglalas-select {
    width: 100%;
    padding: 10px 14px;
    border: 1.5px solid #ccc;
    border-radius: 8px;
    font-size: 15px;
    outline: none;
    transition: border-color 0.2s;
    box-sizing: border-box;
}
.foglalas-input:focus, .foglalas-select:focus { border-color: #993333; }
.foglalas-hiba { color: #cc0000; font-size: 13px; min-height: 16px; }

/* Főszám választó */
.foszam-valaszto {
    display: flex;
    align-items: center;
    gap: 14px;
}
.foszam-btn {
    width: 36px; height: 36px;
    border: 1.5px solid #ccc;
    background: white; border-radius: 8px;
    font-size: 20px; cursor: pointer;
    display: flex; align-items: center; justify-content: center;
    line-height: 1; padding: 0;
}
.foszam-btn:hover { background: #f0f0f0; }
.foszam-ertek {
    font-size: 22px;
    font-weight: bold;
    min-width: 36px;
    text-align: center;
    color: #993333;
}

/* Időpont tábla */
.idopont-cimlap {
    font-weight: bold;
    font-size: 14px;
    color: #333;
    margin-bottom: 6px;
}
.idopont-grid {
    display: flex;
    flex-wrap: wrap;
    gap: 8px;
    margin-top: 4px;
}
.idopont-slot {
    padding: 7px 13px;
    border: 1.5px solid #ccc;
    border-radius: 7px;
    cursor: pointer;
    font-size: 13px;
    background: white;
    transition: border-color 0.15s, background 0.15s;
    font-weight: 500;
}
.idopont-slot:hover { border-color: #993333; background: #f7f0f0; }
.idopont-slot.kivalasztott {
    border-color: #993333;
    background: #993333;
    color: white;
}
.idopont-ures {
    color: #999;
    font-size: 14px;
    font-style: italic;
    padding: 8px 0;
}

/* Gombsor */
.foglalas-gomb-sor {
    display: flex;
    gap: 12px;
    margin-top: 10px;
}
.foglalas-visszagomb {
    flex: 1; padding: 11px;
    background: #eee; color: #333;
    border: none; border-radius: 8px;
    font-size: 14px; font-weight: bold; cursor: pointer;
}
.foglalas-visszagomb:hover { background: #ddd; }
.foglalas-leadgomb {
    flex: 2; padding: 11px;
    background-color: #993333; color: white;
    border: none; border-radius: 8px;
    font-size: 15px; font-weight: bold; cursor: pointer;
}
.foglalas-leadgomb:hover:not(:disabled) { background-color: #7a2828; }
.foglalas-leadgomb:disabled { opacity: 0.6; cursor: not-allowed; }

/* Sikeres modal */
.foglalas-siker-modal .siker-tartalom {
    padding: 36px 28px;
    text-align: center;
    display: flex;
    flex-direction: column;
    align-items: center;
    gap: 12px;
}
.foglalas-siker-ikon { font-size: 56px; line-height: 1; }
.foglalas-siker-modal h2 { margin: 0; color: #2e7d32; font-size: 24px; }
.foglalas-siker-modal p { color: #444; font-size: 15px; line-height: 1.6; margin: 0; }
.foglalas-siker-modal .foglalas-leadgomb {
    flex: none; width: 100%; max-width: 200px; margin-top: 8px;
}
</style>

@include('_foglalas_kosar')
<script src="{{ asset('assets/js/foglalas_modal.js') }}"></script>
