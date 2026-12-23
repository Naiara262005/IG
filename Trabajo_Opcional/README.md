# Sector 05 — Escape Room 3D (Unity URP)

Proyecto opcional de **Informática Gráfica** (Escuela de Ingeniería Informática, ULPGC) desarrollado en **Unity 6 (URP)** con soporte multiplataforma para **PC (Windows)** y **móvil (Android)**.

## Demo en vídeo
[![Ver demo en YouTube](https://img.shields.io/badge/YouTube-Ver%20demo-FF0000?logo=youtube&logoColor=white)](https://youtu.be/BLoqbzmGgDY)

[![Demo Sector 05](https://img.youtube.com/vi/BLoqbzmGgDY/hqdefault.jpg)](https://youtu.be/BLoqbzmGgDY)

## Salas del complejo
1. **Sala 1 · Cámara 05 (Energía):** caja de interruptores binarios (`101 = 5`), tres núcleos energéticos con intercambio libre en pedestales, vitrina del escáner ultravioleta y teclado de salida con pistas ocultas ordenadas por número de vértices.
2. **Sala 2 · Calibración Óptica:** circuito interactivo de puertas lógicas (`XOR / NOT / AND`) en la pared Este combinado con tabla ASCII hexadecimal oculta en tinta UV, espejo dañado indicador y circuito de espejos con láser reflectante en tiempo real (`Vector3.Reflect`) y chispas.
3. **Sala 3 · Núcleo Central:** reactor holográfico con anillos rotatorios y secuencia de estabilización hacia la plataforma de extracción exterior nocturna (cielo estrellado, luna, skyline y pad circular iluminado).

## Técnicas gráficas aplicadas
- **4 shaders URP personalizados en HLSL (`Assets/Shaders/`):**
  - `UVRevealURP.shader` — revelado de pistas ocultas únicamente dentro del cono de luz ultravioleta.
  - `LaserBarrierURP.shader` — barrera láser animada con efecto de disolución (`_Dissolve`).
  - `HologramReactorURP.shader` — holograma Fresnel del reactor central con transición al estado estabilizado.
  - `TextMesh3DURP.shader` — texto 3D en espacio de mundo con comprobación de profundidad (`ZTest LEqual`).
- **Iluminación y postprocesado URP:** *Bloom*, *ACES Tonemapping*, *Reflection Probes* por sala, partículas URP aditivas con textura radial suave y niebla nocturna exponencial en el exterior.
- **Modelos 3D y audio:** 7 modelos `.glb` integrados con **glTFast**, texturas UI/UV en PNG y audio procedural sintetizado en C# (`AudioSinteticoEscape.cs`).
- **Interacción y multiplataforma:** *Raycasting* para interacción y visor de pistas a pantalla completa; controles automáticos de teclado/ratón en Windows y táctiles (joystick + toque directo) en Android.

## Controles

### PC (Windows)
- `WASD` / Flechas: moverse
- Ratón: mirar
- `Clic izquierdo` / `E`: interactuar o ampliar pistas
- `Q`: soltar núcleo en mano
- `F` / `Clic derecho`: encender/apagar Escáner UV
- `H`: pista progresiva
- `Esc`: liberar cursor o cerrar visor de pistas

### Android (táctil automático)
- Joystick izquierdo: moverse
- Arrastrar en pantalla: mirar
- Tocar directamente sobre cualquier objeto: interactuar o ampliar pistas
- Botones `UV`, `SOLTAR` y `PISTA` en pantalla
- Orientación horizontal bloqueada automáticamente

## Descargas (GitHub Releases)
Puedes descargar los ejecutables listos para jugar desde la sección [Releases del repositorio](https://github.com/Naiara262005/IG/releases):
- **`Sector05_Windows.zip`**: descomprimir la carpeta y ejecutar **`Sector05.exe`**.
- **`Sector05.apk`**: transferir al móvil Android e instalar directamente.

## Cómo abrir y compilar en Unity
1. Abrir la carpeta `Trabajo_Opcional` desde **Unity Hub** con **Unity 6 (`6000.4.1f1`)**.
2. Escenas incluidas en **`File → Build Profiles`**:
   - `0`: `Assets/Scenes/MenuPrincipal.unity`
   - `1`: `Assets/Scenes/Sector05_EscapeRoom.unity`
3. Seleccionar **Windows** (`.exe`) o **Android** (`.apk`) y pulsar **`Build`**.
