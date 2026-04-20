<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Model;

class Rendeles extends Model
{
    protected $table = 'rendelesek';
    protected $primaryKey = 'rendeles_id';
    public $timestamps = false;

    public function tetelek()
    {
        return $this->hasMany(RendelesiTetel::class, 'rendeles_id', 'rendeles_id');
    }
}
