<table border="1">
    <tr>
        <th>Nom</th>
<<<<<<< HEAD
=======
        <th>Edat</th>
        <th>Mida</th>
        <th>Propietari</th>
>>>>>>> e177eb7d203f711e7af22527f29d6c61a62463a8
        <th>Concursos</th>
    </tr>
    @foreach($ponis as $poni)
        <tr>
            <td>{{ $poni->nom }}</td>
<<<<<<< HEAD
            <!-- l'atribut el crea el withCount: relació + _count -->
=======
            <td>{{ $poni->edat }}</td>
            <td>{{ $poni->mida }}</td>
            <td>{{ $poni->user ? $poni->user->name : "De l'hípica" }}</td>
            <!-- concursos_count el crea el withCount del controlador -->
>>>>>>> e177eb7d203f711e7af22527f29d6c61a62463a8
            <td>{{ $poni->concursos_count }}</td>
        </tr>
    @endforeach
</table>
