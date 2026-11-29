<?php

namespace App\Models;

// use Illuminate\Contracts\Auth\MustVerifyEmail;
use Database\Factories\UserFactory;
use Illuminate\Database\Eloquent\Attributes\Fillable;
use Illuminate\Database\Eloquent\Attributes\Hidden;
use Illuminate\Database\Eloquent\Factories\HasFactory;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Foundation\Auth\User as Authenticatable;
use Illuminate\Notifications\Notifiable;

#[Fillable(['name', 'email', 'password'])]
#[Hidden(['password', 'remember_token'])]
class User extends Authenticatable
{
    /** @use HasFactory<UserFactory> */
    use HasFactory, Notifiable;

    /**
     * Get the attributes that should be cast.
     *
     * @return array<string, string>
     */
    protected function casts(): array
    {
        return [
            'email_verified_at' => 'datetime',
            'password' => 'hashed',
        ];
    }

<<<<<<< HEAD
    // Aprofitem el model User que ja existeix, només hi afegim la relació
    // 1-N: un usuari és propietari de molts ponis (sóc l'1)
=======
    //APROVECHO EL MODELO User QUE YA EXISTE, solo le añado la relacion
    //un usuario tiene muchos ponis (soy el 1)
>>>>>>> e177eb7d203f711e7af22527f29d6c61a62463a8
    public function ponis(): HasMany
    {
        return $this->hasMany(Poni::class);
    }
}
