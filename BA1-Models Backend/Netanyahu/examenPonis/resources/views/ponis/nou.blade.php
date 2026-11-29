<form action="{{ route('ponis.store') }}" method="POST">
    <!-- Sempre cal el token CSRF -->
    @csrf

    <p>
        <label>Nom:</label><br>
        <input type="text" name="nom">
    </p>
    <p>
        <label>Edat:</label><br>
        <input type="number" name="edat" min="0">
    </p>
    <p>
        <label>Mida:</label><br>
        <!-- Els mateixos valors que l'enum de la migració -->
        <select name="mida">
            <option value="PETIT">PETIT</option>
            <option value="MITJA">MITJA</option>
            <option value="GRAN">GRAN</option>
        </select>
    </p>
    <p>
        <button type="submit">Send</button>
    </p>
</form>
