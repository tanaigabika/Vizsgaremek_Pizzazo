<?php

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

return new class extends Migration
{
    public function up(): void
    {
        // Oszlopok hozzáadása a pizzak táblához
        Schema::table('pizzak', function (Blueprint $table) {
            $table->integer('ar')->nullable()->after('leiras');
            $table->string('termek_tipus')->default('pizza')->after('ar');
        });

        // Desszertek átmozgatása a pizzak táblába
        DB::statement("
            INSERT INTO pizzak (pizza_neve, leiras, ar, termek_tipus)
            SELECT desszert_neve, leiras, ar, 'desszert' FROM desszertek
        ");

        // Üdítők átmozgatása a pizzak táblába
        DB::statement("
            INSERT INTO pizzak (pizza_neve, leiras, ar, termek_tipus)
            SELECT udito_neve, leiras, ar, 'udito' FROM uditok
        ");
    }

    public function down(): void
    {
        // Az átmozgatott adatok eltávolítása
        DB::statement("DELETE FROM pizzak WHERE termek_tipus IN ('desszert', 'udito')");
        
        // Az oszlopok eltávolítása
        Schema::table('pizzak', function (Blueprint $table) {
            $table->dropColumn(['ar', 'termek_tipus']);
        });
    }
};
