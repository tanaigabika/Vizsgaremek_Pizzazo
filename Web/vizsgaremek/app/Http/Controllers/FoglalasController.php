<?php

namespace App\Http\Controllers;

use Illuminate\Http\Request;
use Illuminate\Support\Facades\Auth;
use App\Models\Asztalfoglalas;

class FoglalasController extends Controller
{
    public function foglalas(Request $request)
    {
        if (!Auth::check()) {
            return response()->json(['error' => 'unauthenticated'], 401);
        }

        $request->validate([
            'foszam'  => 'required|integer|min:1|max:20',
            'datum'   => 'required|date|after_or_equal:today',
            'idopont' => 'required|string|max:10',
            'megjegyzes' => 'nullable|string|max:500',
        ], [
            'foszam.required'  => 'A fő száma kötelező!',
            'foszam.min'       => 'Legalább 1 fő szükséges!',
            'foszam.max'       => 'Maximum 20 fő foglalható!',
            'datum.required'   => 'A dátum megadása kötelező!',
            'datum.after_or_equal' => 'Jövőbeli dátumot válasszon!',
            'idopont.required' => 'Az időpont választása kötelező!',
        ]);

        // Dátum és időpont kombinálása
        $mikor = \DateTime::createFromFormat('Y-m-d H:i', $request->datum . ' ' . $request->idopont);
        if (!$mikor) {
            return response()->json(['error' => 'Érvénytelen dátum vagy időpont!'], 422);
        }

        // Foglalás rögzítése
        $foglalas = new Asztalfoglalas();
        $foglalas->felhasznalok_user_id = Auth::id();
        $foglalas->fo_menny = $request->foszam;
        $foglalas->mikor = $mikor->format('Y-m-d H:i:s');
        $foglalas->megjegyzes = $request->megjegyzes;
        $foglalas->save();

        return response()->json(['success' => true]);
    }
}
