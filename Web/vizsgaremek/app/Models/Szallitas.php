<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Model;

class Szallitas extends Model
{
    protected $table = 'szallitas';
    protected $primaryKey = 'szallitas_id';
    public $timestamps = false;

    public function user()
    {
        return $this->belongsTo(User::class, 'felhasznalok_user_id', 'user_id');
    }
}
