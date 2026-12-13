-- ============================================================
-- PymeSoft · Migración desde la base legacy `bdpymes`
--
-- Requisitos:
--   1. La base `bdpymes` existe con el esquema anterior.
--   2. La base `pymesoft` ya se creó con db/pymesoft.sql.
--   3. Ejecutar sobre una copia; este script escribe en pymesoft.
--
-- Qué migra:
--   roles, usuarios, clientes, proveedores, artículos/presentaciones,
--   ventas, renglones, pagos y saldos de deudas.
--
-- Nota: los artículos legacy se agrupan en la categoría "Otros" y en la
-- unidad "Pieza"; después se pueden reclasificar desde el catálogo.
-- ============================================================

USE `pymesoft`;

-- ------------------------------------------------------------
-- Roles y usuarios
-- ------------------------------------------------------------

INSERT INTO `roles` (`codigo`, `nombre`, `descripcion`)
SELECT DISTINCT UPPER(`RolUsua`), UPPER(`RolUsua`), 'Rol migrado desde bdpymes'
FROM `bdpymes`.`usuarios`
WHERE `RolUsua` IS NOT NULL AND `RolUsua` <> ''
ON DUPLICATE KEY UPDATE `descripcion` = VALUES(`descripcion`);

INSERT INTO `usuarios` (`usuario`, `password_hash`, `nombre_completo`, `rol_id`, `activo`)
SELECT
  l.`NombUsua`,
  SHA2(l.`ClavUsua`, 256),
  l.`NombUsua`,
  r.`id`,
  1
FROM `bdpymes`.`usuarios` l
JOIN `roles` r ON r.`codigo` = UPPER(l.`RolUsua`)
ON DUPLICATE KEY UPDATE
  `password_hash` = VALUES(`password_hash`),
  `nombre_completo` = VALUES(`nombre_completo`),
  `rol_id` = VALUES(`rol_id`),
  `activo` = 1;

-- ------------------------------------------------------------
-- Clientes y proveedores
-- ------------------------------------------------------------

INSERT INTO `clientes` (`codigo`, `rfc`, `nombre`, `direccion`, `telefono`, `email`, `limite_credito`, `activo`)
SELECT
  CASE WHEN l.`IdClie` = 1 THEN 'PUBLICO' ELSE CONCAT('LEG-', l.`IdClie`) END,
  NULLIF(LEFT(REPLACE(l.`RFCClie`, '-', ''), 16), ''),
  l.`NombClie`,
  NULLIF(l.`DireClie`, ''),
  NULLIF(l.`TeleClie`, ''),
  NULLIF(l.`EmaiClie`, ''),
  0,
  1
FROM `bdpymes`.`clientes` l
ON DUPLICATE KEY UPDATE
  `rfc` = VALUES(`rfc`),
  `nombre` = VALUES(`nombre`),
  `direccion` = VALUES(`direccion`),
  `telefono` = VALUES(`telefono`),
  `email` = VALUES(`email`),
  `activo` = 1;

INSERT INTO `proveedores` (`codigo`, `rfc`, `nombre`, `contacto`, `direccion`, `telefono`, `email`, `activo`)
SELECT
  CONCAT('LEG-', l.`IdProv`),
  NULLIF(l.`RFCProv`, ''),
  l.`NombProv`,
  NULL,
  NULLIF(l.`DireProv`, ''),
  NULLIF(l.`TeleProv`, ''),
  NULLIF(l.`EmaiProv`, ''),
  1
FROM `bdpymes`.`proveedores` l
ON DUPLICATE KEY UPDATE
  `rfc` = VALUES(`rfc`),
  `nombre` = VALUES(`nombre`),
  `direccion` = VALUES(`direccion`),
  `telefono` = VALUES(`telefono`),
  `email` = VALUES(`email`),
  `activo` = 1;

-- ------------------------------------------------------------
-- Artículos legacy -> productos + presentaciones
-- ------------------------------------------------------------

INSERT INTO `productos` (`sku`, `nombre`, `categoria_id`, `marca`, `descripcion`, `activo`)
SELECT
  CONCAT('LEG-', l.`CodiArti`),
  l.`DescArti`,
  (SELECT `id` FROM `categorias` WHERE `codigo` = 'OTROS'),
  NULL,
  'Migrado desde bdpymes',
  1
FROM `bdpymes`.`articulos` l
ON DUPLICATE KEY UPDATE
  `nombre` = VALUES(`nombre`),
  `activo` = 1;

INSERT INTO `presentaciones`
  (`producto_id`, `sku`, `nombre`, `unidad_id`, `precio_compra`, `precio_venta`,
   `stock`, `stock_min`, `stock_max`, `predeterminada`, `activo`)
SELECT
  p.`id`,
  CONCAT('LEG-', l.`CodiArti`),
  'General',
  (SELECT `id` FROM `unidades_medida` WHERE `codigo` = 'PIEZA'),
  l.`PrecCompArti`,
  l.`PrecVentArti`,
  l.`ExisArti`,
  l.`StocMinArti`,
  l.`StocMaxArti`,
  1,
  1
FROM `bdpymes`.`articulos` l
JOIN `productos` p ON p.`sku` = CONCAT('LEG-', l.`CodiArti`)
ON DUPLICATE KEY UPDATE
  `precio_compra` = VALUES(`precio_compra`),
  `precio_venta` = VALUES(`precio_venta`),
  `stock` = VALUES(`stock`),
  `stock_min` = VALUES(`stock_min`),
  `stock_max` = VALUES(`stock_max`),
  `activo` = 1;

INSERT INTO `producto_proveedores`
  (`producto_id`, `presentacion_id`, `proveedor_id`, `codigo_proveedor`, `precio_compra`, `predeterminado`)
