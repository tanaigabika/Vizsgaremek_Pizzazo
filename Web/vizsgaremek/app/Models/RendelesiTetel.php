<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Model;

class RendelesiTetel extends Model
{
    protected $table = 'rendelesi_tetelek';
    protected $primaryKey = 'rendelesi_tetel_id';
    public $timestamps = false;

    public function termek()
    {
        return $this->belongsTo(Pizzak::class, 'termek_id', 'pizza_id');
    }
}
