<?php

namespace Database\Seeders;

<<<<<<< HEAD
use App\Models\User;
=======
use Illuminate\Database\Console\Seeds\WithoutModelEvents;
>>>>>>> e177eb7d203f711e7af22527f29d6c61a62463a8
use Illuminate\Database\Seeder;

class DatabaseSeeder extends Seeder
{
<<<<<<< HEAD
    public function run(): void
    {
=======
    use WithoutModelEvents;

    /**
     * Seed the application's database.
     */
    public function run(): void
    {
        //els seeders es criden sempre aixi. Users no en necessita: t'hi registres.
>>>>>>> e177eb7d203f711e7af22527f29d6c61a62463a8
        $this->call([
            PoniSeeder::class,
            ConcursSeeder::class,
        ]);
<<<<<<< HEAD

        // NO ho demana l'enunciat (els alumnes es registren), però va bé per provar.
        // Contrasenya: password. El model User ja fa el hash sol.
        User::create(['name' => 'Test User', 'email' => 'test@example.com', 'password' => 'password']);
        User::create(['name' => 'Altre User', 'email' => 'altre@example.com', 'password' => 'password']);
=======
>>>>>>> e177eb7d203f711e7af22527f29d6c61a62463a8
    }
}
