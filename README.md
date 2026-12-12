<p align="center">
  <img src="Resources/PyMeSoftJuan_Punto_de_Venta.png" alt="Logo de PymeSoft" width="120">
</p>

<h1 align="center">PymeSoft · Punto de venta</h1>

<p align="center">
  Punto de venta de escritorio para pequeñas y medianas empresas: catálogos, ventas, tickets y la base para un módulo de KPIs que apoye la toma de decisiones.
</p>

---

## Contenido

- [Descripción](#descripción)
- [Estado del proyecto](#estado-del-proyecto)
- [Contexto académico](#contexto-académico)
- [Funcionalidades](#funcionalidades)
- [Diseño de interfaz y experiencia de uso](#diseño-de-interfaz-y-experiencia-de-uso)
- [Stack tecnológico](#stack-tecnológico)
- [Estructura del repositorio](#estructura-del-repositorio)
- [Requisitos previos](#requisitos-previos)
- [Puesta en marcha](#puesta-en-marcha)
- [Roles y permisos](#roles-y-permisos)
- [Modelo de datos](#modelo-de-datos)
- [Flujo de venta](#flujo-de-venta)
- [Roadmap 2026: KPIs](#roadmap-2026-kpis)
- [Deuda técnica conocida](#deuda-técnica-conocida)
- [Seguridad](#seguridad)
- [Notas de la revisión 2026](#notas-de-la-revisión-2026)
- [Créditos](#créditos)
- [Licencia](#licencia)

## Descripción

**PymeSoft** es un sistema de punto de venta (POS) para PyMEs desarrollado en C# con Windows Forms y MySQL. Permite administrar los catálogos de la operación, registrar ventas de mostrador, generar tickets e imprimirlos, controlar existencias y llevar el crédito de los clientes.

El proyecto nació como un ejercicio académico y se retoma en 2026 con un alcance nuevo: **convertir los datos que ya genera el punto de venta en indicadores (KPIs) útiles para decidir** —qué se vende, cuánto margen deja, qué producto se está agotando, quién debe y cómo se comportan las ventas en el tiempo.

## Estado del proyecto

| Módulo | Estado | Notas |
|---|---|---|
| Acceso de usuarios | Funcional | Login contra la tabla `usuarios`; contraseña en texto plano |
| Catálogo de clientes | Funcional | Alta, consulta, edición y baja |
| Catálogo de proveedores | Funcional | Alta, consulta, edición y baja |
| Catálogo de artículos | Funcional | Precios, existencias, stock mínimo/máximo y proveedor |
| Catálogo de usuarios | Funcional | Roles ADMINISTRADOR, SUPERVISOR y OPERADOR |
| Punto de venta | Funcional | Carrito, IVA opcional, pago en efectivo o crédito |
| Ticket e impresión | Funcional | Ticket angosto con logo; impresora configurada en código |
| Respaldo de base de datos | Funcional | Genera un `.sql` en `Respaldos/` con `mysqldump` |
| Reportes | Funcional | Consulta de artículos y clientes con búsqueda, filtro y exportación CSV |
| Configuración | Funcional | Consulta la conexión y permite probarla; la edición queda pendiente |
| KPIs y tablero | Planeado | Alcance principal de la reactivación 2026 |
| Pruebas automatizadas | No implementado | Sin proyecto de pruebas |

## Contexto académico

El proyecto se inició en **2024** en las materias **Ingeniería de Software I** e **Ingeniería de Software II**, impartidas por el **Dr. Fernando Campos Camacho**. En **2026** se retoma para evolucionarlo hacia un punto de venta con indicadores de negocio.

## Funcionalidades

### Implementadas

- **Acceso por roles.** El menú se adapta al rol del usuario que inicia sesión.
- **Catálogos.** Clientes, proveedores, artículos y usuarios con operaciones CRUD desde formularios Windows Forms.
- **Inventario básico.** Cada artículo guarda costo, precio de venta, existencia actual, stock mínimo y máximo.
- **Ventas de mostrador.** Captura por código de artículo, cantidades, cálculo de subtotal, IVA del 16 % opcional y cambio.
- **Venta a crédito.** Si el pago es menor al total, el saldo se acumula en la tabla `deudas`.
- **Ticket de venta.** Se genera con `ClsTicket` (GDI+) e incluye logo, folio, cliente, artículos, totales y datos de la tienda.
- **Respaldo.** Copia la base a un archivo con fecha y hora usando `mysqldump`.
- **Reportes.** Reporte general de artículos (con filtro por proveedor) y de clientes, con búsqueda y exportación a CSV.
- **Configuración.** Muestra los datos de conexión y permite comprobar la conexión a MySQL.
- **Interfaz unificada.** Tema azul/amarillo pastel, controles redondeados, iconos, tarjetas y orden de tabulación explícito.

### Pendientes o incompletas

- **Edición de configuración.** La conexión se lee de `ClsServidor.cs`; todavía no se guarda desde la interfaz.
- **KPIs.** No existe todavía un modelo analítico ni un tablero.
- **Endurecimiento.** No hay consultas parametrizadas, hash de contraseñas, transacciones ni pruebas.

## Stack tecnológico

| Componente | Detalle |
|---|---|
| Lenguaje | C# |
| Interfaz | Windows Forms (WinForms) |
| Plataforma | .NET Framework 4.0, compilación `x86` |
| Base de datos | MySQL 5.7 o superior |
| Conector | `MySql.Data` 6.5.4 (incluido en `lib/`) |
| Reportes | Consultas SQL, `DataGridView` y exportación CSV; RDLC y `desarrollofacil` quedan como legado |
| Impresión | `System.Drawing.Printing` (ticket de 80 mm) |
| Control de versiones | Git |

## Diseño de interfaz y experiencia de uso

La interfaz se rediseñó en 2026 con una identidad **azul y amarillo pastel**, superficies claras, controles redondeados e iconos de Segoe MDL2 Assets. La prioridad es que la operación diaria sea legible y rápida: jerarquía clara, acciones primarias visibles y estados deshabilitados explícitos.

> Para replicar este rediseño en otro proyecto de C#/WinForms, usa el playbook reutilizable: [docs/UI_REDESIGN_PLAYBOOK.md](docs/UI_REDESIGN_PLAYBOOK.md) (English + 中文).

### Sistema de diseño

| Archivo | Responsabilidad |
|---|---|
| `UI/Theme.cs` | Paleta semántica, tipografía y medidas; valores inmutables |
| `UI/Icons.cs` | Glifos MDL2 centralizados para no repetir códigos |
| `UI/Ui.cs` | Dibujo de esquinas redondeadas, tarjetas, grillas y formato de moneda |
| `UI/UiPage.cs` | Shell común: encabezado, botón Volver, acciones y área de contenido |
| `UI/Controls/UiButton.cs` | Botón redondeado con icono y estados normal, hover, presionado y deshabilitado |
| `UI/Controls/UiTextBox.cs` | Campo con borde redondeado, icono, placeholder y foco visible |
| `UI/Controls/UiComboBox.cs` | Combo con lista desplegable propia y el mismo lenguaje visual |
| `UI/Controls/UiCard.cs` | Tarjeta con esquinas redondeadas y borde suave |
| `UI/Controls/UiBadge.cs` | Etiquetas de estado (consulta, edición, folio) |
| `UI/Controls/UiCheckBox.cs` | Casilla dibujada con el tema |

La clase anterior `Estilos` concentraba colores y comportamiento en métodos estáticos y suscribía eventos anónimos a cada control. Eso impide quitar los manejadores, no cubre los estados deshabilitado/presionado y no resuelve la ubicación de los controles. El rediseño separa responsabilidades:

- `Theme` contiene solo tokens (no lógica).
- Cada control encapsula su dibujo y su estado.
- `UiPage` y los contenedores `TableLayoutPanel`/`FlowLayoutPanel` resuelven posición y jerarquía.
- Cada formulario declara su máquina de estados (`Ver`, `Nuevo`, `Editar`) y su orden de tabulación.

### Paleta

| Token | Color | Uso |
|---|---|---|
| Azul pastel | `#A8D8F5` | Acción primaria y acentos de navegación |
| Amarillo pastel | `#FFE29A` | Acción secundaria y estados de edición |
| Fondo | `#F5F9FD` | Fondo general |
| Superficie | `#FFFFFF` | Tarjetas y campos |
| Texto | `#20304A` | Texto principal |
| Texto secundario | `#64748B` | Ayudas y etiquetas |
| Peligro | `#F3A7A7` | Eliminar y advertencias |
| Éxito | `#A7E3C4` | Confirmaciones y cambio |

### ¿Por qué controles propios y no una librería?

Se evaluaron alternativas como **Krypton Toolkit**, **ReaLTaiizor**, **Guna/Bunifu** y controles comerciales. Para este proyecto, que sigue en .NET Framework 4.0 y no usa NuGet, los controles propios evitan dependencias y licencias nuevas, y permiten controlar por completo el dibujo y los estados. Si el proyecto migra a .NET 8, conviene evaluar WPF con MahApps/MaterialDesign o una interfaz web.

### Orden de tabulación y flujos

| Pantalla | Orden principal | Estados de los botones |
|---|---|---|
| Acceso | Usuario → Contraseña → Ingresar | Ingresar se habilita cuando ambos campos tienen contenido |
| Clientes y proveedores | RFC → Nombre → Dirección → Teléfono → Email → Guardar → Cancelar → búsqueda → grilla | Nuevo habilita campos y Guardar; Editar/Eliminar se habilitan al seleccionar una fila |
| Artículos | Código → Descripción → precios → existencias → proveedor → acciones | El código solo se edita al crear; el mínimo debe ser menor al máximo; no se elimina un artículo con ventas |
| Usuarios | Usuario → Contraseña → Rol → acciones | No se puede eliminar el usuario en sesión ni el último administrador |
| Ventas | Cliente → Código → Cantidad → Agregar → carrito → IVA → Pago → Cobrar/Crédito | Cobrar se habilita cuando el pago cubre el total; Crédito solo para clientes que no son público general |
| Reportes | Búsqueda → filtro → Actualizar → Exportar CSV → grilla | Exportar se habilita cuando hay filas |



## Estructura del repositorio

```text
PymeSoftJuan/
├── db/
│   └── bdpymes.sql              # Esquema + datos de demostración (sin datos reales)
├── lib/
│   ├── desarrollofacil.dll      # Dependencia legado de reportes
│   └── MySql.Data.dll           # Conector MySQL 6.5.4
├── UI/                          # Sistema de diseño
│   ├── Theme.cs                 # Tokens de color, tipografía y medidas
│   ├── Icons.cs                 # Glifos MDL2
│   ├── Ui.cs                    # Utilidades de dibujo y formato
│   ├── UiPage.cs                # Shell de formularios
│   └── Controls/                # Botones, campos, combos, tarjetas y badges
├── Properties/                  # AssemblyInfo, Resources y Settings
├── Resources/                   # Imágenes del proyecto y logo del ticket
├── ClsServidor.cs               # Datos de conexión usados por el respaldo
├── ClsTicket.cs                 # Construcción e impresión del ticket
├── miclase.cs                   # Acceso a datos y utilidades (conexión, SQL, folios)
├── Program.cs                   # Punto de entrada (abre FrmAcceso)
├── frmAcceso.cs                 # Inicio de sesión
├── frmMenu.cs                   # Tablero principal y respaldo de la base
├── frmClientes.cs               # CRUD de clientes
├── frmProveedores.cs            # CRUD de proveedores
├── frmArticulos.cs              # CRUD de artículos
├── frmUsuarios.cs               # CRUD de usuarios y roles
├── FrmVentas.cs                 # Punto de venta, crédito e impresión
├── frmRGA.cs / frmRGC.cs        # Reportes de artículos y clientes
├── FrmConfig.cs                 # Conexión y acerca de
├── rga.rdlc / rga.xsd           # Definición de reporte y dataset
├── PymeSoftJuan.csproj
└── PymeSoftJuan.sln
```

Las carpetas `bin/` y `obj/` se generan al compilar y están excluidas por `.gitignore`. Las DLL de `lib/` sí se versionan porque el proyecto no las restaura automáticamente.

## Requisitos previos

- Windows 10 u 11.
- **.NET Framework 4.0** (o superior) y MSBuild. También puedes abrir la solución con Visual Studio 2019/2022.
- **MySQL 5.7+** en ejecución.
- Cliente `mysql` y `mysqldump` en el `PATH` para importar la base y generar respaldos.
- Una impresora instalada. El código usa `Microsoft Print to PDF` por defecto; si no existe, hay que cambiarla en `FrmVentas.cs`.

## Puesta en marcha

### 1. Clonar el repositorio

```bash
git clone <url-del-repositorio> PymeSoftJuan
cd PymeSoftJuan
```

### 2. Crear e importar la base de datos

El script crea la base `bdpymes`, las siete tablas y datos de demostración:

```bash
mysql -u root -p < db/bdpymes.sql
```

En PowerShell la redirección `<` no funciona; usa:

```powershell
cmd /c "mysql -u root -p < db\bdpymes.sql"
```

También puedes abrir el archivo con MySQL Workbench y ejecutarlo.

> **Atención:** el script incluye `DROP TABLE IF EXISTS` para cada tabla. Si ya tienes datos en `bdpymes`, genera un respaldo antes de ejecutarlo.

### 3. Configurar la conexión

La cadena de conexión está en dos lugares y deben coincidir:

- `miclase.cs`, línea 15.
- `ClsServidor.cs`, líneas 10 a 13 (la usa el respaldo).

```csharp
public static string conexion = "server=127.0.0.1;userid=root;password=rootroot;database=bdpymes";
```

| Parámetro | Valor de ejemplo | Descripción |
|---|---|---|
| `server` | `127.0.0.1` | Host de MySQL |
| `userid` | `root` | Usuario de MySQL |
| `password` | `rootroot` | Contraseña |
| `database` | `bdpymes` | Base de datos |

> Cambia estas credenciales por las de tu instalación. No uses `root` en producción. Consulta la sección [Seguridad](#seguridad).

### 4. Compilar

**Visual Studio**

1. Abre `PymeSoftJuan.sln`.
2. Selecciona `Debug` y `x86`.
3. Compila con **Build → Build Solution**.

Si Visual Studio ofrece redirigir el proyecto a una versión más reciente de .NET Framework, puedes aceptar 4.7.2 o 4.8; el código no depende de APIs exclusivas de 4.0.

**Línea de comandos**

```powershell
& "C:\Windows\Microsoft.NET\Framework\v4.0.30319\MSBuild.exe" PymeSoftJuan.sln /p:Configuration=Debug /p:Platform=x86
```

La compilación fue verificada con MSBuild 4.0 en la configuración `Debug|x86`.

### 5. Ejecutar

```powershell
.\bin\Debug\PymeSoftJuan.exe
```

O presiona **F5** en Visual Studio.

### Credenciales de demostración

| Usuario | Contraseña | Rol |
|---|---|---|
| `admin` | `admin123` | ADMINISTRADOR |
| `supervisor` | `super123` | SUPERVISOR |
| `operador` | `oper123` | OPERADOR |

Estas cuentas son solo para desarrollo. Cámbialas antes de usar el sistema con datos reales.

## Roles y permisos

| Rol | Acceso |
|---|---|
| **ADMINISTRADOR** | Todos los módulos: catálogos, usuarios, ventas, reportes y configuración |
| **SUPERVISOR** | Catálogos, ventas, reportes y configuración; no ve usuarios |
| **OPERADOR** | Ventas y reportes; no ve usuarios, clientes, proveedores ni artículos |

Los permisos se aplican **solo ocultando opciones del menú**. No hay validación en la capa de datos, por lo que un usuario podría seguir invocando operaciones si tuviera acceso al binario o a la base.

## Modelo de datos

| Tabla | Campos principales | Propósito |
|---|---|---|
| `articulos` | `CodiArti` (PK), `DescArti`, `PrecCompArti`, `PrecVentArti`, `ExisArti`, `StocMinArti`, `StocMaxArti`, `proveedores_IdProv` | Catálogo e inventario |
| `proveedores` | `IdProv` (PK), `RFCProv`, `NombProv`, `DireProv`, `TeleProv`, `EmaiProv` | Catálogo de proveedores |
| `clientes` | `IdClie` (PK), `RFCClie`, `NombClie`, `DireClie`, `TeleClie`, `EmaiClie` | Catálogo de clientes |
| `usuarios` | `IdUsu` (PK), `NombUsua`, `ClavUsua`, `RolUsua` | Acceso y roles |
| `encabezadoticket` | `IdEncaTick` (PK), `TotaTick`, `PagoTick`, `CambTick`, `FechTick`, `HoraTick`, `clientes_IdClie`, `usuarios_IdUsu` | Totales de cada venta |
| `contenidoticket` | `IdContTick` (PK), `CantArti`, `TotaArti`, `articulos_CodiArti`, `encabezadoticket_IdEncaTick` | Renglones de la venta |
| `deudas` | `CanDeu`, `clientes_IdClie` | Saldo pendiente por cliente |

Detalles relevantes del esquema actual:

- Los importes usan `float`, no `decimal`.
- `FechTick` y `HoraTick` son `varchar`; la fecha se guarda como `dd/MM/yy`.
- El costo del artículo no se congela en el ticket, así que recalcular utilidades históricas con `PrecCompArti` puede dar resultados distintos a los del momento de la venta.
- `deudas` guarda un solo saldo por cliente, sin historial de abonos.

## Flujo de venta

1. El usuario inicia sesión en `FrmAcceso`; se consulta `usuarios` y se abre `frmMenu`.
2. En **Ventas**, se elige al cliente. El cliente `1` es **PÚBLICO EN GENERAL**.
3. Se captura el código del artículo y se presiona `Enter`. El sistema muestra descripción y precio, y valida la existencia.
4. Se indica la cantidad y se presiona **Agregar**. El renglón aparece en el carrito; el inventario todavía no se descuenta.
5. Se puede quitar un renglón, marcar **Incluir IVA (16 %)** y revisar subtotal, IVA y total.
6. Se captura el pago. **Cobrar** se habilita cuando el pago cubre el total; si el cliente no es público general y el pago es menor, se habilita **Cargar a crédito**.
7. Al confirmar, se insertan `encabezadoticket` y `contenidoticket`, se descuenta el inventario, se registra la deuda si aplica y se imprime el ticket.
8. Si el formulario se cierra con artículos en el carrito, se pide confirmación; como el inventario se descuenta al cobrar, no hay ajustes que revertir.

## Roadmap 2026: KPIs

El objetivo es que el punto de venta no solo registre operaciones, sino que las convierta en información para decidir. Propuesta de trabajo:

### Fase 1 · Fundamentos técnicos

- Parametrizar todas las consultas SQL.
- Guardar contraseñas con hash (PBKDF2, bcrypt o Argon2).
- Mover la configuración y credenciales fuera del código.
- Envolver la venta (encabezado, renglones e inventario) en una transacción.
- Cambiar importes a `decimal` y fechas a `DATE`/`DATETIME`.

### Fase 2 · Modelo analítico

- Guardar el costo unitario al momento de la venta.
- Registrar forma de pago y estado del ticket (pagado, crédito, cancelado).
- Normalizar `deudas` con historial de abonos.
- Crear vistas SQL o consultas base para los indicadores.

### Fase 3 · KPIs propuestos

| KPI | Definición | Decisión que apoya |
|---|---|---|
| Ventas del día / mes | Suma de `TotaTick` en el periodo | Dimensionar la operación |
| Ticket promedio | Ventas / número de tickets | Medir el valor por cliente |
| Margen bruto | Ventas − costo de lo vendido | Saber si el negocio gana |
| Productos más vendidos | Unidades e importe por artículo | Comprar y promover mejor |
| Rotación de inventario | Unidades vendidas / inventario promedio | Liberar capital detenido |
| Stock crítico | Artículos con `ExisArti <= StocMinArti` | Anticipar quiebres |
| Cartera por cobrar | Suma de `CanDeu` por cliente y antigüedad | Cobrar a tiempo |
| Ventas por usuario | Importe y tickets por vendedor | Evaluar desempeño |
| Crecimiento | Variación contra el periodo anterior | Detectar tendencias |
| Contribución por proveedor | Margen por proveedor | Negociar compras |

### Fase 4 · Visualización y operación

- Tablero con gráficas (ventas por día, top de productos, margen, cartera).
- Exportación a PDF/Excel y envío programado.
- Respaldos automáticos y bitácora de operaciones.
- Pruebas automatizadas y integración continua.

## Deuda técnica conocida

| Área | Situación actual | Impacto |
|---|---|---|
| Seguridad SQL | Consultas armadas por concatenación de cadenas | Vulnerable a inyección SQL |
| Autenticación | Contraseñas en texto plano y comparación directa | Riesgo si se filtra la base |
| Configuración | Credenciales fijas en `miclase.cs` y `ClsServidor.cs` | Difícil de desplegar y de proteger |
| Integridad | Sin transacciones; venta, renglones e inventario se actualizan por separado | Datos inconsistentes ante un error |
| Inventario | El stock se descuenta al cobrar, pero sin transacción con el ticket | inconsistencia si falla una parte del cobro |
| Dinero | `float` en precios y totales | Errores de redondeo |
| Fechas | `varchar` en lugar de tipos de fecha | Dificulta reportes y comparaciones |
| Reportes | Consultas directas y CSV; sin tablero ni visor RDLC | Falta la capa analítica de KPIs |
| Interfaz | Los diálogos de confirmación siguen siendo `MessageBox` nativos | Ruptura menor con la identidad visual |
| Impresión | Impresora y datos de la tienda fijos en el código | Requiere recompilar para cambiar |
| Arquitectura | Acceso a datos dentro de los formularios y conexión estática | Difícil de probar y mantener |
| Pruebas | Sin pruebas unitarias ni de integración | Cambios con riesgo alto |
| Plataforma | .NET Framework 4.0 y WinForms | Deuda de plataforma a mediano plazo |

## Seguridad

- Cambia las contraseñas de demostración antes de operar con datos reales.
- No publiques respaldos reales. `Respaldos/`, `bin/` y `obj/` están ignorados por Git.
- El script `db/bdpymes.sql` contiene **datos ficticios**; el respaldo original de 2024 tenía información personal y no debe versionarse.
- Crea un usuario de MySQL con permisos solo sobre `bdpymes`; no uses `root` en producción.
- Las consultas actuales son vulnerables a inyección SQL. No expongas la aplicación a redes no confiables hasta parametrizarlas.
- Restringe MySQL a `localhost` mientras el sistema no tenga una capa de autenticación y rediseño de seguridad.

## Notas de la revisión 2026

Cambios realizados al retomar el repositorio:

- Se agregó `.gitignore` y `.gitattributes` para excluir compilados, archivos de Visual Studio, respaldos y temporales.
- Se agregó este `README.md` con arquitectura, puesta en marcha y roadmap.
- Se creó `PymeSoftJuan.sln` dentro del proyecto para que el repositorio sea autocontenido.
- Se movieron las dependencias a `lib/` y se corrigieron sus `HintPath` en el `.csproj`.
- Se corrigió la referencia a `Form1` (inexistente) por `frmAcceso`, que es el formulario real de inicio.
- Se agregó el logo del ticket como contenido copiado a la salida.
- Se creó `db/bdpymes.sql` a partir del esquema original, con datos de demostración saneados.
- Se verificó la compilación en `Debug|x86`.
- Se ajustó el formato de fecha del ticket a `dd/MM/yy` para que quepa en `FechTick` (`varchar(8)`) y coincida con los datos históricos.
- Se rediseñaron las diez pantallas con un sistema de diseño propio: `Theme`, controles redondeados, iconos MDL2, tarjetas y un shell común.
- Se reemplazaron las cinco listas sincronizadas de Ventas por un carrito en `DataGridView` y se movió el descuento de inventario al momento de cobrar.
- Se agregaron estados explícitos de botones en los catálogos (ver, nuevo, editar), validaciones y protecciones para no eliminar artículos con ventas, el usuario en sesión o el último administrador.
- Se convirtieron los reportes en consultas con búsqueda, filtro y exportación CSV; Configuración ahora prueba la conexión a MySQL.
- Se completó el orden de tabulación y se omitieron los campos de solo lectura del recorrido con Tab.

## Créditos

- **Autor:** Juan Francisco Hernández Camacho.
- **Origen académico:** proyecto iniciado en 2024 en las materias Ingeniería de Software I e Ingeniería de Software II, impartidas por el Dr. Fernando Campos Camacho.
- **Reactivación:** 2026, con el alcance de incorporar KPIs para la toma de decisiones.

## Licencia

Este repositorio no tiene una licencia definida todavía. Antes de publicarlo o reutilizarlo, agrega una licencia (por ejemplo, MIT) y acuerda los créditos con las personas que participaron en el proyecto.
