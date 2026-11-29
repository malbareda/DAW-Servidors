<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Model;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\BelongsToMany;

class Poni extends Model
{
<<<<<<< HEAD
    // La FK també és fillable
    protected $fillable = ['nom', 'edat', 'mida', 'user_id'];

    // 1-N: el poni és d'un usuari (sóc la N)
    public function user(): BelongsTo
    {
        return $this->belongsTo(User::class);
    }

    // N-N: belongsToMany als dos costats
    public function concursos(): BelongsToMany
    {
=======
    //LES VARIABLES QUE HAS CREAT A LA MIGRACIO (la FK tambe)
    protected $fillable = ['nom','edat','mida','user_id'];

    //PONI TE UN PROPIETARI (soc la N, per aixo tinc la FK). Pot ser null.
    public function user(): BelongsTo
    {
        //belongsTo  1-N (soc la N) o 1-1 (soc el passiu)
        return $this->belongsTo(User::class);
    }

    public function concursos(): BelongsToMany
    {
        //N-N es belongsToMany EN AMBDOS COSTATS
>>>>>>> e177eb7d203f711e7af22527f29d6c61a62463a8
        return $this->belongsToMany(Concurs::class);
    }
}
