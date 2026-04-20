<?php

namespace App\Http\Controllers;

use Illuminate\Http\Request;
use Illuminate\Support\Facades\Auth;
use App\Models\Rendeles;
use App\Models\RendelesiTetel;
use App\Models\Szallitas;
use App\Models\Pizzak;
use App\Models\Meretek;

class CartController extends Controller
{
    public function adatok()
    {
        if (!Auth::check()) {
            return response()->json(['cart' => [], 'total' => 0, 'count' => 0]);
        }
        $cart = session()->get('cart', []);
        return response()->json([
            'cart'  => array_values($cart),
            'total' => $this->calcTotal($cart),
            'count' => $this->calcCount($cart),
        ]);
    }

    public function hozzaad(Request $request)
    {
        if (!Auth::check()) {
            return response()->json(['error' => 'unauthenticated'], 401);
        }

        $request->validate([
            'kulcs'  => 'required|string|max:500',
            'nev'    => 'required|string|max:255',
            'ar'     => 'required|integer|min:0',
            'meret'  => 'nullable|string|max:300',
            'extras' => 'nullable|array',
            'extras.*' => 'string|max:100',
            'tipus'  => 'required|string|max:20',
        ]);

        $cart = session()->get('cart', []);
        $key  = $request->kulcs;

        if (isset($cart[$key])) {
            $cart[$key]['mennyiseg']++;
        } else {
            $cart[$key] = [
                'kulcs'     => $key,
                'nev'       => $request->nev,
                'ar'        => $request->ar,
                'meret'     => $request->meret,
                'extras'    => $request->input('extras', []),
                'tipus'     => $request->tipus,
                'mennyiseg' => 1,
            ];
        }

        session()->put('cart', $cart);

        return response()->json([
            'success' => true,
            'cart'    => array_values($cart),
            'total'   => $this->calcTotal($cart),
            'count'   => $this->calcCount($cart),
        ]);
    }

    public function csokkent(Request $request)
    {
        if (!Auth::check()) {
            return response()->json(['error' => 'unauthenticated'], 401);
        }

        $request->validate(['kulcs' => 'required|string|max:150']);

        $cart = session()->get('cart', []);
        $key  = $request->input('kulcs');

        if (isset($cart[$key])) {
            $cart[$key]['mennyiseg']--;
            if ($cart[$key]['mennyiseg'] <= 0) {
                unset($cart[$key]);
            }
        }

        session()->put('cart', $cart);

        return response()->json([
            'success' => true,
            'cart'    => array_values($cart),
            'total'   => $this->calcTotal($cart),
            'count'   => $this->calcCount($cart),
        ]);
    }

    public function torol(Request $request)
    {
        if (!Auth::check()) {
            return response()->json(['error' => 'unauthenticated'], 401);
        }

        $request->validate(['kulcs' => 'required|string|max:150']);

        $cart = session()->get('cart', []);
        unset($cart[$request->input('kulcs')]);
        session()->put('cart', $cart);

        return response()->json([
            'success' => true,
            'cart'    => array_values($cart),
            'total'   => $this->calcTotal($cart),
            'count'   => $this->calcCount($cart),
        ]);
    }

    public function ures()
    {
        if (!Auth::check()) {
            return response()->json(['error' => 'unauthenticated'], 401);
        }

        session()->forget('cart');

        return response()->json(['success' => true, 'cart' => [], 'total' => 0, 'count' => 0]);
    }

