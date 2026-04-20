<?php

namespace App\Http\Controllers;

use Illuminate\Http\Request;
use App\Models\Pizzak;
use App\Models\PizzakMeretek;
use App\Models\Meretek;

class PostController extends Controller
{
    public function Etlap()
    {
        // Pizzák lekérése és feldolgozása
        $termekek = Pizzak::where('termek_tipus', 'pizza')->get()->map(function($termek) {
            $méretek = PizzakMeretek::where('pizza_id', $termek->pizza_id)
                ->join('meretek', 'pizzak_meretek.meret_id', '=', 'meretek.meret_id')
                ->orderBy('pizzak_meretek.meret_id')
                ->select('pizzak_meretek.*', 'meretek.meret_nev')
                ->get();
            
            $meretek_ara = [];
            $ara_32cm = 0;
            
            if ($méretek->isNotEmpty()) {
                foreach ($méretek as $meret_obj) {
                    $meret_nev = $meret_obj->meret_nev;
                    $ar = $meret_obj->ar;
                    $meretek_ara[$meret_nev] = $ar;
                    
                    if ($meret_nev == '32 cm') {
                        $ara_32cm = $ar;
                    }
                }
                if ($ara_32cm == 0) {
                    $ara_32cm = $méretek->first()->ar;
                }
            }
            
            $termek->meretek_ara = $meretek_ara;
            $termek->ara_32cm = $ara_32cm;
            
            return $termek;
        });
        
        // Üdítők lekérése
        $uditok = Pizzak::where('termek_tipus', 'udito')->get();
        
        // Desszertek lekérése
        $desszertek = Pizzak::where('termek_tipus', 'desszert')->get();
        
        return view('etlap', [
            'termekek' => $termekek,
            'uditok' => $uditok,
            'desszertek' => $desszertek
        ]);
    }

    public function Rolunk()
    {
        return view('rolunk');
    }

    public function Gyik()
    {
        return view('gyik');
    }

    public function Regisztracio()
    {
        return view('regisztracio');
    }

    public function Bejelentkezes()
    {
        return view('bejelentkezes');
    }
}
