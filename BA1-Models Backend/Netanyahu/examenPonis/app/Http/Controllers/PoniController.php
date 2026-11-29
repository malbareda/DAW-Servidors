<?php

namespace App\Http\Controllers;

use App\Models\Poni;
use App\Models\User;
use Illuminate\Http\Request;

class PoniController extends Controller
{
<<<<<<< HEAD
    // GET /ponis/nou: el formulari
    public function create()
    {
        return view('ponis.nou');
    }

    // POST /ponis/nou: el retorn del formulari
    public function store(Request $request)
    {
        // La validació no és obligatòria si l'enunciat no la demana
        $data = $request->validate([
=======
    public function nou(){
        return view('ponis.nou');//EL FORMULARI
    }

    public function store(Request $request)///EL RETORN DEL FORMULARI, POST
    {
        $data = $request->validate([
            //VALIDACIONS, NO SON NECESSARIES A NO SER QUE HO DEMANI L'ENUNCIAT
>>>>>>> e177eb7d203f711e7af22527f29d6c61a62463a8
            'nom' => 'required|string|max:255',
            'edat' => 'required|integer|min:0',
            'mida' => 'required|in:PETIT,MITJA,GRAN',
        ]);

<<<<<<< HEAD
        // Sense user_id: el poni neix sense propietari
        Poni::create($data);

        return redirect()->route('ponis.index');
    }

    // 1-N: posar la FK user_id al poni
    public function propietari($idPoni, $idUsuari)
    {
        $poni = Poni::findOrFail($idPoni);
        $usuari = User::findOrFail($idUsuari);

        $poni->user_id = $usuari->id; // també val: $poni->user()->associate($usuari);
=======
        //sense propietari: user_id no es posa i queda a null
        Poni::create($data);
        return redirect()->route('ponis.index');
    }

    public function propietari($idPoni, $idUsuari){
        $poni = Poni::findOrFail($idPoni);
        $usuari = User::findOrFail($idUsuari);

        $poni->user_id = $usuari->id;
>>>>>>> e177eb7d203f711e7af22527f29d6c61a62463a8
        $poni->save();

        return redirect()->route('ponis.index');
    }

<<<<<<< HEAD
    // GET /ponis: el where bàsic, només els ponis de 3 anys o més
    public function index()
    {
        $ponis = Poni::where('edat', '>=', 3)->get();

        return view('ponis.index', compact('ponis'));
    }

    // 1-N: treure el propietari és posar la FK a null (per això és nullable a la migració)
    public function alliberar($idPoni)
    {
        $poni = Poni::findOrFail($idPoni);

        $poni->user_id = null; // també val: $poni->user()->dissociate();
        $poni->save();

        return redirect()->route('ponis.index');
    }

    // Modificar un registre sense formulari
    public function aniversari($idPoni)
    {
        $poni = Poni::findOrFail($idPoni);
        $poni->edat = $poni->edat + 1; // també val: $poni->increment('edat');
        $poni->save();

        return redirect()->route('ponis.index');
    }

    public function ranking()
    {
        // withCount afegeix a cada poni l'atribut concursos_count (0 si no en té cap)
        $ponis = Poni::withCount('concursos')
            ->orderByDesc('concursos_count')
            ->get();

        return view('ponis.ranking', compact('ponis'));
    }

    public function meus()
    {
        // Sense middleware: si no hi ha ningú loguejat, auth()->user() és null
        if (auth()->check()) {
            // la relació 1-N des de l'usuari; amb () és una query i hi podem afegir el where
            $ponis = auth()->user()->ponis()->where('mida', 'PETIT')->get();
        } else {
            $ponis = collect(); // llista buida
        }

        // Reutilitzem la vista de l'índex
        return view('ponis.index', compact('ponis'));
=======
    public function index(){
        //where amb un operador: nomes els de 3 anys o mes
        $ponis = Poni::where('edat','>=',3)->get();

        return view('ponis.index',compact('ponis'));
    }

    public function fitxa($idPoni){
        $poni = Poni::findOrFail($idPoni);

        return view('ponis.fitxa',compact('poni'));
    }

    public function aniversari($idPoni){
        $poni = Poni::findOrFail($idPoni);

        $poni->edat = $poni->edat + 1;
        $poni->save();

        return redirect()->route('ponis.fitxa',$poni->id);
    }

    public function ranking(){
        //withCount compta les relacions i crea el camp concursos_count
        $ponis = Poni::withCount('concursos')->orderByDesc('concursos_count')->get();

        return view('ponis.ranking',compact('ponis'));
    }

    public function meus(){
        //si no hi ha ningu loguejat: llista buida (si no, where user_id = null duria els de l'hipica!)
        if(auth()->check()){
            $ponis = Poni::where('user_id',auth()->id())->where('mida','PETIT')->get();
        }else{
            $ponis = collect();
        }

        //reutilitzo la vista index
        return view('ponis.index',compact('ponis'));
>>>>>>> e177eb7d203f711e7af22527f29d6c61a62463a8
    }
}
