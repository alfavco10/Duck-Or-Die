# Duck Or Die — guía del proyecto

Roguelike 2D top-down inspirado en *The Binding of Isaac*.
Unity **6000.6.7f1**, URP, Input System y TextMeshPro.

El proyecto ya está generado y es jugable. No hace falta montar prefabs a mano:
los sprites, audios, objetos, prefabs, salas y escenas se crean por código desde
el menú del editor.

---

## 0. Inicio rápido

1. Abre el proyecto en Unity 6.6 y espera a que termine la importación.
2. Abre `Assets/_Project/Scenes/Menu.unity` o pulsa **Play** desde
   `Assets/_Project/Scenes/Main.unity`.
3. En Build Settings, `Menu` es la primera escena y `Main` la segunda.

Si Unity avisa de que una escena cambió en disco, pulsa **Reload**.

### Regenerar todo el contenido

Menú **Duck Or Die → Construir juego completo**

El generador es idempotente y recrea:

```
Assets/_Project/Art/Generated/             174 archivos (PNG + metas)
Assets/_Project/Audio/Generated/            70 archivos (35 WAV + metas)
Assets/_Project/Prefabs/                   106 archivos
Assets/_Project/Scenes/Main.unity
Assets/_Project/Scenes/Menu.unity
Assets/_Project/ScriptableObjects/Items/    50 archivos (25 objetos + metas)
```

> El generador sustituye los assets generados. No guardes cambios manuales
> dentro de esas carpetas si vas a volver a ejecutarlo.

También se puede lanzar en modo desatendido:

```powershell
Unity.exe -batchmode -nographics -projectPath "C:\ruta\Duck Or Die" `
  -executeMethod DuckOrDie.EditorTools.DuckOrDieSetup.BuildAll `
  -logFile "C:\ruta\Duck Or Die\Logs\Build.log"
```

No añadas `-quit`: la importación de TMP Essentials puede ser asíncrona y el
propio generador cierra el proceso al terminar.

---

## 1. Controles

| Acción | Entrada |
|---|---|
| Mover | `WASD` |
| Disparar con flechas | Flechas direccionales (auto-fire) |
| Disparar al cursor | Clic izquierdo |
| Ataque melee | Clic derecho o `E` |
| Bomba | `Espacio` |
| Objeto activo | `Q` |
| Panel de estadísticas | `Tab` |
| Pausa / reanudar | `Esc` |
| Navegar menús | Ratón o teclado |

El objeto activo empieza con todas sus cargas y recupera una carga al limpiar
una sala. La vida se mide en **medias corazones**.

---

## 2. Progresión por pisos

La partida tiene **5 pisos**:

| Piso | Nombre | Jefe |
|---|---|---|
| 1 | El Sótano | Monstro |
| 2 | Las Cuevas | El Duque |
| 3 | La Forja | Larry Jr. |
| 4 | El Vientre | Géminis |
| 5 | El Vacío | Géminis (jefe final reforzado) |

- Cada piso genera una mazmorra nueva a partir de la semilla de la partida.
- El jefe aparece en la sala más lejana.
- Al morir el jefe se abre la sala y aparece una **trampilla** en el centro.
- Al pisar la trampilla se avanza al siguiente piso.
- En el piso 5 la trampilla termina la partida y muestra la pantalla de
  **victoria**.
- La vida, monedas, bombas, llaves, objetos y estadísticas se conservan entre
  pisos.

### Generación de la mazmorra

- Expansión de frontera sobre una cuadrícula.
- Entre 8 y 18 salas según el piso.
- Bucles opcionales mediante `loopChance`.
- Sala de inicio, salas de combate, tesoro, tienda y jefe.
- La sala de tesoro está detrás de una **puerta con llave**.
- Los callejones sin salida se cierran con **puertas selladas** para que el
  jugador no pueda abandonar el mapa.
- Cada piso usa una semilla derivada de la semilla de la run; con `seed = 0`
  cada partida es distinta.

---

## 3. Enemigos

Hay **14 arquetipos** creados como prefabs independientes:

| Enemigo | Comportamiento |
|---|---|
| Gaper | Persigue al jugador |
| Fly | Movimiento errático y rápido |
| Pooter | Dispara a distancia |
| Horf | Dispara abanicos de 3 proyectiles |
| Clotty | Dispara en cruz y hace daño de contacto |
| Hopper | Salta hacia el jugador |
| Charger | Embiste en línea recta |
| Spinner | Dispara 8 proyectiles en radial |
| Mulligan | Se divide en moscas al morir |
| Boomer | Explota al acercarse |
| Knight | Embiste, más vida y daño |
| Ghost | Atraviesa el entorno y persigue |
| Turret | Estático, dispara en radial |
| Host | Se esconde y dispara abanicos |

Los enemigos aparecen según el piso (`minFloor`) y escalan su vida con la
profundidad. Algunos proyectiles enemigos también usan animación procedural.

### Jefes

