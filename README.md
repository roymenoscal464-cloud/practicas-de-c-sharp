# Ruta C#

Juego de práctica de C# con 6.144 variantes de ejercicios, 10 retos por partida, comodines y repaso de errores. El historial de preguntas se guarda en el navegador.

## Probar el juego

Abre `index.html` en el navegador. Conserva los archivos HTML, CSS y JavaScript en la misma carpeta.

## Publicar en GitHub Pages

1. Extrae el ZIP y sube su contenido a la raíz del repositorio.
2. En **Settings → Pages**, selecciona **Deploy from a branch**.
3. Selecciona la rama **main** (o la rama donde subiste los archivos) y la carpeta **/(root)**. Guarda los cambios.

## Regenerar el banco

Desde la raíz, con el SDK de .NET 10 o posterior:

```sh
dotnet run --file src/GenerarRetos.cs -- bank.js
```

La web ya incluye el banco generado. No requiere compilar C# para publicarla ni jugar.
