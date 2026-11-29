<?php

namespace Database\Seeders;

use App\Models\Poni;
use Illuminate\Database\Seeder;

class PoniSeeder extends Seeder
{
    public function run(): void
    {
        // Sense propietari: user_id es queda a null
        // create omple sol created_at i updated_at (insert no)
        Poni::create(['nom' => 'Canyella', 'edat' => 5, 'mida' => 'PETIT']);
        Poni::create(['nom' => 'Pinyol', 'edat' => 2, 'mida' => 'MITJA']);
    }
}
