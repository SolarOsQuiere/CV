using Marina.Planes;

namespace Marina;

/// <summary>
/// Coleccion de planes pendientes de la pagina de Marina: los papelitos de la bolsa. Aqui se va rellenando:
/// <list type="number">
///   <item>Para anadir uno, agrega un <see cref="Plan"/> a la lista.</item>
///   <item>Cuando se haga, pon <c>Hecho: true</c> y deja de salir de la bolsa (sin borrarlo, para no perder el recuerdo).</item>
///   <item>Los iconos son clases de Font Awesome 5 gratuito (<c>fa-utensils</c>, <c>fa-film</c>, <c>fa-plane</c>...).</item>
/// </list>
/// </summary>
internal static class MarinaPlanes
{
    public static readonly IReadOnlyList<Plan> Todos =
    [
        new("Paseo por el mar", "Caminar junto al agua, sin prisa y sin mirar el reloj.",
            "fa-umbrella-beach", "Calle", Hecho: true, Imagen: "_content/Marina/planes/paseo-por-el-mar.webp"),
        new("Salir a correr", "Ponernos las zapatillas y salir a correr juntos.",
            "fa-running", "Calle"),
        new("Día de hacer el vago en casa", "Sofá, manta y cero obligaciones durante todo el día.",
            "fa-couch", "Casa", Hecho: true, Imagen: "_content/Marina/planes/dia-de-hacer-el-vago.webp"),
        new("Ver Attack on Titan", "Empezar la serie y ver unos cuantos capítulos seguidos.",
            "fa-tv", "Casa"),
        new("Cena de ir elegantes", "Arreglarnos como para una gran ocasión y salir a cenar.",
            "fa-wine-glass-alt", "Comida"),
        new("Ver competición Hyrox", "Ir a ver una competición de Hyrox y animar a los que compiten.",
            "fa-dumbbell", "Deporte", Hecho: true, Imagen: "_content/Marina/planes/ver-competicion-hyrox.webp"),
        new("Día de monte", "Subir al monte, respirar aire limpio y disfrutar de las vistas.",
            "fa-mountain", "Calle", Hecho: true, Imagen: "_content/Marina/planes/dia-de-monte.webp"),
        new("Laurear", "Salir de bares con la gente, sin rumbo y sin prisa.",
            "fa-beer", "Calle", Hecho: true, Imagen: "_content/Marina/planes/laurear.webp"),
        new("Esquiar", "Pasar un día en la nieve y atrevernos con las pistas.",
            "fa-skiing", "Deporte"),
        new("Patinaje sobre hielo", "Calzarnos los patines y echarnos unas vueltas en la pista de hielo.",
            "fa-skating", "Deporte")
    ];
}
