<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Model;
use Illuminate\Database\Eloquent\Relations\BelongsToMany;

class Concurs extends Model
{
    protected $fillable = ['nom', 'data'];

    protected $casts = [
        'data' => 'date',
    ];

    // N-N: belongsToMany als dos costats
    public function ponis(): BelongsToMany
    {
        return $this->belongsToMany(Poni::class);
    }
}
