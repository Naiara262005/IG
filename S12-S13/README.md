<div align="center">

# Semanas 12 y 13 · Mercado Navideño WebXR (VR)

### Práctica de Realidad Virtual con WebXR y Three.js (r126)

[Universidad de Las Palmas de Gran Canaria](https://www.ulpgc.es)  
[Escuela de Ingeniería Informática](https://eii.ulpgc.es)  
Informática Gráfica · Curso 2026/2027  

**Autora:** Naiara Díaz Hernández  
[![GitHub](https://img.shields.io/badge/GitHub-Naiara262005-181717?logo=github)](https://github.com/Naiara262005/IG)
[![CodeSandbox](https://img.shields.io/badge/CodeSandbox-Ver%20c%C3%B3digo-151515?logo=codesandbox)](https://codesandbox.io/p/sandbox/j4qmkk)

</div>

---

## Descripción

**Mercado Navideño WebXR** es una experiencia interactiva de realidad virtual desarrollada con **Three.js (r126)** y la **WebXR Device API**. En la escena gestionas un puesto navideño en primera persona: atiendes pedidos contrarreloj de distintos personajes, recoges monedas para sumar dinero en caja, desbloqueas nuevos productos y mejoras, y decoras libremente el entorno nevado colocando modelos 3D con previsualización y rotación en tiempo real.

---

## Funcionalidades implementadas

### 1. Gestión del puesto y clientes contrarreloj
- **3 clientes simultáneos** frente al mostrador con bocadillos dinámicos generados mediante `CanvasTexture` (nombre, pedido, recompensa y barra de paciencia).
- **6 personajes navideños** que rotan al aparecer (`Sr. Nieves`, `Reno`, `Copito`, `Galleta`, `Cascanueces` y `Sra. Jengibre`).
- **Dificultad progresiva:** la paciencia inicial es de **30 s** y disminuye **2 s** cada 5 clientes atendidos (hasta un mínimo de **18 s**).
- **Cobro interactivo:** cada entrega correcta genera una moneda giratoria sobre el mostrador; al recogerla se actualiza el marcador principal, la pantalla de la caja registradora y se anima la apertura del cajón.

### 2. Economía, productos y mejoras
- **Productos iniciales:** Chocolate (5 €), Bastón (6 €) y Regalo (8 €).
- **Productos desbloqueables:** Galleta (desbloqueo 10 €, venta 10 €) y Cascanueces (desbloqueo 15 €, venta 15 €).
- **Subida de precios (+2 €):** mejora repetible (20 €, 35 €, 50 €...) que incrementa el valor de todas las ventas.
- **Nieve navideña (30 €):** activa un sistema de **420 partículas** (`THREE.Points`) con velocidad de caída y balanceo lateral independientes por copo.

### 3. Construcción libre con previsualización y rotación
- **Decoraciones ilimitadas:** Árbol Navidad (10 €), Trineo y Regalo (12 €), Banco y Farola (15 €) y Tren Navideño (25 €).
- **Previsualización fantasma:** al comprar una decoración aparece un modelo semitransparente junto a un aro indicador azul sobre el suelo para elegir la posición exacta.
- **Rotación previa:** permite orientar el objeto antes de fijarlo en la escena.
- **Trenes independientes:** cada tren colocado genera su propia vía circular con raíles y traviesas y anima su locomotora y vagones sobre un pivote independiente.

### 4. Interacción WebXR, locomoción y audio 3D
- **Mandos 3D (`XRControllerModelFactory`):** láser amarillo por defecto, **verde** con punto indicador al apuntar a un objeto interactuable y **azul** al apuntar al suelo en modo colocación.
- **Locomoción con `userRig`:** grupo contenedor de cámara y mandos que permite caminar con el joystick izquierdo y rotar la cámara con el derecho.
- **Normalización automática de modelos `.glb`:** cálculo de `THREE.Box3` en `loadNormalizedGLB()` para escalar cada modelo a su altura real en metros y apoyar su base en `y = 0`.
- **Panel 3D de música:** integrado a la izquierda del mostrador para controlar la reproducción (`PLAY` / `PAUSA`) y el volumen (`VOL -` / `VOL +` en pasos del 10 %, iniciando al 30 %) dentro del visor VR.

---

## Controles

### En gafas VR (Meta Quest / WebXR)

| Acción | Control |
| :--- | :--- |
| **Caminar por el mercado** | Joystick izquierdo |
| **Girar la cámara** | Joystick derecho (izquierda / derecha) |
| **Coger producto, entregar pedido, cobrar o pulsar paneles** | Apuntar con el láser verde + **Gatillo** (`Trigger`) |
| **Soltar el producto agarrado** | Apuntar al vacío + **Gatillo** (`Trigger`) |
| **Rotar decoración antes de colocarla** | Joystick derecho (con la previsualización activa) |
| **Colocar decoración en el suelo** | Apuntar al suelo (láser azul) + **Gatillo** (`Trigger`) |

### En PC sin gafas VR (modo navegador normal)

| Acción | Control |
| :--- | :--- |
| **Caminar** | `W`, `A`, `S`, `D` o teclas de flecha |
| **Mirar alrededor** | Mantener clic izquierdo y arrastrar el ratón |
| **Coger / entregar / cobrar / pulsar botones / colocar** | Clic izquierdo sobre el objeto o el suelo |
| **Rotar decoración antes de colocarla** | Rueda del ratón o teclas **`Q`** / **`E`** |

---

## Estructura del proyecto

```text
S12-S13/
├── index.html          # Escena Three.js, lógica del juego, WebXR y panel 3D de audio
├── styles.css          # Estilos base
├── README.md           # Documentación y guía de controles
├── audio/
│   └── musica_navidad.mp3
└── models/
    ├── Textures/       # Texturas externas referenciadas por los modelos de Kenney
    ├── arbol_navidad.glb
    ├── baston_caramelo.glb
    ├── bench.glb
    ├── cabana.glb
    ├── farola.glb
    ├── gingerbread-man.glb
    ├── gingerbread-woman.glb
    ├── lantern.glb
    ├── moneda.glb
    ├── mostrador.glb
    ├── nutcracker.glb
    ├── present-a-round.glb
    ├── regalo.glb
    ├── reindeer.glb
    ├── sled.glb
    ├── snowman-hat.glb
    ├── snowman.glb
    ├── taza_chocolate.glb
    ├── train-locomotive.glb
    ├── train-tender.glb
    └── train-wagon.glb
```

> **Nota sobre texturas:** La carpeta `Textures/` debe permanecer dentro de `models/` (`models/Textures/`) para que `GLTFLoader` resuelva correctamente las rutas relativas de los modelos `.glb`.

---

## Créditos

- **Guion base de la práctica:** *Tema III.1 · WebXR*, Informática Gráfica, EII-ULPGC.
- **Modelos 3D:** assets navideños en formato `.glb` (incluyendo paquetes abiertos de [Kenney](https://kenney.nl/)).
- **Librerías:** [Three.js (r126)](https://threejs.org/) (`VRButton`, `GLTFLoader`, `XRControllerModelFactory`).
