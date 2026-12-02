# Simulador de Combate de Artes Marciales — Patrón Strategy (C# / WPF)

Proyecto universitario de **Programación Orientada a Objetos (POO)** y **Patrones de Diseño** construido desde cero en **C# (.NET 10 + WPF)** con gestión de estado y bitácoras **100% en memoria** (sin bases de datos ni persistencia en disco).

---

## 1. Requisitos e Instrucciones de Ejecución

### Prerrequisitos
- Windows 10 / 11
- [.NET 10 SDK](https://dotnet.microsoft.com/) (incluye `Microsoft.WindowsDesktop.App` para WPF)

### Compilar y ejecutar las pruebas unitarias
```powershell
dotnet test SimuladorArtesMarciales.slnx
```

### Ejecutar la aplicación gráfica (WPF)
```powershell
dotnet run --project src/SimuladorArtesMarciales/SimuladorArtesMarciales.csproj
```

---

## 2. Estructura de Paquetes del Proyecto

```text
CasoStrategyModelado/
├── SimuladorArtesMarciales.slnx
├── DIAGRAMA_CLASES.md                 # Diagrama UML en Mermaid y PlantUML
├── DIAGRAMA_CLASES.puml               # Diagrama UML PlantUML independiente
├── README.md
├── src/SimuladorArtesMarciales/
│   ├── Assets/ArtesMarciales/         # 10 emblemas PNG incrustados como recursos WPF
│   ├── Models/                        # Entidades de dominio y patrón Decorator (IGolpe, Jugador, etc.)
│   ├── Strategies/                    # Clase abstracta ArteMarcial y las 10 estrategias concretas
│   │   └── Artes/                     # Karate, Boxing, Capoeira, KungFu, Judo, Taekwondo, Wushu, Sumo, Aikido, Sambo
│   ├── Factories/                     # IArteMarcialFactory y ArteMarcialFactory
│   ├── Commands/                      # ICombateCommand, comandos concretos e InvocadorCombate
│   ├── Observers/                     # ICombateObserver, ISujetoCombate y EventoCombate
│   ├── Engine/                        # MotorCombate (orquestación de turnos y bitácoras en memoria)
│   ├── ViewModels/                    # MainViewModel (MVVM + Observer), RelayCommand, tarjetas
│   ├── UI/                            # CatalogoWindow (visor de las 10 artes marciales)
│   └── MainWindow.xaml(.cs)           # Pantalla dividida Player 1 vs Player 2
└── tests/SimuladorArtesMarciales.Tests/
    └── SimuladorCombateTests.cs       # Suite de pruebas unitarias xUnit
```

---

## 3. Justificación Arquitectónica de los Patrones de Diseño

### 1. Patrón Strategy (Patrón Principal)
- **Abstracción (`ArteMarcial`):** Define la familia intercambiable de algoritmos de combate. Cada arte marcial encapsula su nombre, ruta de imagen, color de acento, su lista de **3 golpes** (`IGolpe`) y la ejecución de combos aleatorios de **3 a 6 golpes**.
- **Estrategias Concretas (10 clases en `Strategies/Artes/`):** `KarateStrategy`, `BoxingStrategy`, `CapoeiraStrategy`, `KungFuStrategy`, `JudoStrategy`, `TaekwondoStrategy`, `WushuStrategy`, `SumoStrategy`, `AikidoStrategy` y `SamboStrategy`.
- **Context (`Jugador`):** Mantiene sus 3 estrategias asignadas (`ArtesAsignadas`) y una referencia a `ArteMarcialActiva`, la cual puede intercambiarse dinámicamente en tiempo de ejecución mediante `SeleccionarArtePorIndice(...)` / `CambiarArteMarcialActiva(...)`.
- **Ventaja en revisión:** Agregar una 11.ª arte marcial no requiere modificar la clase `Jugador` ni el `MotorCombate` (principio **Open/Closed**).

### 2. Patrón Factory (`IArteMarcialFactory` / `ArteMarcialFactory`)
- Centraliza la instanciación del catálogo completo de las **10 artes marciales** y encapsula la lógica de selección aleatoria sin duplicados (`AsignarTresAleatorias`) tanto al inicio del combate como al presionar **"Re Asignar"**.
- Desacopla el motor de combate y la UI de las clases concretas de estrategias.

### 3. Patrón Decorator (`IGolpe`, `GolpeBase`, `GolpeDecorator`, `CuracionDecorator`, `DanioExtraDecorator`)
- Todos los golpes parten de `GolpeBase` (con daño base validado entre `5` y `50` puntos).
- Los efectos especiales se añaden de forma componible envolviendo el golpe con decoradores:
  - `CuracionDecorator`: aumenta la vida del atacante (respetando el máximo de 200).
  - `DanioExtraDecorator`: inflige daño crítico adicional al oponente.
  - **Composición apilada:** Por ejemplo, *Pei Tsu* (Kung Fu) envuelve `GolpeBase("Pei Tsu", 22)` con `CuracionDecorator(+10)` y `DanioExtraDecorator(+5)` sin crear explosión combinatoria de subclases.

### 4. Patrón Command (`ICombateCommand`, `AtaqueManualCommand`, `AtaqueAleatorioCommand`, `ReasignarArtesCommand`, `InvocadorCombate`)
- Encapsula cada acción relevante (ataque de J1, ataque mixto de J2, reasignación de artes) como un objeto ejecutable con marca de tiempo y resumen.
- `InvocadorCombate` conserva en memoria la secuencia cronológica de comandos ejecutados durante la partida.

### 5. Patrón Observer + MVVM (`ISujetoCombate`, `ICombateObserver`, `MotorCombate`, `MainViewModel`)
- `MotorCombate` actúa como *Subject* y notifica `EventoCombate` (`EstrategiaCambiada`, `ArtesReasignadas`, `AtaqueEjecutado`, `CombateFinalizado`, `JuegoReiniciado`) a cualquier observador suscrito.
- `MainViewModel` implementa `ICombateObserver` e `INotifyPropertyChanged`, actualizando automáticamente las barras de vida, tarjetas de artes marciales, imágenes del último ataque, pantalla de ganador y bitácoras en memoria sin acoplar el motor de combate a WPF.

---

## 4. Catálogo de las 10 Artes Marciales y Golpes Implementados

| # | Arte Marcial | Golpe 1 (Base) | Golpe 2 (Base) | Golpe 3 (Base) | Efectos Especiales (Decorator) |
|---|---|---|---|---|---|
| 1 | **Karate** | Mae Geri (10) | Yoko Geri (5) | Mawashi Geri (30) | Yoko Geri: `+10 Vida` |
| 2 | **Boxing** | Jab (8) | Gancho (15) | Uppercut (40) | Uppercut: `+5 Crítico` |
| 3 | **Capoeira** | Armada (8) | Martillo (28) | Ponteira (13) | Martillo: `+5 Crítico` · Ponteira: `+8 Vida` |
| 4 | **Kung Fu** | Ch'ien (10) | Kuan Tsu (11) | Pei Tsu (22) | Pei Tsu: `+10 Vida` y `+5 Crítico` |
| 5 | **Judo** | Tai-Otoshi (8) | Koshi-Guruma (14) | Osoto-Gari (25) | Koshi-Guruma: `+8 Vida` · Osoto-Gari: `+5 Crítico` |
| 6 | **Taekwondo** | Ap Chagi (12) | Dollyo Chagi (24) | Dwit Chagi (35) | Ap Chagi: `+7 Vida` · Dollyo Chagi: `+6 Crítico` |
| 7 | **Wushu** | Tan Tui (9) | Xuan Feng Jiao (20) | Lian Huan Tui (32) | Xuan Feng Jiao: `+10 Vida` · Lian Huan Tui: `+6 Crítico` |
| 8 | **Sumo** | Harite (16) | Oshidashi (26) | Yorikiri (18) | Oshidashi: `+8 Crítico` · Yorikiri: `+12 Vida` |
| 9 | **Aikido** | Iriminage (14) | Kotegaeshi (22) | Shiho-Nage (28) | Iriminage: `+10 Vida` · Shiho-Nage: `+5 Crítico` |
| 10 | **Sambo** | Podsechka (15) | Rychag Loktya (34) | Brosok Cherez Bedro (20) | Rychag Loktya: `+6 Crítico` · Brosok Cherez Bedro: `+8 Vida` |

---

## 5. Reglas de Combate y Mecánicas Implementadas

1. **Vida inicial y derrota:** Ambos jugadores inician con **200 puntos de vida**. Pierde el primer jugador cuya vida llegue a `0` o menos. En ese instante se muestra la alerta/pantalla de ganador y se bloquean todos los botones de ataque y reasignación hasta presionar **Reiniciar**.
2. **Player 1 (Manual + Combo Aleatorio):** El usuario hace clic sobre una de sus 3 tarjetas de artes marciales asignadas para activarla. Al presionar **Atacar (Player 1)**, se ejecuta un combo aleatorio de **3 a 6 golpes** pertenecientes únicamente a esa arte marcial.
3. **Player 2 (Totalmente Aleatorio):** Al presionar **Atacar (Player 2)**, se genera un combo aleatorio de **3 a 6 golpes** combinando golpes de cualquiera de sus 3 artes marciales asignadas, y la UI muestra las imágenes de **todas** las artes marciales que intervinieron en ese combo.
4. **Botón central "Atacarse":** Ejecuta un intercambio completo de ronda (ataca Player 1 y, si Player 2 sigue con vida, responde Player 2).
5. **Re Asignar:** Los botones **Re Asignar** reemplazan las 3 artes marciales actuales del jugador correspondiente por 3 nuevas elegidas al azar del catálogo de 10.
6. **Bitácoras en memoria:** Cada panel mantiene en memoria su **Bitácora de Golpes** (número de ataque, golpes del combo, arte marcial y daño total) y su **Bitácora de Efectos Especiales Activados**.

---

## 6. Diagrama de Clases

Consulta el diagrama completo en [DIAGRAMA_CLASES.md](DIAGRAMA_CLASES.md) o el código fuente PlantUML en [DIAGRAMA_CLASES.puml](DIAGRAMA_CLASES.puml).
