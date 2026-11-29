<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Model;
use Illuminate\Database\Eloquent\Relations\BelongsToMany;

class Concurs extends Model
{
<<<<<<< HEAD
    protected $fillable = ['nom', 'data'];
=======
    //el plural de concurs no es regular: li dic el nom de la taula
    protected $table = 'concursos';

    protected $fillable = ['nom','data'];
>>>>>>> e177eb7d203f711e7af22527f29d6c61a62463a8

    protected $casts = [
        'data' => 'date',
    ];

<<<<<<< HEAD
    // N-N: belongsToMany als dos costats
    public function ponis(): BelongsToMany
    {
=======
    public function ponis(): BelongsToMany
    {
        //N-N es belongsToMany EN AMBDOS COSTATS
>>>>>>> e177eb7d203f711e7af22527f29d6c61a62463a8
        return $this->belongsToMany(Poni::class);
    }
}
