<table border="1">
    <tr>
        <th>ID</th>
        <th>Nom</th>
        <th>Edat</th>
        <th>Mida</th>
        <th>Propietari</th>
    </tr>
    @foreach($ponis as $poni)
        <tr>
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
        </tr>
    @endforeach
</table>
