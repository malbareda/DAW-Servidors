<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Model;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\BelongsToMany;

class Poni extends Model
{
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
        return $this->belongsToMany(Concurs::class);
    }
}
