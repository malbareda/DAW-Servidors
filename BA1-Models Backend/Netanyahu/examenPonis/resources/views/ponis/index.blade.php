<table border="1">
    <tr>
<<<<<<< HEAD
        <th>ID</th>
=======
>>>>>>> e177eb7d203f711e7af22527f29d6c61a62463a8
        <th>Nom</th>
        <th>Edat</th>
        <th>Mida</th>
        <th>Propietari</th>
    </tr>
    @foreach($ponis as $poni)
        <tr>
<<<<<<< HEAD
            <td>{{ $poni->id }}</td>
            <td>{{ $poni->nom }}</td>
            <td>{{ $poni->edat }}</td>
            <td>{{ $poni->mida }}</td>
            <!-- $poni->user és null si no té propietari -->
            @if($poni->user)
                <td>{{ $poni->user->name }}</td>
            @else
                <td>De l'hípica</td>
            @endif
=======
            <td>{{ $poni->nom }}</td>
            <td>{{ $poni->edat }}</td>
            <td>{{ $poni->mida }}</td>
            <!-- si no te propietari: el de l'hipica -->
            <td>{{ $poni->user ? $poni->user->name : "De l'hípica" }}</td>
>>>>>>> e177eb7d203f711e7af22527f29d6c61a62463a8
        </tr>
    @endforeach
</table>
