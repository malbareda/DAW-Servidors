<?php

namespace Database\Seeders;

use App\Models\Concurs;
use Illuminate\Database\Seeder;

class ConcursSeeder extends Seeder
{
<<<<<<< HEAD
    public function run(): void
    {
        Concurs::create(['nom' => 'Trofeu de Sant Jordi', 'data' => '2027-04-23']);
        Concurs::create(['nom' => 'Copa del Vallès', 'data' => '2027-06-12']);
=======
    /**
     * Run the database seeds.
     */
    public function run(): void
    {
        Concurs::insert([
            ['nom' => 'Concurs de Primavera', 'data' => '2026-04-12', 'created_at' => now(), 'updated_at' => now()],
            ['nom' => 'Copa de Nadal', 'data' => '2026-12-20', 'created_at' => now(), 'updated_at' => now()],
        ]);
>>>>>>> e177eb7d203f711e7af22527f29d6c61a62463a8
    }
}
