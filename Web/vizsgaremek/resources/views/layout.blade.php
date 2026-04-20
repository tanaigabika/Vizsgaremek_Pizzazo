<!DOCTYPE html>
<html lang="hu">
<head>
    <meta charset="UTF-8">
    <meta name="viewport" content="width=device-width, initial-scale=1.0">
    <meta name="csrf-token" content="{{ csrf_token() }}">
    <link rel="stylesheet" href="{{ asset('assets/css/bootstrap.min.css') }}">
    <link rel="stylesheet" href="{{ asset('assets/css/fooldal2.css') }}">
    <link rel="stylesheet" href="{{ asset('assets/css/navbar-fixed.css') }}">
    <link rel="stylesheet" href="{{ asset('assets/css/auth.css') }}">
    <link rel="stylesheet" href="{{ asset('assets/css/etlap.css') }}">
    <link rel="stylesheet" href="{{ asset('assets/css/rolunk.css') }}">
    <link rel="stylesheet" href="{{ asset('assets/css/GYIK.css') }}">
    <script src="{{ asset('assets/js/bootstrap.bundle.min.js') }}"></script>
    <script src="{{ asset('assets/js/fooldal2.js') }}"></script>
    <script src="{{ asset('assets/js/navbar-dropdown.js') }}"></script>
    <title>@yield('title', 'Trio Pizzéria')</title>
    @yield('extra_css')
</head>
<body>
    <header></header>

    <!-- TELEFON MENÜ -->
    <nav class="navbar-mobil">
        <div class="mobil-nav-bal">
            <button class="hamburger-btn" id="hamburgerBtn">
                <span></span>
                <span></span>
                <span></span>
            </button>
            <img src="{{ asset('img/etterem-ikon.png') }}" alt="Bolt">
        </div>
        <div class="navjobb" style="display:flex;align-items:center;gap:16px;">
            @auth
            <div class="foglalas-ikon-container" onclick="foglalas_megnyit()" title="Asztalfoglalás">
                <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" width="32" height="32"><rect x="3" y="4" width="18" height="18" rx="2" ry="2"></rect><line x1="16" y1="2" x2="16" y2="6"></line><line x1="8" y1="2" x2="8" y2="6"></line><line x1="3" y1="10" x2="21" y2="10"></line></svg>
            </div>
            <div class="kosar-ikon-container" onclick="kosarMegnyit()" title="Kosár">
                <img src="{{ asset('img/kosar.png') }}" alt="Kosár">
                <span class="kosar-badge" style="display:none;">0</span>
            </div>
            @endauth
        </div>
    </nav>

    <div class="mobil-menu" id="mobilMenu">
        @auth
            <a href="/"><button>Főoldal</button></a>
            <a href="/etlap"><button>Étlap</button></a>
            <a href="/rolunk"><button>Rólunk</button></a>
            <a href="/gyik"><button>GYIK</button></a>
            <a href="/profil"><button>Profil</button></a>
            <a href="/kijelentkezes"><button>Kijelentkezés</button></a>
        @else
            <a href="/"><button>Főoldal</button></a>
            <a href="/rolunk"><button>Rólunk</button></a>
            <a href="/gyik"><button>GYIK</button></a>
            <a href="/regisztracio"><button>Regisztráció</button></a>
            <a href="/bejelentkezes"><button>Bejelentkezés</button></a>
        @endauth
    </div>

    <!-- DESKTOP NAVBAR -->
    <nav class="navbarfull">
        <div class="navbal">
            @auth
                <div class="profil-dropdown-container">
                    <button class="profil-avatar-btn" onclick="toggleProfilDropdown(event)" title="Profil menü">
                        {{ strtoupper(substr(Auth::user()->nev, 0, 1)) }}
                    </button>
                    <div class="profil-dropdown-menu" id="profilDropdownMenu">
                        <a href="/profil">Profil</a>
                        <a href="/kijelentkezes" class="logout">Kijelentkezés</a>
                    </div>
                </div>
            @else
                <a href="/bejelentkezes" class="login-btn">Bejelentkezés</a>
            @endauth
        </div>

        <div class="navkozep">
            @yield('nav_links')
        </div>

        <div class="navjobb" style="display:flex;align-items:center;gap:16px;">
            @auth
            <div class="foglalas-ikon-container" onclick="foglalas_megnyit()" title="Asztalfoglalás">
                <svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="2" stroke-linecap="round" stroke-linejoin="round" width="32" height="32"><rect x="3" y="4" width="18" height="18" rx="2" ry="2"></rect><line x1="16" y1="2" x2="16" y2="6"></line><line x1="8" y1="2" x2="8" y2="6"></line><line x1="3" y1="10" x2="21" y2="10"></line></svg>
            </div>
            <div class="kosar-ikon-container" onclick="kosarMegnyit()" title="Kosár">
                <img src="{{ asset('img/kosar.png') }}" alt="Kosár ikon">
                <span class="kosar-badge" style="display:none;">0</span>
            </div>
            @endauth
        </div>
    </nav>

    <main>
        @yield('content')
    </main>

    <footer class="footer">
        <div class="betumeret">
            <p><b>Cím:</b><br>
                1062 Budapest,<br>
                Váci út 1-3
            </p>

            <p><b>Telefon:</b><br>
                +36 70 243 1824
            </p>

            <p><b>E-mail:</b><br>
                pizzazo_italiano@gmail.com
            </p>
        </div>

        <div class="kozep">
            <p><a href="/etlap"><b>Étlap</b></a></p>
            @auth
            <p><a href="javascript:void(0)" onclick="foglalas_megnyit()"><b>Foglalás</b></a></p>
            <p><a href="/etlap"><b>Rendelés</b></a></p>
            @else
            <p><a href="/bejelentkezes"><b>Foglalás</b></a></p>
            <p><a href="/bejelentkezes"><b>Rendelés</b></a></p>
            @endauth
            <p><a href="/gyik"><b>GYIK</b></a></p>
            <p><b>"La vita è un mix di magia e pizza."</b></p>
        </div>

        <div>
            <p><b>NYITVATARTÁS:</b></p>
            <p>HÉTFŐ–KEDD:<br>9:00–20:00</p>
            <p>SZERDA–PÉNTEK:<br>11:00–21:00</p>
            <p>SZOMBAT–VASÁRNAP:<br>12:00–23:00</p>
        </div>
    </footer>

    @include('_foglalas_modal')
    @include('_kosar_panel')
    @include('_kosar_script')
    @yield('extra_js')
</body>
</html>
