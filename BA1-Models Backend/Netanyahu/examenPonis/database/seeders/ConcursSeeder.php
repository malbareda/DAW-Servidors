<?php

namespace Database\Seeders;

use App\Models\Concurs;
use Illuminate\Database\Seeder;

class ConcursSeeder extends Seeder
{
    public function run(): void
    {
        Concurs::create(['nom' => 'Trofeu de Sant Jordi', 'data' => '2027-04-23']);
        Concurs::create(['nom' => 'Copa del Vallès', 'data' => '2027-06-12']);
    }
}
