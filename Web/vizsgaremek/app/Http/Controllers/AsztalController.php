<?php

namespace App\Http\Controllers;

use Illuminate\Http\Request;
use Illuminate\Support\Facades\Auth;
use App\Models\Asztalfoglalas;

class AsztalController extends Controller
{
    public function lead(Request $request)
    {
        if (!Auth::check()) {
            return response()->json(['error' => 'unauthenticated'], 401);
        }

        $request->validate([
            'datum'      => 'required|date|after_or_equal:today',
            'idopont'    => ['required', 'regex:/^\d{2}:\d{2}$/'],
            'foszam'     => 'required|integer|min:1|max:20',
            'megjegyzes' => 'nullable|string|max:500',
        ], [
            'datum.required'         => 'A dátum megadása kötelező!',
            'datum.date'             => 'Érvénytelen dátum!',
            'datum.after_or_equal'   => 'Csak mai vagy jövőbeli dátum adható meg!',
            'idopont.required'       => 'Az időpont megadása kötelező!',
            'idopont.regex'          => 'Érvénytelen időpont formátum (HH:MM)!',
            'foszam.required'        => 'A főszám megadása kötelező!',
            'foszam.min'             => 'Legalább 1 főre kell foglalni!',
            'foszam.max'             => 'Maximum 20 főre lehet foglalni!',
        ]);

        // Dátum és időpont kombinálása
        $mikor = $request->datum . ' ' . $request->idopont . ':00';

        // Ma foglal-e, és akkor legalább 2 órával később kell-e
        $ma = now()->format('Y-m-d');
        if ($request->datum === $ma) {
            $foglalasIdeje = \DateTime::createFromFormat('Y-m-d H:i:s', $mikor);
            $minimalIsIdopont = now()->addHours(2);
            if ($foglalasIdeje < $minimalIsIdopont) {
                return response()->json([
                    'error' => 'Legalább 2 órával később lehet csak foglalni!'
                ], 422);
            }
        }

        // Óránkénti korlát ellenőrzése: maximum 20 fő egy órára
        $oraKezd = $request->datum . ' ' . $request->idopont . ':00';
        $oraVeg = $request->datum . ' ' . $request->idopont . ':59:59';

        $osszFo = Asztalfoglalas::whereBetween('mikor', [$oraKezd, $oraVeg])
            ->sum('fo_menny');

        if ($osszFo + $request->foszam > 20) {
            return response()->json([
                'error' => 'Sajnos erre az időpontra már nincs hely. Erre az órára már ' . $osszFo . ' fő van foglalni, így már csak ' . (20 - $osszFo) . ' fő fér el.'
            ], 422);
        }

        // Foglalás rögzítése
        $foglalas = new Asztalfoglalas();
        $foglalas->felhasznalok_user_id = Auth::id();
        $foglalas->fo_menny = $request->foszam;
        $foglalas->mikor = $mikor;
        $foglalas->megjegyzes = $request->megjegyzes;
        $foglalas->save();

        return response()->json(['success' => true]);
    }
}

