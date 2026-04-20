@extends('layout')

@section('content')
    <div class="auth-main">
        <div class="auth-card">
                <div class="auth-icon">
                    <img src="{{ asset('img/etterem-ikon.png') }}" alt="Logo">
                </div>
                
                <h1>Bejelentkezés</h1>

            @if(session('kudarc'))
                <div class="alert alert-danger auth-alert">
                    <i class="bi bi-exclamation-triangle-fill"></i>
                    {{ session('kudarc') }}
                </div>
            @endif

            @if(session('success'))
                <div class="alert alert-success auth-alert">
                    {{ session('success') }}
                </div>
            @endif

            <form action="/bejelentkezes" method="post">
                @csrf
                
                <div class="mb-3">
                    <label class="form-label" for="login">E-mail cím vagy Telefonszám</label>
                    <input class="form-control" type="text" name="login" id="login" 
                           placeholder="pelda@email.com vagy 06701234567" value="{{ old('login') }}">
                    @error('login')
                        <p class="text-danger">{{ $message }}</p>
                    @enderror
                </div>

                <div class="mb-3">
                    <label class="form-label" for="password">Jelszó</label>
                    <input class="form-control" type="password" name="password" id="password"
                           placeholder="Adja meg jelszavát">
                    @error('password')
                        <p class="text-danger">{{ $message }}</p>
                    @enderror
                </div>

                <button type="submit" class="btn btn-primary">Belépés</button>
            </form>

            <div class="auth-link">
                Még nincs fiókod? <a href="/regisztracio">Regisztrálj itt!</a>
            </div>
        </div>
    </div>
@endsection

@section('nav_links')
    <a href="/"><button>Főoldal</button></a>
    <a href="/rolunk"><button>Rólunk</button></a>
    <a href="/gyik"><button>GYIK</button></a>
@endsection