| Jefe | Habilidades |
|---|---|
| Monstro | Salta, lanza abanicos y crea ondas de proyectiles |
| El Duque | Se teletransporta e invoca moscas |
| Larry Jr. | Embiste y deja proyectiles en su recorrido |
| Géminis | Ataques dobles; se enfurece al 50% de vida |

La barra superior muestra nombre, vida actual/máxima, relleno retardado y un
destello al recibir daño.

---

## 4. Objetos

Hay **20 objetos pasivos** y **5 activos** (25 assets en total).

### Pasivos principales

| Objeto | Efecto |
|---|---|
| Cebolla triste | +0.6 cadencia |
| Cabeza de Cricket | +2 daño |
| Ojo interior | +1 lágrima, -0.6 daño |
| Cuchara torcida | +2 alcance, +8% tamaño |
| Zapato viejo | +25% velocidad |
| Biberón | +1 daño, +12% tamaño |
| Corazón de piedra | +1 corazón, -8% velocidad |
| Bola de cristal | +2.5 alcance, +0.4 cadencia |
| Tijeras oxidadas | +2 daño, +1 perforación |
| Babero de bebé | +1 corazón y daño |
| Pastilla rara | +15% daño, +10% velocidad |
| Imán de monedas | +3 alcance, +10% velocidad de lágrima |
| Lágrima gigante | +45% tamaño, -10% velocidad de lágrima |
| Ala de murciélago | +1 perforación, +18% velocidad de lágrima |

También existen los pasivos base: Café, Pesas, Jeringuilla, Pluma, Gafas y
Corazón extra.

### Activos (`Q`)

| Objeto | Efecto | Cargas |
|---|---|---|
| Corazón sabroso | Cura 2 corazones | 4 |
| Necronomicón | Daño masivo a toda la sala | 6 |
| La Biblia | 6 segundos de invulnerabilidad | 6 |
| Libro de Belial | +2 daño permanente | 4 |
| Bolsa de bombas | Suelta 3 bombas | 6 |

La tienda vende objetos por monedas (precio base 12 + 4 por piso). El tesoro
entrega un objeto gratis, con probabilidad de que sea activo.

---

## 5. Salas y recompensas

- **Inicio:** punto seguro, sin combate.
- **Combate:** puertas cerradas hasta derrotar a todos los enemigos.
- **Tesoro:** puerta con llave y pedestal con objeto.
- **Tienda:** tres pedestales de compra y objetos de precio variable.
- **Jefe:** combate con barra de vida; al limpiar deja corazón, monedas y la
  trampilla al siguiente piso.
- **Rocas y caca:** destructibles con drops de monedas, corazones o bombas.
- **Antorchas:** iluminación y animación de llama.
- **Suelos, alfombras y decoración:** generados por piso.

En las salas también hay obstáculos, zonas de spawn y colliders compatibles con
las cuatro puertas.

---

## 6. Interfaz y menús

### Menú principal

`Assets/_Project/Scenes/Menu.unity`

- Logo dibujado por código.
- Botones con animación de hover/press.
- Opciones con control de volumen.
- Botones Jugar, Opciones y Salir.
- Música de menú y ambiente animado.

### HUD

- Corazones completos, medios y vacíos.
- Monedas, bombas y llaves.
- Piso actual.
- Objeto activo con icono, nombre, cargas y brillo cuando está listo.
- Minimapa con celdas, iconos de jefe/tesoro/inicio/tienda, sala actual,
  visitadas y adyacentes.
- Panel de estadísticas con `Tab`.
- Viñeta de daño y aviso de vida baja.
- Banner al recoger un objeto.
- Título de piso animado.
- Fundido de pantalla.
- Menú de pausa con estadísticas de la run.
- Pantalla de muerte/victoria con reintentar, menú y salir.

### Audio

AudioManager persistente entre escenas, con pool de efectos y crossfade de
música. Incluye **31 SFX** y **4 pistas**:

- Menú
- Mazmorra
- Jefe
- Victoria

Los sonidos se generan proceduralmente en `Assets/_Project/Audio/Generated`.

---

## 7. Arquitectura

```
Assets/_Project/
├── Scripts/
│   ├── Core/          GameManager, PlayerStats, AudioManager, stats, daño
│   ├── Player/        movimiento, disparo, melee, bombas, objeto activo
│   ├── Combat/        lágrimas, bombas, melee, destructibles, efectos
│   ├── Enemies/       salud, IA modular y cerebros de jefe
│   ├── Dungeon/       generación, salas, puertas, trampilla
│   ├── Items/         datos de objetos, pedestal, tienda, pickups
│   ├── CameraSystem/  cámara por sala
│   └── UI/            HUD, menús, minimapa, banners y fundidos
├── Editor/            generadores de arte, audio, prefabs, salas y escenas
├── Art/Generated/     sprites procedurales
├── Audio/Generated/   SFX y música procedural
├── Prefabs/           jugador, enemigos, jefes, salas, UI y objetos
├── Scenes/            Main.unity y Menu.unity
└── ScriptableObjects/Items/
```

### Decisiones técnicas

- Sin DOTween/LeanTween: las animaciones usan corrutinas, `Mathf.Sin`,
  interpolación y curvas de escala.
