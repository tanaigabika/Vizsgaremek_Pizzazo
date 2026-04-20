@extends('layout')

@section('content')
    <br><br>
    <h2><b>Rólunk</b></h2>
        <br><br>
        <p>Az FMG Pizzázó egy kreatív pizzázó koncepció, ahol minden szelet mögött egy kis vita, ötletelés és sok-sok szenvedély áll. A projektet hárman álmodtuk meg: Szőcs Máté, Turai Flóra és Tanai Gábor, egy közös projektmunka keretében. Célunk, hogy ne csak finom pizzákat kínáljunk, hanem egy olyan élményt is, ahol a vendégek is beleszólhatnak a feltétválasztásba. Nálunk a klasszikus és a merész ízek is helyet kapnak – sőt, nálunk ez egy igazi „háború” kérdése!</p>
        <p> A pizzáink friss alapanyagokból, egyedi receptúrával készülnek, és mindig valami csavart viszünk bele. Az étlapot mi magunk terveztük meg, sok vita, nevetés és kóstolás után. </p>
        <p>Hiszünk abban, hogy a jó pizza nemcsak jól néz ki, hanem történetet is mesél. Az oldalunkon te is összeállíthatod a saját pizzádat – készülj fel a feltétek közti csatára! Ez a pizzázó egyelőre csak koncepció, de ki tudja... egyszer talán valódi sütőbe is kerülnek ezek az ötletek.</p>
        <p>És ha egyszer sikerül meg valósítani az álmainkat mind a hárman büszkén fogunk állni cégünk élén és közös erővel megállíthatatlanok leszünk!</p>
        <p>Mindannyian teljes szívünket bele öljük ebbe az álomba és mind reméljük hogy valóra válnak állmaink.
            Hiszünk abban, hogy a közös munka, a kreatív viták és a kompromisszumok teszik igazán különlegessé azt, amit csinálunk. Számunkra ez a projekt nemcsak egy vizsgaremek feladat, hanem egy lehetséges jövőkép is, ahol az ötletek valódi ízekké, a tervek pedig valódi élménnyé válnak.

            Szeretnénk, ha a Feltétek Háborúja egy olyan hely lenne, ahol mindenki megtalálja a saját ízlését, és ahol a vendégek nemcsak fogyasztók, hanem alkotótársak is. Egy hely, ahol a pizza összeköt, a vélemények ütköznek, és végül mindenki nyer egy jó szelettel a kezében.

            A történet most még csak itt, ezen az oldalon él tovább – de talán egyszer egy igazi pizzázó falai között is.</p>
        <br><br>
            <img src="{{ asset('img/rolunk.jpg') }}" alt="Közös kép rólunk" id="rolunk">
    <br><br>
@endsection

@section('nav_links')
    <a href="/"><button>Főoldal</button></a>
    <a href="/etlap"><button>Étlap</button></a>
    <a href="/gyik"><button>GYIK</button></a>
@endsection
