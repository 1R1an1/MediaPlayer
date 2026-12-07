# MediaPlayer

[![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
![Platform](https://img.shields.io/badge/platform-Linux-lightgrey)
[![Last Commit](https://img.shields.io/github/last-commit/1R1an1/MediaPlayer)](https://github.com/1R1an1/MediaPlayer/commits/master/)
[![Repo Stars](https://img.shields.io/github/stars/1R1an1/MediaPlayer?style=social)](https://github.com/1R1an1/MediaPlayer)

[English](README.md) | **Español**

Reproductor de video nativo para Linux, construido con Avalonia UI y libmpv.
Controles en tema oscuro sobre el reproductor, integración con el escritorio vía MPRIS2 (GNOME, KDE, etc), y atajos de teclado estilo mpv.

---

## Capturas

### Reproductor

![Reproductor](screenshots/player.jpg)

### Playlist

![Playlist](screenshots/playlist.jpg)

---

## Formatos soportados

- Video: `.mp4` `.mkv` `.webm` `.avi` `.mov` `.m4v` `.wmv`
- Audio: `.m4a` `.m4b` `.mka` `.wma` `.mp3` `.flac` `.ogg` `.opus`
- Playlist: `.m3u` `.m3u8`

---

## Requisitos

| Requisito         | Detalle                              |
| ----------------- | ------------------------------------ |
| .NET SDK          | **10.0+**                            |
| Sistema operativo | Linux                                |
| libmpv            | `libmpv2`                            |
| ffmpeg / ffprobe  | Para extracción de covers y duración |

---

## Instalación

```bash
curl -fsSL https://raw.githubusercontent.com/1R1an1/MediaPlayer/master/setup | bash
```

Uso:

```bash
mp                              # Abre la GUI
mp video.mkv ~/carpeta          # Abre la app con los archivos/carpetas seleccionados, o con una playlist 
mp --nogui                      # Utiliza la TUI basica en lugar de la GUI
mp --tui                        # Utiliza la TUI completa en lugar de la GUI
```

Si no se pasan archivos/carpetas por argumentos, se restaura el último estado utilizado (últimos archivos abiertos, posición de reproducción, volumen, etc).

La TUI basica se activa automáticamente si no hay un `DISPLAY` disponible (sesiones SSH, terminales headless).

<details><summary>Instalación manual</summary>

Como el repositorio incluye los submodulos [SharpUtils](https://github.com/1R1an1/SharpUtils) y [TermFlow.Net](https://github.com/1R1an1/TermFlow.Net), se necesita inicializarlos.

Clonar con `--recursive`:

```bash
git clone --recursive https://github.com/1R1an1/MediaPlayer.git
cd MediaPlayer
```

O, si ya estaba clonado sin `--recursive`, inicializarlos:

```bash
git clone https://github.com/1R1an1/MediaPlayer.git
cd MediaPlayer
git submodule update --init --recursive
```

Compilar e instalar:

```bash
dotnet publish -c Release -r linux-x64 --self-contained true -p:PublishSingleFile=true
sudo ln -sf $(realpath ./bin/Release/net10.0/linux-x64/publish/MediaPlayer) /usr/local/bin/mp
```

</details>

---

## Descarga de videos y música

MediaPlayer extrae la miniatura de cualquier archivo de video o música. Para mayor comodidad, el repositorio incluye el script [`yt.sh`](https://github.com/1R1an1/MediaPlayer/blob/master/yt.sh), que usa `yt-dlp` para descargar videos y música con la miniatura y los metadatos ya embebidos.

Uso del script [`yt.sh`](https://github.com/1R1an1/MediaPlayer/blob/master/yt.sh):

```bash
./yt.sh video <URL>              # Descarga video en .mkv con miniatura y metadatos embebidos
./yt.sh music <mp3|flac> <URL>   # Descarga solo audio con miniatura y metadatos embebidos
./yt.sh musicC <mp3|flac> <URL>  # Igual que musica, pero recorta la miniatura a cuadrado
./yt.sh crop                     # Recorta a cuadrado las miniaturas de todos los .flac y .mp3 de la carpeta actual
```

Requiere tener `yt-dlp`, `ffmpeg` y `python-mutagen` instalados.

---

## Atajos de teclado

| Acción                   | Tecla              | Modo     |
| ------------------------ | ------------------ | -------- |
| Play / Pausa             | `Space`, `K`       | GUI, TUI |
| Siguiente                | `N`                | GUI, TUI |
| Anterior                 | `B`                | GUI, TUI |
| Retroceder 5s            | `←`                | GUI, TUI |
| Avanzar 5s               | `→`                | GUI, TUI |
| Retroceder 30s           | `Shift + ←`        | GUI      |
| Avanzar 30s              | `Shift + →`        | GUI      |
| Retroceder 60s           | `Ctrl + ←`         | GUI      |
| Avanzar 60s              | `Ctrl + →`         | GUI      |
| Avanzar 1 frame          | `.`                | GUI      |
| Retroceder 1 frame       | `,`                | GUI      |
| Volumen +5%              | `↑`, `+`, `0`      | GUI, TUI |
| Volumen -5%              | `↓`, `-`, `9`      | GUI, TUI |
| Mute                     | `M`                | GUI, TUI |
| Cambiar modo loop        | `L`                | GUI, TUI |
| Alternar modo aleatorio  | `S`                | GUI, TUI |
| Siguiente pista de audio | `J`                | GUI      |
| Pantalla completa        | `F`                | GUI      |
| Salir de fullscreen      | `Esc`              | GUI      |
| Mostrar / ocultar cola   | `C`                | GUI      |
| Abrir archivos           | `Ctrl + O`         | GUI      |
| Abrir carpeta            | `Ctrl + Shift + O` | GUI      |
| Cargar playlist          | `Ctrl + P`         | GUI      |
| Guardar playlist         | `Ctrl + S`         | GUI      |
| Salir                    | `Q`                | GUI, TUI |

---

## Issues

Si encontraste un bug o tenés una idea para mejorar la app, podés abrir un [Issue](https://github.com/1R1an1/MediaPlayer/issues) en el repositorio.

---

## Licencia

Este proyecto está bajo la licencia **Mozilla Public License 2.0 (MPL-2.0)**.

Ver [LICENSE](https://github.com/1R1an1/MediaPlayer/blob/master/LICENSE) para el texto completo.
