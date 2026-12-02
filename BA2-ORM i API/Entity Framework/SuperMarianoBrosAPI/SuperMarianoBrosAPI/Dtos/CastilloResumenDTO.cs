namespace SuperMarianoBros;

//DTO DE SALIDA: lo que devolvemos al cliente en lugar del modelo.
//Para que sirve?
//  - Mezcla datos de varias tablas (el nombre del rey esta en la tabla Rey)
//  - Tiene campos CALCULADOS que no son columnas (numero de goombas, altura media)
//  - Sale exactamente lo que queremos, ni media BD ni bucles
//
//Un "record" es una clase cortita: los parametros son las propiedades.
public record CastilloResumenDTO(
    int CastilloID,
    string Nombre,
    string NombreRey,
    int NumGoombas,
    double AlturaMedia);
