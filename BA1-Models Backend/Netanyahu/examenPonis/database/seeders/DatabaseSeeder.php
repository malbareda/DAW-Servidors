<?php

namespace Database\Seeders;

use App\Models\User;
use Illuminate\Database\Seeder;

class DatabaseSeeder extends Seeder
{
    public function run(): void
    {
        $this->call([
            PoniSeeder::class,
            ConcursSeeder::class,
        ]);

        // NO ho demana l'enunciat (els alumnes es registren), però va bé per provar.
        // Contrasenya: password. El model User ja fa el hash sol.
        User::create(['name' => 'Test User', 'email' => 'test@example.com', 'password' => 'password']);
        User::create(['name' => 'Altre User', 'email' => 'altre@example.com', 'password' => 'password']);
    }
}