SELECT
  p.`id`,
  pr.`id`,
  pv.`id`,
  NULL,
  l.`PrecCompArti`,
  1
FROM `bdpymes`.`articulos` l
JOIN `productos` p ON p.`sku` = CONCAT('LEG-', l.`CodiArti`)
JOIN `presentaciones` pr ON pr.`sku` = CONCAT('LEG-', l.`CodiArti`)
JOIN `proveedores` pv ON pv.`codigo` = CONCAT('LEG-', l.`proveedores_IdProv`)
ON DUPLICATE KEY UPDATE
  `precio_compra` = VALUES(`precio_compra`),
  `predeterminado` = 1;

-- ------------------------------------------------------------
-- Ventas legacy
-- ------------------------------------------------------------

INSERT INTO `ventas`
  (`id`, `folio`, `cliente_id`, `usuario_id`, `fecha_hora`, `subtotal`, `iva`, `total`,
   `estado_id`, `metodo_pago_id`, `notas`)
SELECT
  l.`IdEncaTick`,
  CONCAT('LEG-', l.`IdEncaTick`),
  COALESCE(c.`id`, 1),
  COALESCE(u.`id`, 1),
  COALESCE(STR_TO_DATE(CONCAT(l.`FechTick`, ' ', l.`HoraTick`), '%d/%m/%y %H:%i'), '2024-01-01 00:00:00'),
  l.`TotaTick`,
  0,
  l.`TotaTick`,
  (SELECT `id` FROM `estados_venta` WHERE `codigo` = 'COMPLETADA'),
  (SELECT `id` FROM `metodos_pago` WHERE `codigo` = 'EFECTIVO'),
  'Migrado desde bdpymes'
FROM `bdpymes`.`encabezadoticket` l
LEFT JOIN `clientes` c ON c.`codigo` = CASE WHEN l.`clientes_IdClie` = 1 THEN 'PUBLICO' ELSE CONCAT('LEG-', l.`clientes_IdClie`) END
LEFT JOIN `usuarios` u ON u.`usuario` = (SELECT `NombUsua` FROM `bdpymes`.`usuarios` WHERE `IdUsu` = l.`usuarios_IdUsu`)
ON DUPLICATE KEY UPDATE
  `cliente_id` = VALUES(`cliente_id`),
  `usuario_id` = VALUES(`usuario_id`),
  `fecha_hora` = VALUES(`fecha_hora`),
  `subtotal` = VALUES(`subtotal`),
  `total` = VALUES(`total`),
  `notas` = VALUES(`notas`);

INSERT INTO `venta_detalles`
  (`id`, `venta_id`, `presentacion_id`, `descripcion`, `cantidad`, `precio_unitario`,
   `costo_unitario`, `descuento`, `subtotal`)
SELECT
  l.`IdContTick`,
  l.`encabezadoticket_IdEncaTick`,
  pr.`id`,
  CONCAT('Artículo ', l.`articulos_CodiArti`),
  l.`CantArti`,
  CASE WHEN l.`CantArti` > 0 THEN l.`TotaArti` / l.`CantArti` ELSE l.`TotaArti` END,
  0,
  0,
  l.`TotaArti`
FROM `bdpymes`.`contenidoticket` l
JOIN `presentaciones` pr ON pr.`sku` = CONCAT('LEG-', l.`articulos_CodiArti`)
ON DUPLICATE KEY UPDATE
  `venta_id` = VALUES(`venta_id`),
  `presentacion_id` = VALUES(`presentacion_id`),
  `cantidad` = VALUES(`cantidad`),
  `precio_unitario` = VALUES(`precio_unitario`),
  `subtotal` = VALUES(`subtotal`);

INSERT INTO `pagos_venta` (`venta_id`, `metodo_pago_id`, `monto`, `referencia`, `fecha_hora`, `usuario_id`)
SELECT
  l.`IdEncaTick`,
  (SELECT `id` FROM `metodos_pago` WHERE `codigo` = 'EFECTIVO'),
  l.`PagoTick`,
  'Migrado',
  COALESCE(STR_TO_DATE(CONCAT(l.`FechTick`, ' ', l.`HoraTick`), '%d/%m/%y %H:%i'), '2024-01-01 00:00:00'),
  COALESCE(u.`id`, 1)
FROM `bdpymes`.`encabezadoticket` l
LEFT JOIN `usuarios` u ON u.`usuario` = (SELECT `NombUsua` FROM `bdpymes`.`usuarios` WHERE `IdUsu` = l.`usuarios_IdUsu`)
WHERE l.`PagoTick` > 0;

-- ------------------------------------------------------------
-- Deudas legacy -> cuentas por cobrar
-- ------------------------------------------------------------

INSERT INTO `cuentas_por_cobrar`
  (`cliente_id`, `venta_id`, `monto_original`, `saldo`, `fecha_vencimiento`, `estado_id`)
SELECT
  COALESCE(c.`id`, 1),
  NULL,
  d.`CanDeu`,
  d.`CanDeu`,
  NULL,
  (SELECT `id` FROM `estados_cuenta` WHERE `codigo` = 'PENDIENTE')
FROM `bdpymes`.`deudas` d
LEFT JOIN `clientes` c ON c.`codigo` = CASE WHEN d.`clientes_IdClie` = 1 THEN 'PUBLICO' ELSE CONCAT('LEG-', d.`clientes_IdClie`) END
WHERE d.`CanDeu` > 0;

-- ------------------------------------------------------------
-- Bitácora de la migración
-- ------------------------------------------------------------

INSERT INTO `bitacora` (`usuario_id`, `accion`, `entidad`, `entidad_id`, `detalle`)
VALUES (1, 'MIGRACION', 'bdpymes', NULL, 'Migración legacy ejecutada');
