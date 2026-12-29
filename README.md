# Escaños y Arrumacos

Novela visual de romance y parodia política absurda, con minijuegos, para Windows.

![Pantalla de título](captura.png)

> **Aviso: esto es una parodia.** Es una obra de ficción humorística. Todos los diálogos, situaciones y romances son inventados. Ninguna persona real ha dicho ni hecho nada de lo que aparece aquí, ni ha participado en el juego ni lo respalda. Los personajes son caricaturas animales, todas adultas.

## Jugar

Descarga `EscanosYArrumacos.exe` y ábrelo con doble clic. No hay que instalar nada: usa .NET Framework 4.8, que ya viene con Windows 10 y 11.

El programa no está firmado, así que Windows puede avisar de que es de un editor desconocido.

## Qué incluye

- 11 personajes. Eliges con quién juegas y a quién enamoras.
- Prólogo, cinco capítulos y un combate final.
- Cinco minijuegos: debate, baile, cañas, sigilo y combate por oleadas.
- Tres finales por pareja: romántico, amistad y calabazas.
- Guardado automático, 6 ranuras y galería de finales.

## Controles

| Dónde | Controles |
| --- | --- |
| Historia | Clic o espacio para avanzar, 1-3 para elegir, Ctrl para ir rápido, Esc para el menú |
| Minijuegos | Cada uno explica los suyos antes de empezar |
| Combate final | E o clic derecho: ataque especial de tu pareja, con 7 corazones o más |
| Siempre | F11: pantalla completa |

Las partidas se guardan en `%APPDATA%\EscanosYArrumacos`.

## Compilar

Está escrito en C# con WPF y no tiene dependencias. Se compila con el compilador que ya trae Windows:

```powershell
powershell -ExecutionPolicy Bypass -File .\compilar.ps1
```

Los diálogos están en `src/textos`. Tras cambiarlos, esta orden los revisa y deja el resultado en `pruebas\textos.log`:

```powershell
.\EscanosYArrumacos.exe --textos pruebas
```
