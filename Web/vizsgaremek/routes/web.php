<?php

use Illuminate\Support\Facades\Route;
use App\Http\Controllers\PostController;
use App\Http\Controllers\UserController;
use App\Http\Controllers\CartController;
use App\Http\Controllers\AsztalController;

#Főoldal
Route::view ('/', 'welcome');
Route::get ('/etlap', [PostController::class, 'Etlap']);

#Rólunk
Route::get ('/rolunk', [PostController::class, 'Rolunk']);

#GYIK
Route::get ('/gyik', [PostController::class, 'Gyik']);

#Route::get('/regisztracio', function () {
#    return view('reg');                ?????????????
#})->name('reg');

Route::get('/regisztracio', [UserController::class, 'reg']);
Route::post('/regisztracio', [UserController::class, 'RegButton']);

Route::get('/bejelentkezes', [UserController::class, 'login']);
Route::post('/bejelentkezes', [UserController::class, 'LoginButton']);

Route::get('/kijelentkezes', [UserController::class, 'Logout']);

#Profil
Route::get('/profil', [UserController::class, 'Profil']);
Route::post('/profil/nev', [UserController::class, 'UpdateName']);
Route::post('/profil/jelszo', [UserController::class, 'UpdatePassword']);
Route::post('/profil/telefonszam', [UserController::class, 'UpdatePhone']);

#Kosár
Route::get('/kosar/adatok', [CartController::class, 'adatok']);
Route::post('/kosar/hozzaad', [CartController::class, 'hozzaad']);
Route::post('/kosar/csokkent', [CartController::class, 'csokkent']);
Route::post('/kosar/torol', [CartController::class, 'torol']);
Route::post('/kosar/ures', [CartController::class, 'ures']);
Route::post('/rendeles/lead', [CartController::class, 'rendeles']);
Route::get('/rendeles/previous-addresses', [CartController::class, 'previousAddresses']);

#Asztalfoglalás
Route::post('/foglalas/lead', [AsztalController::class, 'lead']);
