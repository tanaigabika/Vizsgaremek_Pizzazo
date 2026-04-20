@extends('layout')

@section('content')
    <div class="profile-main">
        <div class="profile-container">

            <div class="profile-header">
                <div class="profile-avatar">
                    <span>{{ strtoupper(substr(Auth::user()->nev, 0, 1)) }}</span>
                </div>
                <h1>{{ Auth::user()->nev }}</h1>
                <p class="profile-email">{{ Auth::user()->email }}</p>
            </div>

            @if(session('siker'))
                <div class="alert alert-success auth-alert">
                    {{ session('siker') }}
                </div>
            @endif

            @if(session('kudarc'))
                <div class="alert alert-danger auth-alert">
                    {{ session('kudarc') }}
                </div>
            @endif

            <div class="auth-card profile-card">
                <h2>Név módosítása</h2>
                <form action="/profil/nev" method="post">
                    @csrf
                    <div class="mb-3">
                        <label class="form-label" for="nev">Új név</label>
                        <input class="form-control" type="text" name="nev" id="nev"
                               placeholder="Új felhasználónév" value="{{ Auth::user()->nev }}">
                        @error('nev')
                            <p class="text-danger">{{ $message }}</p>
                        @enderror
                    </div>
                    <button type="submit" class="btn btn-primary">Név mentése</button>
                </form>
            </div>

            <div class="auth-card profile-card">
                <h2>Telefonszám módosítása</h2>
                <form action="/profil/telefonszam" method="post">
                    @csrf
                    <div class="mb-3">
                        <label class="form-label" for="telefonszam">Új telefonszám</label>
                        <input class="form-control" type="text" name="telefonszam" id="telefonszam"
                               placeholder="+36701234567 vagy 06701234567" value="{{ Auth::user()->telefonszam ?? '' }}">
                        @error('telefonszam')
                            <p class="text-danger">{{ $message }}</p>
                        @enderror
                    </div>
                    <button type="submit" class="btn btn-primary">Telefonszám mentése</button>
                </form>
            </div>

            <div class="auth-card profile-card">
                <h2>Jelszó módosítása</h2>
                <form action="/profil/jelszo" method="post">
                    @csrf
                    <div class="mb-3">
                        <label class="form-label" for="oldpassword">Jelenlegi jelszó</label>
                        <input class="form-control" type="password" name="oldpassword" id="oldpassword"
                               placeholder="Adja meg jelenlegi jelszavát">
                        @error('oldpassword')
                            <p class="text-danger">{{ $message }}</p>
                        @enderror
                    </div>

                    <div class="mb-3">
                        <label class="form-label" for="password">Új jelszó</label>
                        <input class="form-control" type="password" name="password" id="password"
                               placeholder="Adja meg új jelszavát">
                        <p class="password-hint">
                            A jelszónak tartalmaznia kell: kis- és nagybetűt, számot, speciális karaktert, legalább 8 karakter hosszú legyen.
                        </p>
                        @error('password')
                            <p class="text-danger">{{ $message }}</p>
                        @enderror
                    </div>

                    <div class="mb-3">
                        <label class="form-label" for="password_confirmation">Új jelszó megerősítése</label>
                        <input class="form-control" type="password" name="password_confirmation" id="password_confirmation"
                               placeholder="Adja meg újra az új jelszavát">
                        @error('password_confirmation')
                            <p class="text-danger">{{ $message }}</p>
                        @enderror
                    </div>

                    <button type="submit" class="btn btn-primary">Jelszó módosítása</button>
                </form>
            </div>

            <div class="auth-card profile-card">
                <h2>📦 Rendelési előzmények</h2>
                @if($rendelesek->isEmpty())
                    <p style="color: #666; margin: 0;">Még nincsenek rendeléseid.</p>
                @else
                    <div style="margin-top: 15px;">
                        @foreach($rendelesek as $rendeles)
                            <div style="border: 1px solid #e0e0e0; padding: 12px; margin-bottom: 12px; border-radius: 4px;">
                                <div style="display: flex; justify-content: space-between; margin-bottom: 8px;">
                                    <div>
                                        <strong>Rendelés #{{ $rendeles->rendeles_id }}</strong>
                                        <div style="font-size: 12px; color: #666;">{{ \Carbon\Carbon::parse($rendeles->rendeles_ido)->timezone('Europe/Budapest')->format('Y.m.d H:i') }}</div>
                                    </div>
                                    <div style="text-align: right;">
                                        <strong>{{ number_format($rendeles->fizetendo_osszeg, 0, '', ' ') }} Ft</strong>
                                        <div style="font-size: 12px; color: #666;">
                                            {{ $rendeles->fizetesmod_id == 1 ? 'Készpénz' : 'Bankkártya' }}
                                        </div>
                                    </div>
                                </div>
                                <hr style="margin: 8px 0;">
                                @foreach($rendeles->tetelek as $tetel)
                                    <div style="font-size: 13px; color: #333; margin-bottom: 4px;">
                                        • {{ $tetel->termek->pizza_neve ?? 'Ismeretlen termék' }}
                                        @if($tetel->meret_id)
                                            ({{ $tetel->meret_id == 1 ? '25 cm' : ($tetel->meret_id == 2 ? '32 cm' : '45 cm') }})
                                        @endif
                                        × {{ $tetel->mennyiseg }}
                                        @if($tetel->extra_feltet)
                                            @php $extrak = json_decode($tetel->extra_feltet, true); @endphp
                                            @if(!empty($extrak['extras']))
                                                <div style="font-size: 12px; color: #888; margin-left: 14px;">
                                                    Extrák: {{ implode(', ', $extrak['extras']) }}
                                                </div>
                                            @endif
                                        @endif
                                    </div>
                                @endforeach
                            </div>
                        @endforeach
                    </div>
                @endif
            </div>
    </div>
@endsection

@section('nav_links')
    <a href="/"><button>Főoldal</button></a>
    <a href="/etlap"><button>Étlap</button></a>
    <a href="/rolunk"><button>Rólunk</button></a>
    <a href="/gyik"><button>GYIK</button></a>
@endsection
