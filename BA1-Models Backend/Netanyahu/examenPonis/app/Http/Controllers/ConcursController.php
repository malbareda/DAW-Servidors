<?php

namespace App\Http\Controllers;

use App\Models\Concurs;
use App\Models\Poni;

class ConcursController extends Controller
{
    public function inscriure($idConcurs, $idPoni)
    {
        $concurs = Concurs::findOrFail($idConcurs);
        $poni = Poni::findOrFail($idPoni);

        $jaInscrit = $concurs->ponis()->where('poni_id', $poni->id)->exists();

        if ($poni->edat >= 3 && ! $jaInscrit) {
            // attach afegeix una fila a la taula intermèdia concurs_poni
            $concurs->ponis()->attach($poni->id);
        }

        return redirect()->route('ponis.ranking');
    }
}
