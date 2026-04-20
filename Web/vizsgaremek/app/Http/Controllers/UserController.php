<?php

namespace App\Http\Controllers;

use Illuminate\Http\Request;
use App\Models\User;
use Illuminate\Validation\Rules\Password;		//Jelszókezeléshez
use Illuminate\Support\Facades\Hash;			//Hash készítéshez
use Illuminate\Support\Facades\Auth;			//Autentikációhoz
use App\Models\Rendeles;

class UserController extends Controller
{
    public function Reg(){

        if(Auth::check()){
            return redirect('/');
        } else {
            return view('reg');
        }
        #Itt lesz majd egy elágazás

    }

    public function RegButton(Request $req){
        $req->validate([
            'nev'           => 'required|min:6|max:255',
            'email'         => 'nullable|email|unique:user,email',
            'telefonszam'   => [
                'nullable',
                'regex:/^(\+36|06)\d{9}$/',
                'unique:user,telefonszam'
            ],
            'password'      => [ 'required', 'confirmed', Password::min(8)->letters()->numbers()->mixedCase()
                                 ->symbols()
                               ],
            'password_confirmation' => 'required'
        ],[
            '*.required'    => 'Kötelező kitölteni',
            'nev.min'       => 'A név legalább 6 karakter legyen!',
            'nev.max'       => 'Túl hosszú a név!',
            'email.email'   => 'Érvényes e-mail címet adjon meg!',
            'email.unique'  => 'Ez az e-mail cím már foglalt, válasszon másikat!',
            'telefonszam.regex' => 'Érvényes magyar telefonszámot adjon meg! (06... vagy +36...)',
            'telefonszam.unique' => 'Ez a telefonszám már foglalt, válasszon másikat!',
            'password.confirmed' => 'A két jelszó nem egyezik meg!',
            'password.min'       => 'A jelszó legalább 8 karakter legyen!',
            'password.letters'   => 'A jelszónak legalább 1 betűt tartalmaznia kell!',
            'password.numbers'   => 'A jelszónak legalább 1 számot tartalmaznia kell!',
            'password.mixed'     => 'A jelszónak kis- és nagybetűt is tartalmaznia kell!',
            'password.symbols'   => 'A jelszónak legalább egy speciális karaktert kell tartalmaznia!',
            'password.uncompromised' => 'A jelszó adatvédelmi incidensben éreintett, nem biztonságos. Kérem válasszon másikat!'
        ]);

        // Legalább email vagy telefonszám kötelező
        if (empty($req->email) && empty($req->telefonszam)) {
            return redirect('/regisztracio')->withErrors([
                'general' => 'Legalább egy bejelentkezési mód szükséges (e-mail vagy telefonszám)!'
            ]);
        }

        $data               = new User();
        $data->nev          = $req->nev;
        $data->email        = $req->email ?? null;
        $data->telefonszam  = $req->telefonszam ?? null;
        $data->password     = $req->password;
        $data->save();

        return redirect('/')->with([
            'siker'     => 'Sikeresen regisztrált! Kérem lépjen be!'
        ]);
    }

    public function Login(){
        #Ide If-Else jön majd
        if(Auth::check()){
            return redirect('/');
        } else {
            return view('login');
        }
    }

    public function LoginButton(Request $req){
        $req->validate([
            'login'         => 'required',
            'password'      => 'required'
        ],[
            '*.required'    => 'Kötelező kitölteni!'
        ]);

        // Próbál email-lel vagy telefonszámmal bejelentkezni
        $user = User::where('email', $req->login)
                    ->orWhere('telefonszam', $req->login)
                    ->first();

        if ($user && Hash::check($req->password, $user->password)) {
            Auth::login($user);
            return redirect('/')->with([
                'siker' => 'Sikeresen beléptél!'
            ]);
        } else {
            return redirect('/bejelentkezes')->with([
                'kudarc' => 'Az e-mail/telefonszám vagy jelszó nem jó, kérem próbálja meg újra!'
            ]);
        }
    }

    public function Logout(){
        Auth::logout();
        return redirect('/')->with([
            'siker' => 'Sikeresen kiléptél! Viszlát!'
        ]);
    }

    public function Profil(){
        if(Auth::check()){
            $rendelesek = Rendeles::where('felhasznalok_user_id', Auth::id())
                ->orderBy('rendeles_ido', 'desc')
                ->get();
            
            return view('profil', ['rendelesek' => $rendelesek]);
        } else {
            return redirect('/bejelentkezes')->with([
                'kudarc' => 'Előbb jelentkezzen be, hogy meg tudd nézni a profilodat!'
            ]);
        }
    }

    public function Newpass(){
        if(Auth::check()){
            return view('newpass');
        } else {
            return redirect('/bejelentkezes')->with([
                'kudarc' => 'Előbb jelentkezzen be, hogy meg tudd változtatni a jelszavad!'
            ]);
        }
    }

