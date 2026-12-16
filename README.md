<p align="center">
  <img src="docs/capturas/principal.png" alt="Calculadora 3D" width="720">
</p>

<h1 align="center">Calculadora 3D</h1>

<p align="center">
  Costo y precio de venta de tus impresiones 3D, <b>sin internet</b>.<br>
  Cargás tus valores fijos una vez y después solo ponés <b>gramos</b>, <b>tiempo</b> y <b>ganancia</b>.<br>
  O tocás <b>Traer del slicer</b> y los datos llegan solos desde Creality Print u Orca Slicer.
</p>

---

## Descarga

1. Andá a **[Releases](../../releases/latest)** y bajá `Calculadora3D.exe`.
2. Copialo a donde quieras (Escritorio, una carpeta, un pendrive) y abrilo con doble clic.

No necesita instalación ni conexión a internet. Funciona en Windows 10 y 11 (usa .NET Framework 4.x, que ya viene con Windows).

> La primera vez, Windows SmartScreen puede avisar que el programa no está firmado. Tocá **Más información → Ejecutar de todas formas**.

## Qué hace

- **Cálculo al instante**: costo de material, electricidad, desgaste de la máquina, mano de obra y extras, más el precio de venta según el multiplicador (x2, x3, x4, x5 o el que quieras).
- **Ajustes fijos** (botón ⚙ o `F2`): impresora (con lista de modelos que completa el consumo), costo del kWh, material (PLA / PETG / ABS / TPU), precio del filamento, costo y vida útil de la impresora, mano de obra y extras por trabajo, símbolo de moneda.
- **Traer del slicer** (`F5`): lee el último laminado de **Creality Print** u **Orca Slicer** (también Bambu Studio) y te deja elegir la placa, con miniatura, peso y tiempo. También podés **sumar todas las placas**.
- **Abrir o arrastrar archivos** `.gcode` y `.gcode.3mf` sobre la ventana.
- **Copiar presupuesto** para pegarlo en WhatsApp o en un mail.
- Barra que muestra en qué se va el costo.

<p align="center">
  <img src="docs/capturas/placas.png" alt="Elegir placa del slicer" width="420">
  &nbsp;
  <img src="docs/capturas/ajustes.png" alt="Ajustes" width="420">
</p>

## Cómo funciona "Traer del slicer"

Al laminar, Creality Print y Orca Slicer guardan el G-code de cada placa en una carpeta temporal de Windows (`%TEMP%\crealityprint_model`, `%TEMP%\orcaslicer_model`, …), aunque no exportes nada. La calculadora busca el laminado más reciente y lee lo que calculó el slicer:

```
; total filament used [g] = 121.61
; estimated printing time (normal mode) = 8h 28m 26s
```

Las miniaturas salen de `plate_N.png` (Creality Print) o del bloque `; thumbnail begin` dentro del G-code (Orca).

- Dejá el slicer **abierto**: al cerrarse puede borrar esos archivos temporales.
- Si cambiás algo en el slicer, **volvé a laminar** antes de traer los datos.
- Si no lo encuentra, usá **Abrir archivo…** con el `.gcode` o `.gcode.3mf` exportado.

## Fórmulas

| Concepto | Cálculo |
|---|---|
| Material | `gramos / 1000 × precio por kg` |
| Electricidad | `watts / 1000 × horas × costo kWh × (1 + recargo material)` |
| Desgaste | `costo impresora × factor reposición / vida útil × horas × (1 + recargo material)` |
| Costo total | `material + electricidad + desgaste + mano de obra + extras` |
| Precio de venta | `costo total × multiplicador` |

Recargos por material: **ABS** +60 % luz / +25 % desgaste · **PETG** +15 % / +30 % · **TPU** +5 % / +35 % · **PLA** sin recargo.
Valores por defecto: vida útil 3000 h, factor de reposición 1,20.

## Atajos

| Tecla | Acción |
|---|---|
| `Enter` | Pasar al siguiente campo |
| `↑` `↓` / rueda del mouse | Subir o bajar el valor |
| `F5` | Traer del slicer |
| `F2` | Ajustes |
| `Ctrl + C` | Copiar presupuesto |
| `Esc` | Limpiar |

## Configuración

Los ajustes se guardan en `Calculadora3D.config.txt`, **en la misma carpeta que el .exe**, así podés llevarlo en un pendrive con tu configuración. Si esa carpeta no permite escribir (por ejemplo, `Archivos de programa`), se guarda en `%APPDATA%\Calculadora3D\`.

## Compilar desde el código

No hace falta Visual Studio: alcanza con el compilador de C# que trae Windows.

```powershell
powershell -ExecutionPolicy Bypass -File build.ps1
```

El ejecutable queda en `dist\Calculadora3D.exe`.

```
src/Calculadora3D.cs     código completo (WinForms, C# 5)
assets/icon.ico          ícono (se regenera con tools/make-icon.ps1)
build.ps1                script de compilación
docs/capturas/           imágenes del README
.github/workflows/       compilación automática y releases
```

### Publicar una versión

Al subir un tag `v*`, GitHub Actions compila el programa y crea el release con el `.exe` adjunto:

```powershell
git tag v1.0.0
git push origin v1.0.0
```

## Licencia

[MIT](LICENSE)
