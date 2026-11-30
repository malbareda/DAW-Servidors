namespace WebApplication1;

// ============================================================
// EXCEPCIONS PRÒPIES
// ============================================================
// Els serveis no saben res d'HTTP: quan alguna cosa va malament, llancen una
// d'aquestes excepcions. El GestorExcepcions (un sol lloc) les converteix en
// el codi HTTP que toca. Així els controladors no necessiten cap try/catch.
//
// Totes hereten d'EscolaException: un programa de consola les pot capturar totes juntes.

public abstract class EscolaException(string missatge) : Exception(missatge);

// 404: un id que no existeix
public class NoTrobatException(string missatge) : EscolaException(missatge);

// 409: l'estat actual ho impedeix (duplicat, curs amb mòduls...)
public class ConflicteException(string missatge) : EscolaException(missatge);

// 400: dades que han passat la validació del DTO però no tenen sentit
public class DadesInvalidesException(string missatge) : EscolaException(missatge);

// 401: falta la capçalera X-Professor-Id o el professor no existeix
public class NoIdentificatException(string missatge) : EscolaException(missatge);
