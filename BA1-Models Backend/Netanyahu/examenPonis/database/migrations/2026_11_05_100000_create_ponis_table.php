<?php

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

return new class extends Migration
{
    public function up(): void
    {
        Schema::create('ponis', function (Blueprint $table) {
            $table->id();
            $table->string('nom');
            $table->integer('edat');
            $table->enum('mida', ['PETIT', 'MITJA', 'GRAN']);
            // 1-N amb users: la FK va al costat N (el poni).
            // nullable perquè un poni pot no tenir propietari (és de l'hípica).
            // nullOnDelete: si s'esborra l'usuari, el poni torna a ser de l'hípica.
            $table->foreignId('user_id')->nullable()->constrained('users')->nullOnDelete();
            $table->timestamps();
        });
    }

    public function down(): void
    {
        Schema::dropIfExists('ponis');
    }
};
