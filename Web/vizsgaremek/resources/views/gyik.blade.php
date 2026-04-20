@extends('layout')

@section('content')
    <h1>Gyakori Kérdések</h1>
<div class="accordion" id="accordionExample">
  <div class="accordion-item">
    <h2 class="accordion-header" id="headingOne">
      <button class="accordion-button" type="button" data-bs-toggle="collapse" data-bs-target="#collapseOne" aria-expanded="false" aria-controls="collapseOne">
        1.Van lehetőség helyben fogyasztásra?
      </button>
    </h2>
    <div id="collapseOne" class="accordion-collapse collapse show" aria-labelledby="headingOne" data-bs-parent="#accordionExample">
      <div class="accordion-body">
        Igen, éttermünkben is várunk. Bejelentkezéssel akár asztalt is tudsz foglalni.
      </div>
    </div>
  </div>
  <div class="accordion-item">
    <h2 class="accordion-header" id="headingTwo">
      <button class="accordion-button collapsed" type="button" data-bs-toggle="collapse" data-bs-target="#collapseTwo" aria-expanded="false" aria-controls="collapseTwo">
        2. Van lehetőség házhoz szállításra?
      </button>
    </h2>
    <div id="collapseTwo" class="accordion-collapse collapse" aria-labelledby="headingTwo" data-bs-parent="#accordionExample">
      <div class="accordion-body">
       Igen, kiszállítunk a környező kerületekbe. A szállítási idő általában 30–60 perc, forgalomtól függően. Minimum rendelési összeg: 3 000 Ft.
      </div>
    </div>
  </div>
  <div class="accordion-item">
    <h2 class="accordion-header" id="headingThree">
      <button class="accordion-button collapsed" type="button" data-bs-toggle="collapse" data-bs-target="#collapseThree" aria-expanded="false" aria-controls="collapseThree">
        3. Van minimális rendelési összeg a házhoz szállításhoz?
      </button>
    </h2>
    <div id="collapseThree" class="accordion-collapse collapse" aria-labelledby="headingThree" data-bs-parent="#accordionExample">
      <div class="accordion-body">
        A rendelésnek nincs kötelező minimum összege, azonban kisebb értékű rendelések esetén kiszállítási díjat számíthatunk fel.
      </div>
    </div>
  </div>
    <div class="accordion-item">
    <h2 class="accordion-header" id="headingFour">
      <button class="accordion-button collapsed" type="button" data-bs-toggle="collapse" data-bs-target="#collapseFour" aria-expanded="false" aria-controls="collapseFour">
        4.Elfogadtok bankkártyát vagy SZÉP-kártyát?
      </button>
    </h2>
    <div id="collapseFour" class="accordion-collapse collapse" aria-labelledby="headingFour" data-bs-parent="#accordionExample">
      <div class="accordion-body">
        Igen, a következő fizetési módokat fogadjuk el:Készpénz Bankkártya (helyben és futárnál is) SZÉP-kártya (OTP, MKB, K&H – csak helyszíni fogyasztás esetén)
      </div>
    </div>
  </div>
  <div class="accordion-item">
    <h2 class="accordion-header" id="headingFive">
      <button class="accordion-button collapsed" type="button" data-bs-toggle="collapse" data-bs-target="#collapseFive" aria-expanded="false" aria-controls="collapseFive">
        5.Lehet nálatok asztalt foglalni?
      </button>
    </h2>
    <div id="collapseFive" class="accordion-collapse collapse" aria-labelledby="headingFive" data-bs-parent="#accordionExample">
      <div class="accordion-body">
       Igen, telefonon vagy online is fogadunk asztalfoglalást. Nagyobb társaság (6+ fő) esetén kérjük, legalább 1 nappal előbb jelezd.
      </div>
    </div>
  </div>
  <div class="accordion-item">
    <h2 class="accordion-header" id="headingSix">
      <button class="accordion-button collapsed" type="button" data-bs-toggle="collapse" data-bs-target="#collapseSix" aria-expanded="false" aria-controls="collapseSix">
        6.Mennyi ideig tart egy pizza elkészítése helyben?
      </button>
    </h2>
    <div id="collapseSix" class="accordion-collapse collapse" aria-labelledby="headingSix" data-bs-parent="#accordionExample">
      <div class="accordion-body">
       Átlagosan 10–15 perc a sütési idő, forgalmasabb időszakban ez 20 percre is nőhet.
      </div>
    </div>
  </div>
  <div class="accordion-item">
    <h2 class="accordion-header" id="headingSeven">
      <button class="accordion-button collapsed" type="button" data-bs-toggle="collapse" data-bs-target="#collapseSeven" aria-expanded="false" aria-controls="collapseSeven">
        7. Mit tegyek ha hibás a rendelésem?
      </button>
    </h2>
    <div id="collapseSeven" class="accordion-collapse collapse" aria-labelledby="headingSeven" data-bs-parent="#accordionExample">
      <div class="accordion-body">
       Vedd fel velünk a kapcsolatot telefonon, és megoldjuk!
      </div>
    </div>
  </div>
</div>
@endsection

@section('nav_links')
    <a href="/etlap"><button>Étlap</button></a>
    <a href="/rolunk"><button>Rólunk</button></a>
    <a href="/"><button>Főoldal</button></a>
@endsection
