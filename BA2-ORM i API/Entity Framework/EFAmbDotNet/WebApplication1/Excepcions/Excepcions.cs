namespace WebApplication1;

// ============================================================
// EXCEPCIONS PRÒPIES
// ============================================================
// Els serveis no saben res d'HTTP: quan alguna cosa va malament, llancen una
// d'aquestes excepcions amb un missatge per a l'usuari. Cada funció del controlador
// les captura i respon el codi HTTP que toca amb Problem(...).
//
// Totes hereten d'EscolaException: un programa de consola les pot capturar totes juntes.

public abstract class EscolaException(string missatge) : Exception(missatge);

// → 404: un id que no existeix
public class NoTrobatException(string missatge) : EscolaException(missatge);

// → 409: l'estat actual ho impedeix (duplicat, curs amb mòduls...)
public class ConflicteException(string missatge) : EscolaException(missatge);
