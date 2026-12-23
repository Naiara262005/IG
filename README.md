<div align="center">

# Informática Gráfica (IG)

### Repositorio de Prácticas · Curso 2026/2027

[Universidad de Las Palmas de Gran Canaria](https://www.ulpgc.es)  
[Escuela de Ingeniería Informática](https://eii.ulpgc.es)  
Grado en Ingeniería Informática  

**Autora:** Naiara Díaz Hernández  
[![GitHub](https://img.shields.io/badge/GitHub-Naiara262005-181717?logo=github)](https://github.com/Naiara262005/IG)

</div>

---

## Prácticas y Entregas

| Práctica | Descripción | Estado | Enlace |
|:--------:|-------------|:------:|:------:|
| [**Semanas 6 y 7**](S6-S7/README.md) | **Simulación de Sistema Planetario 3D**: Grafo de escena, cinemática orbital desacoplada, materiales multicanal Phong, sombras suaves PCF, navegación en doble vista (orbital y nave espacial), cinturón de asteroides con InstancedMesh e interactividad con Raycasting | Completada | [Ver memoria técnica y código](S6-S7/README.md) |
| [**Semana 8**](S8/README.md) | **Canarias de noche**: visualización 3D con three.js de datos abiertos con información geográfica. Luz nocturna VIIRS y relieve de Canarias como terreno con displacement map, agujas de luz con InstancedMesh, observatorios y cumbres leídos desde un CSV, estrellas con partículas, menú con lil-gui e interactividad con Raycasting | Completada | [Ver memoria técnica y código](S8/README.md) |
| [**Semana 9**](S9/README.md) | **Mar nocturno digital**: shader de fragmentos en GLSL con patrón generativo y dinámico (rejilla ondulada, ola diagonal y destellos bioluminiscentes), versión *tiny code* de 510 bytes que se ejecuta en el editor de The Book of Shaders, e integración como ShaderMaterial en la escena de Canarias de noche, donde el brillo del mar cambia con la luz artificial | Completada | [Ver memoria técnica y código](S9/README.md) |
| [**Semana 11**](S11/README.md) | **Caja de música interactiva**: animación con Tween.js y three.js de una caja de música con jerarquía de pivotes (tapa, manivela y pedestal), manivela clicable con Raycaster, bailarina que sube y gira con partículas, y sincronización con la melodía *River Flows in You* mediante THREE.Audio y un sonido de cuerda generado con Web Audio API | Completada | [Ver memoria técnica y código](S11/README.md) |
| [**Semanas 12 y 13**](S12-S13/README.md) | **Mercado Navideño WebXR**: simulación interactiva de realidad virtual (VR) con WebXR y three.js (r126). Atención a clientes contrarreloj con barra de paciencia progresiva, mandos 3D con láser y Raycasting, locomoción con joysticks mediante `userRig`, economía con desbloqueo de productos y mejoras, colocación libre de decoraciones `.glb` con previsualización semitransparente y rotación, trenes animados, nieve con partículas y panel 3D integrado para controlar la música y el volumen | Completada | [Ver memoria técnica y código](S12-S13/README.md) |
| [**Trabajo Opcional**](Trabajo_Opcional/README.md) | **Escape Room 3D · Sector 05 (Unity URP)**: juego en primera persona multiplataforma (PC Windows y Android táctil) con 3 salas conectadas (caja binaria `101`, núcleos energéticos y pistas UV; circuito de puertas lógicas `XOR/NOT/AND` + tabla ASCII hexadecimal y láser reflectante con espejos; reactor holográfico con anillos rotatorios y plataforma de extracción nocturna), 4 shaders URP propios en HLSL, postprocesado Bloom/ACES, audio procedural y ejecutables en Releases | Completada | [Ver memoria técnica y código](Trabajo_Opcional/README.md)<br>[Demo en YouTube](https://youtu.be/BLoqbzmGgDY) |
<!-- - [Semana 10](S10/README.md)  -->

---

## Créditos

- **Material docente original:** Modesto Castrillón Santana ([otsedom](https://github.com/otsedom/)).
- **Asignatura:** Informática Gráfica, Escuela de Ingeniería Informática, ULPGC.
- **Recursos multimedia:** Texturas astronómicas 2K obtenidas del catálogo abierto de [Solar System Scope](https://www.solarsystemscope.com/textures/).
- **Datos de la práctica S8:** luz nocturna de [NASA Worldview](https://worldview.earthdata.nasa.gov) (VIIRS) y mapa de elevación de [Tangram Heightmapper](https://tangrams.github.io/heightmapper/).
- **Shaders de la práctica S9:** funciones de aleatoriedad y patrones basadas en [The Book of Shaders](https://thebookofshaders.com) (Patricio Gonzalez Vivo y Jen Lowe).
- **Audio de la práctica S11:** *River Flows in You* (versión caja de música) de [MusicBoxManiacs](https://musicboxmaniacs.com/).
- **Recursos de la práctica S12-S13:** modelos 3D navideños en formato `.glb` (incluyendo assets de [Kenney](https://kenney.nl/)) y pista de audio ambiental navideña (`musica_navidad.mp3`).
- **Recursos del Trabajo Opcional:** modelos 3D sci-fi en formato `.glb` integrados con `glTFast`, texturas UI/UV y audio procedural sintetizado en C#.

---
