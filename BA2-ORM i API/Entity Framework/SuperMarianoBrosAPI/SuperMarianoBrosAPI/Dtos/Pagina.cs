namespace SuperMarianoBros;

//PAGINACION: en lugar de devolver 10.000 goombas, devolvemos un trozo (una pagina)
//y le decimos al cliente cuantos hay en total, para que sepa cuantas paginas hay.
//<T> = sirve para cualquier tipo: Pagina<Goomba>, Pagina<Castillo>...
//
//Sale asi en el JSON:
//{ "numPagina": 1, "mida": 2, "total": 4, "elementos": [ ... ] }
public record Pagina<T>(int NumPagina, int Mida, int Total, List<T> Elementos);
