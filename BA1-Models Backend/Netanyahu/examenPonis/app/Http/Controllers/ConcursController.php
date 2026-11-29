<?php

namespace App\Http\Controllers;

use App\Models\Concurs;
use App\Models\Poni;
<<<<<<< HEAD

class ConcursController extends Controller
{
    public function inscriure($idConcurs, $idPoni)
    {
        $concurs = Concurs::findOrFail($idConcurs);
        $poni = Poni::findOrFail($idPoni);

        $jaInscrit = $concurs->ponis()->where('poni_id', $poni->id)->exists();

        if ($poni->edat >= 3 && ! $jaInscrit) {
            // attach afegeix una fila a la taula intermèdia concurs_poni
=======
use Illuminate\Http\Request;

class ConcursController extends Controller
{
    public function inscriure($idConcurs, $idPoni){
        $concurs = Concurs::findOrFail($idConcurs);
        $poni = Poni::findOrFail($idPoni);

        //nomes si te 3 anys o mes i no hi estava inscrit; si no, no fa res
        if($poni->edat >= 3 && !$concurs->ponis->contains($poni->id)){
            //attach serveix per linkar dos elements relacionats amb una N-N
            //(es a dir, posar una fila a la taula intermitja concurs_poni)
>>>>>>> e177eb7d203f711e7af22527f29d6c61a62463a8
            $concurs->ponis()->attach($poni->id);
        }

        return redirect()->route('ponis.ranking');
    }
}
