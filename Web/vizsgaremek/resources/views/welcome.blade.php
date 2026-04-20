@extends('layout')

@section('content')
        <br><br>
        <h1 id="akcio"><b>Akciós ajánlataink!</b></h1>

        <div class="pizza-szekcio">
            <div class="bal">
                <h2><b>Klasszikus pizza</b></h2>
              <img src="{{ asset('img/pizzak1.jpg') }}" class="balpizza">
            </div>
            <div class="jobb">
                <p>A Klasszikus Pizza minden idők egyik legkedveltebb változata, amely a hagyományos olasz pizzák ízvilágát hozza el az étkezésekhez. A ropogós, vékony tészta alapja a friss paradicsomszósz, amelynek enyhén savanykás, édes íze tökéletesen harmonizál a mozzarella sajt olvadó, krémes állagával. A friss, vékonyra szeletelt szalámi vagy sonka és a fűszerek, mint az oregánó és bazsalikom, az autentikus ízélményt garantálják.</p>
            </div>
        </div>

        <div class="pizza-szekcio jobb-kep">
            <div class="bal">
                <p>Az Itáliai Pizza egy klasszikus olasz étel, amely vékony, ropogós tésztájával és friss alapanyagaival hódít. A paradicsomszósz és mozzarella sajt harmonikus kombinációja, valamint a friss bazsalikom vagy szalámi adja a pizza jellegzetes, autentikus ízét. Az egyszerű, mégis gazdag ízvilág tökéletesen tükrözi az olasz konyha tisztaságát és frissességét. Az étel elkészítése nagy odafigyelést igényel, hiszen a minőségi alapanyagok és a megfelelő sütési technika kulcsfontosságú.</p>
            </div>
            <div class="jobb">
                <h2><b>Itáliai pizza</b></h2>
              <img src="{{ asset('img/pizzak2.jpg') }}" class="jobbpizza">
            </div>
        </div>

    <div class="pizza-szekcio terkoz">
        <div class="bal">
            <h2><b>Fitness pizza</b></h2>
              <img src="{{ asset('img/pizzak3.jpg') }}" class="balpizza">
        </div>
        <div class="jobb">
            <p>A Fitness Pizza egy könnyed, egészséges alternatíva a hagyományos pizzákhoz, amit a tápanyagban gazdag alapanyagok és a kalóriaszegény választások jellemeznek. A vékony, teljes kiőrlésű tészta gazdag rostokban, a paradicsomszósz friss zöldségekből készült, és a sajt helyett gyakran valamilyen alacsony zsírtartalmú, fehérjében gazdag alternatívát használnak. Tetején sovány húsok, mint csirkemell vagy pulyka, valamint friss zöldségek, mint spenót, paprika, cukkini és gomba kerülnek, melyek vitaminokban és ásványi anyagokban gazdagok.</p>
        </div>
    </div>
@endsection

@section('nav_links')
    <a href="/etlap"><button>Étlap</button></a>
    <a href="/rolunk"><button>Rólunk</button></a>
    <a href="/gyik"><button>GYIK</button></a>
@endsection

