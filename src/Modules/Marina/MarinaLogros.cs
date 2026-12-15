using Marina.Logros;

namespace Marina;

/// <summary>
/// Coleccion de logros de la pagina de Marina. Aqui se va rellenando:
/// <list type="number">
///   <item>Para anadir uno, agrega un <see cref="Logro"/> a la lista.</item>
///   <item>Para darlo por conseguido, pon <c>Conseguido: true</c>; si quieres que se vea la fecha, anade tambien <c>Desbloqueo</c>.</item>
///   <item>Si le pones solo <c>Desbloqueo</c> con una fecha futura, se desbloquea solo cuando llegue (y sale un aviso y, al desbloquearse, la insignia NEW hasta que se pulsa). Asi estan Sobrevivir a Oporto (6 de diciembre), ¿Una segunda vez? (6 de diciembre, a la hora de la cita) y Héctor en Galicia (7 de diciembre): empiezan a las 00:00 de su dia, hora de la peninsula.</item>
///   <item>Los iconos son clases de Font Awesome 5 gratuito (<c>fa-heart</c>, <c>fa-star</c>, <c>fa-music</c>...).</item>
///   <item>Con <c>Nuevo: true</c> sale una insignia NEW hasta que se pulsa el logro; con <c>Rareza:</c> lo cambias de categoria (Comun, Raro, Epico, Legendario, o Frikada y Hyrox, que son categorias aparte); con <c>Efecto:</c> eliges la animacion que sale al pulsar el logro: Verduras, Palabras, Sueno, Tiempo, Corazones, Estrellas, Notas, Flashes, Titanes, JuegosDeMesa, Consola, Elogio, Millon, Enfado, Adulta, Obras, Entreno, Rioja, Reencuentro o Confeti (por defecto).</item>
/// </list>
/// </summary>
internal static class MarinaLogros
{
    public static readonly IReadOnlyList<Logro> Todos =
    [
        new("Cocineros en apuros", "Primera partida de Overcooked.", "fa-utensils",
            Conseguido: true, Desbloqueo: new(2026, 11, 24, 12, 0, 0, TimeSpan.FromHours(1)), Efecto: EfectoLogro.Verduras),

        new("Cocinero enfadado", "Increpar en el Overcooked.", "fa-angry",
            Conseguido: true, Efecto: EfectoLogro.Enfado),

        new("Subdelegada de inglés", "Subdelegada de la clase de inglés.", "fa-chalkboard-teacher",
            Conseguido: true, Efecto: EfectoLogro.Palabras, Rareza: Rareza.Raro,
            Comentario: "Solo tu hermana y tú tenéis este logro."),

        new("Héctor en Galicia", "¿Cómo llegué aquí?", "fa-map-marked-alt",
            Desbloqueo: new(2026, 12, 7, 0, 0, 0, TimeSpan.FromHours(1)),
            Efecto: EfectoLogro.Estrellas, Rareza: Rareza.Raro, Pista: "¿Cómo llegué aquí?",
            Imagen: "_content/Marina/logros/hector-en-galicia.webp"),

        new("Hyrox", "Ver a Marina en Hyrox.", "fa-dumbbell",
            Conseguido: true, Efecto: EfectoLogro.Flashes, Rareza: Rareza.Hyrox, Nuevo: true,
            Imagen: "_content/Marina/logros/hyrox.webp"),

        new("Acero para barcos", "Entrenar duro para la competición.", "fa-anchor",
            Conseguido: true, Efecto: EfectoLogro.Entreno, Rareza: Rareza.Hyrox, Nuevo: true,
            Imagen: "_content/Marina/logros/acero-para-barcos.webp"),

        new("Primera cosa positiva", "Hacer un cumplido.", "fa-smile-beam",
            Conseguido: true, Efecto: EfectoLogro.Elogio, Rareza: Rareza.Raro,
            Imagen: "_content/Marina/logros/primera-cosa-positiva.webp"),

        new("Dormirse en una conversación", "Quedarse dormida mientras hablábamos.", "fa-bed",
            Conseguido: true, Desbloqueo: new(2026, 11, 25, 12, 0, 0, TimeSpan.FromHours(1)), Efecto: EfectoLogro.Sueno),

        new("Sobrevivir a Oporto", "Sobrevivir a Oporto.", "fa-car-crash",
            Desbloqueo: new(2026, 12, 6, 0, 0, 0, TimeSpan.FromHours(1)), Pista: "Sobrevivir a Oporto.",
            Imagen: "_content/Marina/logros/sobrevivir-a-oporto.webp"),

        new("Paseo por el mar", "Caminar junto al agua, sin prisa y sin mirar el reloj.", "fa-umbrella-beach",
            Conseguido: true, Efecto: EfectoLogro.Estrellas, Nuevo: true,
            Imagen: "_content/Marina/logros/paseo-por-el-mar.webp"),

        new("Reformas a lo bestia", "Tirar de martillo y gafas de protección para dejar el piso a punto.", "fa-hammer",
            Conseguido: true, Efecto: EfectoLogro.Obras, Nuevo: true,
            Imagen: "_content/Marina/logros/reformas-a-lo-bestia.webp"),

        new("Taladro en mano", "Remangarse y ponerse manos a la obra con las herramientas.", "fa-tools",
            Conseguido: true, Efecto: EfectoLogro.Obras, Nuevo: true,
            Imagen: "_content/Marina/logros/taladro-en-mano.webp"),

        new("Técnico de sistemas", "Programa y ejecuta tu primera función de PowerShell.", "fa-skull-crossbones",
            Conseguido: true, Efecto: EfectoLogro.Consola),

        new("Adulta funcional", "Cumplir con tus obligaciones de adulta.", "fa-user-check",
            Conseguido: true, Efecto: EfectoLogro.Adulta,
            Imagen: "_content/Marina/logros/adulta-funcional.webp"),

        new("Albañil", "Empezaste a gestionar cosas del piso.", "fa-hard-hat",
            Conseguido: true, Efecto: EfectoLogro.Obras,
            Imagen: "_content/Marina/logros/albanil.webp"),

        new("Marina en La Rioja", "Visitar Logroño.", "fa-map-marker-alt",
            Conseguido: true, Efecto: EfectoLogro.Rioja, Rareza: Rareza.Raro,
            Imagen: "_content/Marina/logros/visita-logrono.webp"),

        new("AOT", "Ver Attack on Titan.", "fa-tv",
            Conseguido: true, Desbloqueo: new(2026, 11, 23, 12, 0, 0, TimeSpan.FromHours(1)), Efecto: EfectoLogro.Titanes,
            Rareza: Rareza.Frikada),

        new("1ª temporada de AOT", "Completaste la primera temporada de Attack on Titan.", "fa-play-circle",
            Efecto: EfectoLogro.Titanes, Rareza: Rareza.Frikada, Pista: "Completar la primera temporada de Attack on Titan."),

        new("Jugar a juegos de mesa", "Echar una partida a un juego de mesa.", "fa-dice",
            Conseguido: true, Efecto: EfectoLogro.JuegosDeMesa, Rareza: Rareza.Frikada),

        new("Terminar AOT", "Terminar Attack on Titan.", "fa-flag-checkered",
            Efecto: EfectoLogro.Titanes, Rareza: Rareza.Frikada, Pista: "Terminar Attack on Titan."),

        new("¿Una segunda vez?", "Llegó el 6 de diciembre.", "fa-calendar-check",
            Desbloqueo: new DateTimeOffset(2026, 12, 6, 23, 0, 0, TimeSpan.FromHours(1)), Efecto: EfectoLogro.Reencuentro, Rareza: Rareza.Legendario,
            Imagen: "_content/Marina/logros/juntos.jpg", Pista: "Volver a vernos."),

        // Programado: se desbloquea solo el 7 de diciembre a las 00:00 (hora de la peninsula) y sale con la insignia NEW.
        new("Un mes", "Un mes de conocernos.", "fa-heart",
            Desbloqueo: new(2026, 12, 7, 0, 0, 0, TimeSpan.FromHours(1)), Efecto: EfectoLogro.Corazones, Rareza: Rareza.Epico,
            Imagen: "_content/Marina/logros/mes.jpg", Pista: "Un mes después de conocernos."),

        // Bloqueados: sin Conseguido ni Desbloqueo, se quedan con candado hasta que se pongan a mano.
        new("Imán de A Coruña", "Conseguir el imán de A Coruña para la nevera.", "fa-magnet",
            Efecto: EfectoLogro.Estrellas, Rareza: Rareza.Frikada, Pista: "Conseguir un imán de A Coruña."),

        new("Espíritu navideño", "Marina hizo o dijo algo muy navideño.", "fa-tree",
            Efecto: EfectoLogro.Estrellas, Rareza: Rareza.Raro, Pista: "Que Marina diga o haga algo navideño."),

        new("Tercera vez", "¿Habrá una tercera?", "fa-redo",
            Efecto: EfectoLogro.Reencuentro, Rareza: Rareza.Legendario, Pista: "¿Habrá una tercera?")
    ];
}
