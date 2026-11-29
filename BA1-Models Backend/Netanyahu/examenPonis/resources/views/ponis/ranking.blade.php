<table border="1">
    <tr>
        <th>Nom</th>
        <th>Concursos</th>
    </tr>
    @foreach($ponis as $poni)
        <tr>
            <td>{{ $poni->nom }}</td>
            <!-- l'atribut el crea el withCount: relació + _count -->
            <td>{{ $poni->concursos_count }}</td>
        </tr>
    @endforeach
</table>
