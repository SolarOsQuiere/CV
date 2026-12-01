// Acelera las animaciones CSS que estan en marcha dentro de un elemento (p. ej. la foto de un logro imprimiendose).
// Cambia la velocidad de reproduccion sin reiniciarlas, asi se ve como si se adelantaran, no como un salto.
// Las animaciones infinitas (el balanceo de la foto) se dejan como estan.
export function acelerar(elemento, velocidad) {
    if (!elemento) {
        return;
    }

    for (const animacion of elemento.getAnimations({ subtree: true })) {
        if (animacion.effect?.getComputedTiming().iterations === Infinity) {
            continue;
        }

        try {
            animacion.updatePlaybackRate(velocidad);
        } catch {
            // Ya habia terminado.
        }
    }
}
