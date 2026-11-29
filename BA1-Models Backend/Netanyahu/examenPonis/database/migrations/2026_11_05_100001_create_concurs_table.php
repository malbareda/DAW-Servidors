<?php

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

return new class extends Migration
{
    public function up(): void
    {
        // "php artisan make:model Concurs -m" ja crea la taula amb el nom "concurs"
        // (Laravel no sap pluralitzar-ho). La deixem així i no cal tocar el model.
        Schema::create('concurs', function (Blueprint $table) {
            $table->id();
            $table->string('nom');
            $table->date('data');
            $table->timestamps();
        });

        // Taula intermèdia N-N: noms en singular i en ordre alfabètic
        Schema::create('concurs_poni', function (Blueprint $table) {
            $table->id();
            $table->foreignId('concurs_id')->constrained('concurs')->cascadeOnDelete();
            $table->foreignId('poni_id')->constrained('ponis')->cascadeOnDelete();
            $table->timestamps();
        });
    }

    public function down(): void
    {
        // Primer la intermèdia, que té FK cap a concurs
        Schema::dropIfExists('concurs_poni');
        Schema::dropIfExists('concurs');
    }
};
