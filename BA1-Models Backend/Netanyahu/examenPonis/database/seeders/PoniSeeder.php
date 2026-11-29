<?php

namespace Database\Seeders;

use App\Models\Poni;
use Illuminate\Database\Seeder;

class PoniSeeder extends Seeder
{
<<<<<<< HEAD
    public function run(): void
    {
        // Sense propietari: user_id es queda a null
        // create omple sol created_at i updated_at (insert no)
        Poni::create(['nom' => 'Canyella', 'edat' => 5, 'mida' => 'PETIT']);
        Poni::create(['nom' => 'Pinyol', 'edat' => 2, 'mida' => 'MITJA']);
=======
    /**
     * Run the database seeds.
     */
    public function run(): void
    {
        //INSERT DE GOLPE, com cal posar created_at i updated_at a ma
        //(insert no els posa sol, create si). Sense user_id: son de l'hipica.
        Poni::insert([
            ['nom' => 'Estrella', 'edat' => 5, 'mida' => 'MITJA', 'created_at' => now(), 'updated_at' => now()],
            ['nom' => 'Pinxo', 'edat' => 2, 'mida' => 'PETIT', 'created_at' => now(), 'updated_at' => now()],
        ]);
>>>>>>> e177eb7d203f711e7af22527f29d6c61a62463a8
    }
}