    public function rendeles(Request $request)
    {
        if (!Auth::check()) {
            return response()->json(['error' => 'unauthenticated'], 401);
        }

        $cart = session()->get('cart', []);
        if (empty($cart)) {
            return response()->json(['error' => 'A kosár üres.'], 422);
        }

        $request->validate([
            'szallitasi_cim' => 'required|string|min:5|max:255',
            'fizetes_mod'    => 'required|in:keszpenz,bankkartya',
        ], [
            'szallitasi_cim.required' => 'A szállítási cím megadása kötelező!',
            'szallitasi_cim.min'      => 'A cím túl rövid!',
            'fizetes_mod.required'    => 'A fizetési mód választása kötelező!',
            'fizetes_mod.in'          => 'Érvénytelen fizetési mód!',
        ]);

        // Fizetési mód ID meghatározása
        $fizetesmod_id = $request->fizetes_mod === 'keszpenz' ? 1 : 2;

        // Rendelés összeg kiszámítása
        $total = $this->calcTotal($cart);

        // Rendelés létrehozása
        $rendeles = new Rendeles();
        $rendeles->felhasznalok_user_id = Auth::id();
        $rendeles->fizetesmod_id = $fizetesmod_id;
        $rendeles->rendeles_ido = now();
        $rendeles->fizetendo_osszeg = $total;
        $rendeles->save();

        // Szállítási információ mentése
        $szallitas = new Szallitas();
        $szallitas->rendeles_id = $rendeles->rendeles_id;
        $szallitas->szallitasi_cim = $request->szallitasi_cim;
        $szallitas->felhasznalok_user_id = Auth::id();
        $szallitas->save();

        // Rendelési tételek mentése
        foreach ($cart as $item) {
            $termek_id = null;
            $meret_id = null;
            $extra_feltet = null;

            // Termék keresése a pizzak táblában
            $termek = Pizzak::where('pizza_neve', $item['nev'])->first();
            
            if ($termek) {
                $termek_id = $termek->pizza_id;
                
                // Ha pizza, akkor keresünk méretet és extrakat
                if ($termek->termek_tipus === 'pizza' && !empty($item['meret'])) {
                    $meretNev = $item['meret'];
                    
                    // Méret ID keresése
                    if (preg_match('/^(\d+)\s*cm/', $meretNev, $matches)) {
                        $meretSzam = $matches[1];
                        $meretSearchNev = $meretSzam . ' cm';
                        $meret = Meretek::where('meret_nev', $meretSearchNev)->first();
                        
                        if ($meret) {
                            $meret_id = $meret->meret_id;
                        }
                    }
                    
                    // Extras mentése (session-ből kapjuk az array-t)
                    if (!empty($item['extras']) && is_array($item['extras'])) {
                        $extra_feltet = json_encode(['extras' => $item['extras']]);
                    }
                } elseif ($termek->termek_tipus === 'desszert' || $termek->termek_tipus === 'udito') {
                    // Desszert vagy ital - az információ az extra_feltet mezőbe kerül
                    $extra_feltet = json_encode(['tipus' => $termek->termek_tipus, 'id' => $termek->pizza_id, 'nev' => $item['nev']]);
                }
            }

            // Rendelési tétel rögzítése
            $tetel = new RendelesiTetel();
            $tetel->rendeles_id = $rendeles->rendeles_id;
            $tetel->termek_id = $termek_id;
            $tetel->meret_id = $meret_id;
            $tetel->extra_feltet = $extra_feltet;
            $tetel->mennyiseg = $item['mennyiseg'];
            $tetel->save();
        }

        // Kosár ürítése
        session()->forget('cart');

        return response()->json(['success' => true]);
    }

    private function calcTotal(array $cart): int
    {
        return (int) array_sum(array_map(fn($item) => $item['ar'] * $item['mennyiseg'], $cart));
    }

    private function calcCount(array $cart): int
    {
        return (int) array_sum(array_column($cart, 'mennyiseg'));
    }

    public function previousAddresses()
    {
        if (!Auth::check()) {
            return response()->json(['addresses' => []]);
        }

        // Lekérjük az előző szállítási címeket a felhasználóhoz, csoportosítva és számlálva
        $addresses = Szallitas::where('felhasznalok_user_id', Auth::id())
            ->selectRaw('szallitasi_cim, COUNT(*) as hasznalat')
            ->groupBy('szallitasi_cim')
            ->orderByDesc('hasznalat')
            ->limit(5)
            ->get()
            ->map(fn($a) => $a->szallitasi_cim);

        return response()->json(['addresses' => $addresses]);
    }
}