    public function NewpassButton(Request $req){
        $req->validate([
            'oldpassword'           => 'required|min:6|max:255',
            'password'              => [ 'required', 'confirmed', Password::min(8)->letters()->numbers()->mixedCase()
                                         ->symbols()
                                       ],
            'password_confirmation' => 'required'
        ],[
            '*.required'    => 'Kötelező kitölteni',
            'password.confirmed' => 'A két jelszó nem egyezik meg!',
            'password.min'       => 'A jelszó legalább 8 karakter legyen!',
            'password.letters'   => 'A jelszónak legalább 1 betűt tartalmaznia kell!',
            'password.numbers'   => 'A jelszónak legalább 1 számot tartalmaznia kell!',
            'password.mixed'     => 'A jelszónak kis- és nagybetűt is tartalmaznia kell!',
            'password.symbols'   => 'A jelszónak legalább egy speciális karaktert kell tartalmaznia!',
            'password.uncompromised' => 'A jelszó adatvédelmi incidensben éreintett, nem biztonságos. Kérem válasszon másikat!'
        ]);

        if(Hash::check($req->oldpassword, Auth::user()->password)){
            if($req->oldpassword == $req->password){
                return redirect('/newpass')->with([
                    'kudarc' => 'Nem adhatja meg a régi jelszavát!'
                ]);
            } else {
                $data = User::find(Auth::user()->user_id);
                $data->password = $req->password;
                $data->save();
                Auth::logout();
                return redirect('/')->with([
                    'siker' => 'A jelszava sikeresen megváltozott, kérem lépjen be újra!'
                ]);
            }
        } else {
            return redirect('/newpass')->with([
                'kudarc' => 'Nem megfelelő a régi jelszava!'
            ]);
        }
    }

    public function UpdateName(Request $req){
        if(!Auth::check()){
            return redirect('/bejelentkezes')->with([
                'kudarc' => 'Előbb jelentkezzen be!'
            ]);
        }

        $req->validate([
            'nev' => 'required|min:6|max:255'
        ],[
            'nev.required' => 'Kötelező kitölteni!',
            'nev.min' => 'A név legalább 6 karakter legyen!',
            'nev.max' => 'Túl hosszú a név!'
        ]);

        $user = User::find(Auth::user()->user_id);
        $user->nev = $req->nev;
        $user->save();

        return redirect('/profil')->with([
            'siker' => 'A nevét sikeresen módosította!'
        ]);
    }

    public function UpdatePassword(Request $req){
        if(!Auth::check()){
            return redirect('/bejelentkezes')->with([
                'kudarc' => 'Előbb jelentkezzen be!'
            ]);
        }

        $req->validate([
            'oldpassword'           => 'required',
            'password'              => [ 'required', 'confirmed', Password::min(8)->letters()->numbers()->mixedCase()
                                         ->symbols()
                                       ],
            'password_confirmation' => 'required'
        ],[
            '*.required'    => 'Kötelező kitölteni',
            'password.confirmed' => 'A két jelszó nem egyezik meg!',
            'password.min'       => 'A jelszó legalább 8 karakter legyen!',
            'password.letters'   => 'A jelszónak legalább 1 betűt tartalmaznia kell!',
            'password.numbers'   => 'A jelszónak legalább 1 számot tartalmaznia kell!',
            'password.mixed'     => 'A jelszónak kis- és nagybetűt is tartalmaznia kell!',
            'password.symbols'   => 'A jelszónak legalább egy speciális karaktert kell tartalmaznia!',
            'password.uncompromised' => 'A jelszó adatvédelmi incidensben éreintett, nem biztonságos. Kérem válasszon másikat!'
        ]);

        if(Hash::check($req->oldpassword, Auth::user()->password)){
            if($req->oldpassword == $req->password){
                return redirect('/profil')->with([
                    'kudarc' => 'Nem adhatja meg a régi jelszavát!'
                ]);
            } else {
                $data = User::find(Auth::user()->user_id);
                $data->password = $req->password;
                $data->save();
                return redirect('/profil')->with([
                    'siker' => 'A jelszavát sikeresen módosította!'
                ]);
            }
        } else {
            return redirect('/profil')->with([
                'kudarc' => 'Nem megfelelő a jelenlegi jelszava!'
            ]);
        }
    }

    public function UpdatePhone(Request $req){
        if(!Auth::check()){
            return redirect('/bejelentkezes')->with([
                'kudarc' => 'Előbb jelentkezzen be!'
            ]);
        }

        $req->validate([
            'telefonszam' => [
                'required',
                'regex:/^(\+36|06)\d{9}$/',
                Rule::unique('user', 'telefonszam')->ignore(Auth::user()->user_id, 'user_id')
            ]
        ],[
            'telefonszam.required' => 'Kötelező kitölteni!',
            'telefonszam.regex' => 'Érvényes magyar telefonszámot adjon meg! (06... vagy +36...)',
            'telefonszam.unique' => 'Ez a telefonszám már foglalt, válasszon másikat!'
        ]);

        $user = User::find(Auth::user()->user_id);
        $user->telefonszam = $req->telefonszam;
        $user->save();

        return redirect('/profil')->with([
            'siker' => 'A telefonszámát sikeresen módosította!'
        ]);
    }
}
