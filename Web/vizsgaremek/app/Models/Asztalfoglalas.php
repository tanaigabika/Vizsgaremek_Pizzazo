<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Model;

class Asztalfoglalas extends Model
{
    protected $table = 'asztalfoglalas';
    protected $primaryKey = 'foglalas_id';
    public $timestamps = false;
}