- Todo el arte y el audio se generan por código; no hay dependencias externas.
- El daño está desacoplado mediante `IDamageable` y `DamageInfo`.
- Las estadísticas del jugador usan `StatModifier` y eventos.
- La UI se suscribe a eventos; no consulta el estado cada frame.
- La pausa usa `Time.timeScale` y los scripts comprueban `Time.timeScale <= 0`.
- El AudioManager es un singleton persistente y evita duplicados al cambiar de
  escena.
- La muerte del jefe usa una breve cámara lenta con `WaitForSecondsRealtime`.

---

## 8. Ajustes rápidos

### DungeonGenerator (escena Main)

| Campo | Valor actual |
|---|---|
| Seed | `0` (aleatoria) |
| Room Count | `11` |
| Loop Chance | `0.14` |
| Room Spacing | `(20, 12)` |
| Max Floors | `5` |
| Generate On Start | Sí |

Los pools de enemigos, jefes, obstáculos, tesoros y tienda se asignan desde el
generador de escena. No los borres del Inspector.

### PlayerStats

Controla daño, velocidad, cadencia, alcance, velocidad de lágrima, número de
disparos, tamaño y perforación. Los objetos pasivos solo añaden modificadores;
no tocan el jugador directamente.

### AudioManager

| Campo | Valor |
|---|---|
| Master Volume | `0.8` |
| Music Volume | `0.32` |
| SFX Volume | `0.8` |
| Persist Across Scenes | Sí |

El volumen se guarda en `PlayerPrefs`.

---

## 9. Validación realizada

Se generó y validó una copia aislada del proyecto antes de copiar los assets a
la carpeta real:

- `BuildAll` terminó con **EXIT = 0**.
- Se generaron las dos escenas, 106 prefabs, 174 archivos de arte, 70 de audio
  y 50 de objetos.
- Smoke test en Play Mode con Unity en batch y `-nographics`: **RESULTADO: OK**.
- Comprobado:
  - Orden de Build Settings (`Menu` → `Main`).
  - Referencias serializadas de HUD, menús, minimapa, banners y audio.
  - 31 SFX y 4 pistas en el AudioManager.
  - Generación del piso 1: 12 salas y 26 puertas selladas.
  - Las cuatro aberturas de cada sala tienen puerta o sello con collider.
  - Minimapa con celdas generadas.
  - Equipar objeto activo y mostrar su panel.
  - Pausa y reanudación con `Time.timeScale`.
  - Spawn del jefe, barra de vida, muerte, recompensas y trampilla.
  - Transición al piso 2 y regeneración de salas.
  - Pantalla de victoria al solicitar el final de la run.
- El proyecto real compiló después de copiar los assets y recargó
  `Assets/_Project/Scenes/Main.unity` sin errores de compilación.

El registro del smoke test está en
`Logs/DuckOrDieSmokeTest-Final.log`.

---

## 10. Solución de problemas

| Síntoma | Causa probable |
|---|---|
| La escena abierta no muestra el contenido nuevo | Pulsa **Reload** en el aviso de escena modificada, o vuelve a abrir `Main.unity` |
| No aparecen menús | Build Settings no tiene `Menu` habilitada o falta el AudioManager en la escena |
| El jugador no se mueve | `Active Input Handling` no incluye el Input System nuevo |
| No hay sonido | AudioManager desactivado, volumen a 0 o clips sin importar |
| No se generan salas | Prefabs de sala o pools vacíos; revisa la consola |
| Las puertas no se abren | La sala contiene un enemigo vivo o sin `EnemyHealth` |
| El jefe no aparece | `bossPrefabs` vacío en `DungeonGenerator` |
| La trampilla no aparece | El jefe no murió o la sala no se marcó como limpiada |
| El minimapa está vacío | `cellContainer` o `cellPrefab` vacíos |
| Los objetos no se recogen | Collider sin `Is Trigger` o capa `Pickup` mal configurada |
| El HUD no cambia | `HUDController` sin referencias o GameManager duplicado |
| Pantalla en negro al dar Play | Scripts sin compilar o referencias de script rotas; revisa la consola y `Logs/BlackScreenFix-Validation.log` |

Si la consola muestra **"The referenced script on this Behaviour is missing"**,
sal de Play mode y deja que Unity termine de recompilar e importar. Los assets
generados deben usar los GUIDs de los scripts de este proyecto; si se copian
desde otro proyecto, hay que remapear esos GUIDs.

Para ver errores detallados, abre **Window → General → Console** y revisa el
log del editor en `Logs/Editor.log`.

---

## 11. Alcance y siguientes pasos

Este proyecto prioriza una experiencia completa y jugable para un trabajo
escolar: 5 pisos, 4 jefes, 14 enemigos, 25 objetos, tienda, llaves, minimapa,
menús y audio.

Ideas para ampliar:

- Guardado de runs y semilla visible.
- Más jefes únicos para los pisos 3–5.
- Objetos que combinen efectos y sinergias.
- Salas secretas y salas de desafío.
- Efectos de partículas y shaders personalizados.
- Modo endless o dificultad seleccionable.
