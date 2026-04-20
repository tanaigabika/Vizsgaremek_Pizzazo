@extends('layout')

@section('content')
    <div class="auth-main">
        <div class="auth-card">
                <div class="auth-icon">
                    <img src="{{ asset('img/etterem-ikon.png') }}" alt="Logo">
                </div>
                
                <h1>Regisztráció</h1>

            @if(session('success'))
                <div class="alert alert-success auth-alert">
                    {{ session('success') }}
                </div>
            @endif

            @if(session('error'))
                <div class="alert alert-danger auth-alert">
                    {{ session('error') }}
                </div>
            @endif

            <form action="/regisztracio" method="post">
                @csrf
                
                <div class="mb-3">
                    <label class="form-label" for="nev">Teljes név</label>
                    <input class="form-control" type="text" name="nev" id="nev" 
                           placeholder="Példa János" value="{{ old('nev') }}">
                    @error('nev')
                        <p class="text-danger">{{ $message }}</p>
                    @enderror
                </div>

                <div class="mb-3">
                    <label class="form-label" for="email">E-mail cím <span style="color:#999;">(opsz. vagy telefonszám)</span></label>
                    <input class="form-control" type="email" name="email" id="email" 
                           placeholder="pelda@email.com" value="{{ old('email') }}">
                    @error('email')
                        <p class="text-danger">{{ $message }}</p>
                    @enderror
                </div>

                <div class="mb-3">
                    <label class="form-label" for="telefonszam">Telefonszám <span style="color:#999;">(opsz. vagy email)</span></label>
                    <input class="form-control" type="text" name="telefonszam" id="telefonszam" 
                           placeholder="+36701234567 vagy 06701234567" value="{{ old('telefonszam') }}">
                    @error('telefonszam')
                        <p class="text-danger">{{ $message }}</p>
                    @enderror
                </div>

                <div class="mb-3">
                    <label class="form-label" for="password">Jelszó</label>
                    <input class="form-control" type="password" name="password" id="password"
                           placeholder="Adja meg jelszavát">
                    <p class="password-hint">
                        A jelszónak tartalmaznia kell: kis- és nagybetűt, számot, speciális karaktert, legalább 8 karakter hosszú legyen.
                    </p>
                    @error('password')
                        <p class="text-danger">{{ $message }}</p>
                    @enderror
                </div>

                <div class="mb-3">
                    <label class="form-label" for="password_confirmation">Jelszó megerősítése</label>
                    <input class="form-control" type="password" name="password_confirmation" id="password_confirmation"
                           placeholder="Adja meg újra jelszavát">
                    @error('password_confirmation')
                        <p class="text-danger">{{ $message }}</p>
                    @enderror
                </div>

                <button type="submit" class="btn btn-primary">Regisztráció</button>
            </form>

            <div class="auth-link">
                Már van fiókod? <a href="/bejelentkezes">Jelentkezz be!</a>
            </div>
        </div>
    </div>
@endsection

@section('nav_links')
    <a href="/"><button>Főoldal</button></a>
    <a href="/rolunk"><button>Rólunk</button></a>
    <a href="/gyik"><button>GYIK</button></a>
@endsection