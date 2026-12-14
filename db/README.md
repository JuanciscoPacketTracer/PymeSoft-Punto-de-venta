# Base de datos PymeSoft v2

La base nueva se llama **`pymesoft`**. La base anterior **`bdpymes`** no se modifica.

## Archivos

| Archivo | Uso |
|---|---|
| `pymesoft.sql` | **Importar este.** Esquema completo + roles, permisos, usuarios demo e inventario inicial |
| `schema_v2.sql` | DDL fuente, sin inventario |
| `inventory_seed.sql` | Inventario generado (106 productos / 148 presentaciones) |
| `generate_inventory.py` | Lista fuente del inventario; regenera `inventory_seed.sql` |
| `migrate_from_bdpymes.sql` | Copia opcional de datos legacy a `pymesoft` |
| `upgrade_configuracion.sql` | Agrega la tabla de identidad a una base `pymesoft` anterior |

## Importar

```bash
mysql -u root -p < db/pymesoft.sql
```

En PowerShell:

```powershell
cmd /c "mysql -u root -p < db\pymesoft.sql"
```

El script elimina y recrea las tablas de `pymesoft`. No toca `bdpymes`.

## Migrar datos legacy

Con `bdpymes` todavía instalada:

```bash
mysql -u root -p < db/migrate_from_bdpymes.sql
```

La migración:

- conserva usuarios y convierte su contraseña a SHA-256;
- copia clientes, proveedores y artículos;
- agrupa los artículos legacy en la categoría `Otros` y la unidad `Pieza`;
- copia ventas, renglones, pagos y saldos de `deudas` a `cuentas_por_cobrar`.

Ejecútala una sola vez. Los pagos y las cuentas no tienen una restricción única que impida duplicarlos si se vuelve a correr.

## Inventario

El catálogo cubre las 9 categorías solicitadas:

1. Sabritas y Botanas
2. Galletas
3. Panes
4. Verduras
5. Frituras y Mandado
6. Nevera y Helados
7. Bebidas
8. Dulces
9. Cigarros y Otros
10. Otros (para artículos migrados)

Cada producto puede tener varias presentaciones. Por ejemplo, Coca-Cola tiene lata de 355 ml, botella de 600 ml, 1.25 L y 2.5 L. La unidad de venta se guarda en `presentaciones.unidad_id` y el contenido en `contenido_cantidad`/`contenido_unidad_id`.

Los precios y existencias del inventario inicial están en cero para capturarlos desde la operación real.

## Regenerar el inventario

```bash
python db/generate_inventory.py
```

Genera `db/inventory_seed.sql`. Después hay que reconstruir `db/pymesoft.sql` sustituyendo el bloque `-- __INVENTORY__` de `schema_v2.sql` por ese archivo.

## Usuarios demo

| Usuario | Contraseña | Rol |
|---|---|---|
| `admin` | `admin123` | Administrador |
| `supervisor` | `super123` | Supervisor |
| `operador` | `oper123` | Operador |

Cambia estas contraseñas antes de operar con datos reales.

## Tablas principales

- Seguridad: `roles`, `permisos`, `rol_permisos`, `usuarios`
- Catálogo: `categorias`, `unidades_medida`, `productos`, `presentaciones`, `proveedores`, `producto_proveedores`
- Inventario: `tipos_movimiento`, `movimientos_inventario`
- Ventas: `ventas`, `venta_detalles`, `pagos_venta`, `metodos_pago`, `estados_venta`
- Cartera: `cuentas_por_cobrar`, `pagos_cuenta`, `estados_cuenta`
- Auditoría: `bitacora`
- Configuración: `configuracion` (nombre del producto, colores e icono)

Vistas: `v_inventario`, `v_stock_bajo`, `v_ventas_diarias`, `v_cartera`, `v_productos_mas_vendidos`, `v_ventas_por_usuario`.

## Configuración de identidad

La tabla `configuracion` guarda:

| Clave | Valor inicial | Uso |
|---|---|---|
| `producto_nombre` | `Pymesoft` | Nombre visible en ventanas, menú, acceso y ticket |
| `color_primario` | `#7CBEE8` | Botones y acentos principales |
| `color_secundario` | `#FFD366` | Botones y superficies secundarias |
| `color_acento` | `#A8D8F5` | Fondos y superficies de apoyo |
| `logo_path` | `NULL` | Ruta del logo original; el `.ico` se genera en la misma carpeta |

La pantalla **Configuración → Identidad del producto** permite editar el nombre, elegir un icono y seleccionar los tres colores con un selector RGB. El logo se copia a `%APPDATA%\Pymesoft\branding\logo.*` y se genera automáticamente un `logo.ico` multirresolución para las ventanas y la barra de tareas.

## Errores de importación

Si al importar aparece:

```text
#1050 - Table 'bitacora' already exists
```

significa que la tabla ya existe en la base de destino. No es un error de la aplicación ni se perdió información.

- Para actualizar una base existente, no importes un volcado de estructura completo; usa `upgrade_configuracion.sql` para la configuración.
- Para recrear la base desde cero, respalda primero y ejecuta `db/pymesoft.sql` (incluye `DROP TABLE IF EXISTS`).
- Si estás importando un respaldo completo sobre una base que ya tiene tablas, importa en una base nueva, por ejemplo `pymesoft_nueva`, y cambia la conexión.

## Nota sobre MySQL 8

El proyecto usa `MySql.Data` 6.5.4, que no soporta el plugin de autenticación `caching_sha2_password`. Si tu usuario de MySQL 8 no puede conectarse, créalo con `mysql_native_password` o actualiza el conector.
