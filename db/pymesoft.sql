-- ============================================================
-- PymeSoft · Esquema de base de datos v2
-- MySQL 8.0+
--
-- Base nueva: pymesoft
-- La base anterior (bdpymes) NO se modifica.
--
-- ATENCIÓN: este script elimina y recrea las tablas de `pymesoft`.
-- Para conservar datos de `bdpymes`, usa db/migrate_from_bdpymes.sql.
--
-- Importar:
--   mysql -u root -p < db/pymesoft.sql
-- ============================================================

CREATE DATABASE IF NOT EXISTS `pymesoft`
  DEFAULT CHARACTER SET utf8mb4
  COLLATE utf8mb4_general_ci;

USE `pymesoft`;

SET NAMES utf8mb4;
SET FOREIGN_KEY_CHECKS = 0;

DROP VIEW IF EXISTS `v_productos_mas_vendidos`;
DROP VIEW IF EXISTS `v_ventas_por_usuario`;
DROP VIEW IF EXISTS `v_cartera`;
DROP VIEW IF EXISTS `v_ventas_diarias`;
DROP VIEW IF EXISTS `v_stock_bajo`;
DROP VIEW IF EXISTS `v_inventario`;

DROP TABLE IF EXISTS `configuracion`;
DROP TABLE IF EXISTS `bitacora`;
DROP TABLE IF EXISTS `pagos_cuenta`;
DROP TABLE IF EXISTS `cuentas_por_cobrar`;
DROP TABLE IF EXISTS `pagos_venta`;
DROP TABLE IF EXISTS `venta_detalles`;
DROP TABLE IF EXISTS `ventas`;
DROP TABLE IF EXISTS `movimientos_inventario`;
DROP TABLE IF EXISTS `producto_proveedores`;
DROP TABLE IF EXISTS `presentaciones`;
DROP TABLE IF EXISTS `productos`;
DROP TABLE IF EXISTS `proveedores`;
DROP TABLE IF EXISTS `clientes`;
DROP TABLE IF EXISTS `usuarios`;
DROP TABLE IF EXISTS `rol_permisos`;
DROP TABLE IF EXISTS `permisos`;
DROP TABLE IF EXISTS `roles`;
DROP TABLE IF EXISTS `categorias`;
DROP TABLE IF EXISTS `unidades_medida`;
DROP TABLE IF EXISTS `estados_cuenta`;
DROP TABLE IF EXISTS `tipos_movimiento`;
DROP TABLE IF EXISTS `metodos_pago`;
DROP TABLE IF EXISTS `estados_venta`;

SET FOREIGN_KEY_CHECKS = 1;

-- ------------------------------------------------------------
-- Seguridad: roles y permisos
-- ------------------------------------------------------------

CREATE TABLE `roles` (
  `id` INT NOT NULL AUTO_INCREMENT,
  `codigo` VARCHAR(32) NOT NULL,
  `nombre` VARCHAR(64) NOT NULL,
  `descripcion` VARCHAR(255) NULL,
  `activo` TINYINT(1) NOT NULL DEFAULT 1,
  `created_at` TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `updated_at` TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  PRIMARY KEY (`id`),
  UNIQUE KEY `uq_roles_codigo` (`codigo`),
  UNIQUE KEY `uq_roles_nombre` (`nombre`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE `permisos` (
  `id` INT NOT NULL AUTO_INCREMENT,
  `codigo` VARCHAR(64) NOT NULL,
  `nombre` VARCHAR(96) NOT NULL,
  `modulo` VARCHAR(48) NOT NULL,
  `descripcion` VARCHAR(255) NULL,
  PRIMARY KEY (`id`),
  UNIQUE KEY `uq_permisos_codigo` (`codigo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE `rol_permisos` (
  `rol_id` INT NOT NULL,
  `permiso_id` INT NOT NULL,
  PRIMARY KEY (`rol_id`, `permiso_id`),
  CONSTRAINT `fk_rol_permisos_rol` FOREIGN KEY (`rol_id`) REFERENCES `roles` (`id`) ON DELETE CASCADE,
  CONSTRAINT `fk_rol_permisos_permiso` FOREIGN KEY (`permiso_id`) REFERENCES `permisos` (`id`) ON DELETE CASCADE
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE `usuarios` (
  `id` INT NOT NULL AUTO_INCREMENT,
  `usuario` VARCHAR(50) NOT NULL,
  `password_hash` CHAR(64) NOT NULL,
  `nombre_completo` VARCHAR(120) NOT NULL,
  `rol_id` INT NOT NULL,
  `activo` TINYINT(1) NOT NULL DEFAULT 1,
  `ultimo_acceso` DATETIME NULL,
  `created_at` TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `updated_at` TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  PRIMARY KEY (`id`),
  UNIQUE KEY `uq_usuarios_usuario` (`usuario`),
  KEY `idx_usuarios_rol` (`rol_id`),
  CONSTRAINT `fk_usuarios_rol` FOREIGN KEY (`rol_id`) REFERENCES `roles` (`id`) ON DELETE RESTRICT
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- ------------------------------------------------------------
-- Catálogo: categorías, unidades, productos y presentaciones
-- ------------------------------------------------------------

CREATE TABLE `categorias` (
  `id` INT NOT NULL AUTO_INCREMENT,
  `codigo` VARCHAR(32) NOT NULL,
  `nombre` VARCHAR(96) NOT NULL,
  `descripcion` VARCHAR(255) NULL,
  `orden` INT NOT NULL DEFAULT 0,
  `activo` TINYINT(1) NOT NULL DEFAULT 1,
  PRIMARY KEY (`id`),
  UNIQUE KEY `uq_categorias_codigo` (`codigo`),
  UNIQUE KEY `uq_categorias_nombre` (`nombre`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE `unidades_medida` (
  `id` INT NOT NULL AUTO_INCREMENT,
  `codigo` VARCHAR(16) NOT NULL,
  `nombre` VARCHAR(48) NOT NULL,
  `abreviatura` VARCHAR(12) NOT NULL,
  `permite_decimales` TINYINT(1) NOT NULL DEFAULT 0,
  `activo` TINYINT(1) NOT NULL DEFAULT 1,
  PRIMARY KEY (`id`),
  UNIQUE KEY `uq_unidades_codigo` (`codigo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE `productos` (
  `id` INT NOT NULL AUTO_INCREMENT,
  `sku` VARCHAR(32) NOT NULL,
  `nombre` VARCHAR(120) NOT NULL,
  `categoria_id` INT NOT NULL,
  `marca` VARCHAR(80) NULL,
  `descripcion` VARCHAR(255) NULL,
  `activo` TINYINT(1) NOT NULL DEFAULT 1,
  `created_at` TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `updated_at` TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  PRIMARY KEY (`id`),
  UNIQUE KEY `uq_productos_sku` (`sku`),
  KEY `idx_productos_categoria` (`categoria_id`),
  KEY `idx_productos_nombre` (`nombre`),
  CONSTRAINT `fk_productos_categoria` FOREIGN KEY (`categoria_id`) REFERENCES `categorias` (`id`) ON DELETE RESTRICT
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE `proveedores` (
  `id` INT NOT NULL AUTO_INCREMENT,
  `codigo` VARCHAR(32) NULL,
  `rfc` VARCHAR(16) NULL,
  `nombre` VARCHAR(96) NOT NULL,
  `contacto` VARCHAR(96) NULL,
  `direccion` VARCHAR(160) NULL,
  `telefono` VARCHAR(24) NULL,
  `email` VARCHAR(96) NULL,
  `activo` TINYINT(1) NOT NULL DEFAULT 1,
  `created_at` TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `updated_at` TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  PRIMARY KEY (`id`),
  UNIQUE KEY `uq_proveedores_codigo` (`codigo`),
  KEY `idx_proveedores_nombre` (`nombre`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE `presentaciones` (
  `id` INT NOT NULL AUTO_INCREMENT,
  `producto_id` INT NOT NULL,
  `sku` VARCHAR(40) NOT NULL,
  `nombre` VARCHAR(100) NOT NULL,
  `codigo_barras` VARCHAR(64) NULL,
  `unidad_id` INT NOT NULL,
  `contenido_cantidad` DECIMAL(12,3) NULL,
  `contenido_unidad_id` INT NULL,
  `precio_compra` DECIMAL(12,2) NOT NULL DEFAULT 0.00,
  `precio_venta` DECIMAL(12,2) NOT NULL DEFAULT 0.00,
  `stock` DECIMAL(12,3) NOT NULL DEFAULT 0.000,
  `stock_min` DECIMAL(12,3) NOT NULL DEFAULT 0.000,
  `stock_max` DECIMAL(12,3) NOT NULL DEFAULT 0.000,
  `predeterminada` TINYINT(1) NOT NULL DEFAULT 0,
  `activo` TINYINT(1) NOT NULL DEFAULT 1,
  `created_at` TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `updated_at` TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  PRIMARY KEY (`id`),
  UNIQUE KEY `uq_presentaciones_sku` (`sku`),
  UNIQUE KEY `uq_presentaciones_barras` (`codigo_barras`),
  UNIQUE KEY `uq_presentaciones_producto_nombre` (`producto_id`, `nombre`),
  KEY `idx_presentaciones_producto` (`producto_id`),
  KEY `idx_presentaciones_unidad` (`unidad_id`),
  CONSTRAINT `fk_presentaciones_producto` FOREIGN KEY (`producto_id`) REFERENCES `productos` (`id`) ON DELETE RESTRICT,
  CONSTRAINT `fk_presentaciones_unidad` FOREIGN KEY (`unidad_id`) REFERENCES `unidades_medida` (`id`) ON DELETE RESTRICT,
  CONSTRAINT `fk_presentaciones_contenido_unidad` FOREIGN KEY (`contenido_unidad_id`) REFERENCES `unidades_medida` (`id`) ON DELETE RESTRICT,
  CONSTRAINT `chk_presentaciones_precios` CHECK (`precio_compra` >= 0 AND `precio_venta` >= 0),
  CONSTRAINT `chk_presentaciones_stock` CHECK (`stock` >= 0 AND `stock_min` >= 0 AND `stock_max` >= 0),
  CONSTRAINT `chk_presentaciones_rango` CHECK (`stock_max` = 0 OR `stock_min` <= `stock_max`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE `producto_proveedores` (
  `id` INT NOT NULL AUTO_INCREMENT,
  `producto_id` INT NOT NULL,
  `presentacion_id` INT NOT NULL,
  `proveedor_id` INT NOT NULL,
  `codigo_proveedor` VARCHAR(64) NULL,
  `precio_compra` DECIMAL(12,2) NOT NULL DEFAULT 0.00,
  `predeterminado` TINYINT(1) NOT NULL DEFAULT 0,
  PRIMARY KEY (`id`),
  UNIQUE KEY `uq_producto_proveedor` (`presentacion_id`, `proveedor_id`),
  KEY `idx_producto_proveedores_proveedor` (`proveedor_id`),
  CONSTRAINT `fk_producto_proveedores_producto` FOREIGN KEY (`producto_id`) REFERENCES `productos` (`id`) ON DELETE CASCADE,
  CONSTRAINT `fk_producto_proveedores_presentacion` FOREIGN KEY (`presentacion_id`) REFERENCES `presentaciones` (`id`) ON DELETE CASCADE,
  CONSTRAINT `fk_producto_proveedores_proveedor` FOREIGN KEY (`proveedor_id`) REFERENCES `proveedores` (`id`) ON DELETE CASCADE,
  CONSTRAINT `chk_producto_proveedores_precio` CHECK (`precio_compra` >= 0)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- ------------------------------------------------------------
-- Clientes e inventario
-- ------------------------------------------------------------

CREATE TABLE `clientes` (
  `id` INT NOT NULL AUTO_INCREMENT,
  `codigo` VARCHAR(32) NULL,
  `rfc` VARCHAR(16) NULL,
  `nombre` VARCHAR(120) NOT NULL,
  `direccion` VARCHAR(160) NULL,
  `telefono` VARCHAR(24) NULL,
  `email` VARCHAR(96) NULL,
  `limite_credito` DECIMAL(12,2) NOT NULL DEFAULT 0.00,
  `activo` TINYINT(1) NOT NULL DEFAULT 1,
  `created_at` TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `updated_at` TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  PRIMARY KEY (`id`),
  UNIQUE KEY `uq_clientes_codigo` (`codigo`),
  KEY `idx_clientes_nombre` (`nombre`),
  CONSTRAINT `chk_clientes_limite` CHECK (`limite_credito` >= 0)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE `tipos_movimiento` (
  `id` INT NOT NULL AUTO_INCREMENT,
  `codigo` VARCHAR(24) NOT NULL,
  `nombre` VARCHAR(64) NOT NULL,
  `signo` TINYINT NOT NULL,
  PRIMARY KEY (`id`),
  UNIQUE KEY `uq_tipos_movimiento_codigo` (`codigo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE `movimientos_inventario` (
  `id` INT NOT NULL AUTO_INCREMENT,
  `presentacion_id` INT NOT NULL,
  `tipo_id` INT NOT NULL,
  `cantidad` DECIMAL(12,3) NOT NULL,
  `stock_anterior` DECIMAL(12,3) NOT NULL,
  `stock_nuevo` DECIMAL(12,3) NOT NULL,
  `motivo` VARCHAR(160) NULL,
  `referencia` VARCHAR(64) NULL,
  `usuario_id` INT NULL,
  `created_at` TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`id`),
  KEY `idx_movimientos_presentacion` (`presentacion_id`, `created_at`),
  KEY `idx_movimientos_usuario` (`usuario_id`),
  CONSTRAINT `fk_movimientos_presentacion` FOREIGN KEY (`presentacion_id`) REFERENCES `presentaciones` (`id`) ON DELETE RESTRICT,
  CONSTRAINT `fk_movimientos_tipo` FOREIGN KEY (`tipo_id`) REFERENCES `tipos_movimiento` (`id`) ON DELETE RESTRICT,
  CONSTRAINT `fk_movimientos_usuario` FOREIGN KEY (`usuario_id`) REFERENCES `usuarios` (`id`) ON DELETE SET NULL,
  CONSTRAINT `chk_movimientos_cantidad` CHECK (`cantidad` > 0)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- ------------------------------------------------------------
-- Ventas, pagos y cartera
-- ------------------------------------------------------------

CREATE TABLE `metodos_pago` (
  `id` INT NOT NULL AUTO_INCREMENT,
  `codigo` VARCHAR(24) NOT NULL,
  `nombre` VARCHAR(64) NOT NULL,
  `activo` TINYINT(1) NOT NULL DEFAULT 1,
  PRIMARY KEY (`id`),
  UNIQUE KEY `uq_metodos_pago_codigo` (`codigo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE `estados_venta` (
  `id` INT NOT NULL AUTO_INCREMENT,
  `codigo` VARCHAR(24) NOT NULL,
  `nombre` VARCHAR(64) NOT NULL,
  PRIMARY KEY (`id`),
  UNIQUE KEY `uq_estados_venta_codigo` (`codigo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE `estados_cuenta` (
  `id` INT NOT NULL AUTO_INCREMENT,
  `codigo` VARCHAR(24) NOT NULL,
  `nombre` VARCHAR(64) NOT NULL,
  PRIMARY KEY (`id`),
  UNIQUE KEY `uq_estados_cuenta_codigo` (`codigo`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE `ventas` (
  `id` INT NOT NULL AUTO_INCREMENT,
  `folio` VARCHAR(24) NULL,
  `cliente_id` INT NOT NULL,
  `usuario_id` INT NOT NULL,
  `fecha_hora` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `subtotal` DECIMAL(12,2) NOT NULL DEFAULT 0.00,
  `iva` DECIMAL(12,2) NOT NULL DEFAULT 0.00,
  `total` DECIMAL(12,2) NOT NULL DEFAULT 0.00,
  `estado_id` INT NOT NULL,
  `metodo_pago_id` INT NULL,
  `notas` VARCHAR(255) NULL,
  `created_at` TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`id`),
  UNIQUE KEY `uq_ventas_folio` (`folio`),
  KEY `idx_ventas_fecha` (`fecha_hora`),
  KEY `idx_ventas_cliente` (`cliente_id`),
  KEY `idx_ventas_usuario` (`usuario_id`),
  CONSTRAINT `fk_ventas_cliente` FOREIGN KEY (`cliente_id`) REFERENCES `clientes` (`id`) ON DELETE RESTRICT,
  CONSTRAINT `fk_ventas_usuario` FOREIGN KEY (`usuario_id`) REFERENCES `usuarios` (`id`) ON DELETE RESTRICT,
  CONSTRAINT `fk_ventas_estado` FOREIGN KEY (`estado_id`) REFERENCES `estados_venta` (`id`) ON DELETE RESTRICT,
  CONSTRAINT `fk_ventas_metodo` FOREIGN KEY (`metodo_pago_id`) REFERENCES `metodos_pago` (`id`) ON DELETE SET NULL,
  CONSTRAINT `chk_ventas_importes` CHECK (`subtotal` >= 0 AND `iva` >= 0 AND `total` >= 0)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE `venta_detalles` (
  `id` INT NOT NULL AUTO_INCREMENT,
  `venta_id` INT NOT NULL,
  `presentacion_id` INT NOT NULL,
  `descripcion` VARCHAR(160) NOT NULL,
  `cantidad` DECIMAL(12,3) NOT NULL,
  `precio_unitario` DECIMAL(12,2) NOT NULL,
  `costo_unitario` DECIMAL(12,2) NOT NULL DEFAULT 0.00,
  `descuento` DECIMAL(12,2) NOT NULL DEFAULT 0.00,
  `subtotal` DECIMAL(12,2) NOT NULL,
  `created_at` TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`id`),
  KEY `idx_venta_detalles_venta` (`venta_id`),
  KEY `idx_venta_detalles_presentacion` (`presentacion_id`),
  CONSTRAINT `fk_venta_detalles_venta` FOREIGN KEY (`venta_id`) REFERENCES `ventas` (`id`) ON DELETE CASCADE,
  CONSTRAINT `fk_venta_detalles_presentacion` FOREIGN KEY (`presentacion_id`) REFERENCES `presentaciones` (`id`) ON DELETE RESTRICT,
  CONSTRAINT `chk_venta_detalles` CHECK (`cantidad` > 0 AND `precio_unitario` >= 0 AND `costo_unitario` >= 0 AND `descuento` >= 0 AND `subtotal` >= 0)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE `pagos_venta` (
  `id` INT NOT NULL AUTO_INCREMENT,
  `venta_id` INT NOT NULL,
  `metodo_pago_id` INT NOT NULL,
  `monto` DECIMAL(12,2) NOT NULL,
  `referencia` VARCHAR(64) NULL,
  `fecha_hora` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `usuario_id` INT NULL,
  PRIMARY KEY (`id`),
  KEY `idx_pagos_venta_venta` (`venta_id`),
  CONSTRAINT `fk_pagos_venta_venta` FOREIGN KEY (`venta_id`) REFERENCES `ventas` (`id`) ON DELETE CASCADE,
  CONSTRAINT `fk_pagos_venta_metodo` FOREIGN KEY (`metodo_pago_id`) REFERENCES `metodos_pago` (`id`) ON DELETE RESTRICT,
  CONSTRAINT `fk_pagos_venta_usuario` FOREIGN KEY (`usuario_id`) REFERENCES `usuarios` (`id`) ON DELETE SET NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE `cuentas_por_cobrar` (
  `id` INT NOT NULL AUTO_INCREMENT,
  `cliente_id` INT NOT NULL,
  `venta_id` INT NULL,
  `monto_original` DECIMAL(12,2) NOT NULL,
  `saldo` DECIMAL(12,2) NOT NULL,
  `fecha_vencimiento` DATE NULL,
  `estado_id` INT NOT NULL,
  `created_at` TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `updated_at` TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  PRIMARY KEY (`id`),
  KEY `idx_cuentas_cliente_estado` (`cliente_id`, `estado_id`),
  KEY `idx_cuentas_venta` (`venta_id`),
  CONSTRAINT `fk_cuentas_cliente` FOREIGN KEY (`cliente_id`) REFERENCES `clientes` (`id`) ON DELETE RESTRICT,
  CONSTRAINT `fk_cuentas_venta` FOREIGN KEY (`venta_id`) REFERENCES `ventas` (`id`) ON DELETE SET NULL,
  CONSTRAINT `fk_cuentas_estado` FOREIGN KEY (`estado_id`) REFERENCES `estados_cuenta` (`id`) ON DELETE RESTRICT,
  CONSTRAINT `chk_cuentas_importes` CHECK (`monto_original` >= 0 AND `saldo` >= 0)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE `pagos_cuenta` (
  `id` INT NOT NULL AUTO_INCREMENT,
  `cuenta_id` INT NOT NULL,
  `monto` DECIMAL(12,2) NOT NULL,
  `metodo_pago_id` INT NOT NULL,
  `referencia` VARCHAR(64) NULL,
  `fecha_hora` DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
  `usuario_id` INT NULL,
  PRIMARY KEY (`id`),
  KEY `idx_pagos_cuenta_cuenta` (`cuenta_id`),
  CONSTRAINT `fk_pagos_cuenta_cuenta` FOREIGN KEY (`cuenta_id`) REFERENCES `cuentas_por_cobrar` (`id`) ON DELETE CASCADE,
  CONSTRAINT `fk_pagos_cuenta_metodo` FOREIGN KEY (`metodo_pago_id`) REFERENCES `metodos_pago` (`id`) ON DELETE RESTRICT,
  CONSTRAINT `fk_pagos_cuenta_usuario` FOREIGN KEY (`usuario_id`) REFERENCES `usuarios` (`id`) ON DELETE SET NULL,
  CONSTRAINT `chk_pagos_cuenta_monto` CHECK (`monto` > 0)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE `bitacora` (
  `id` BIGINT NOT NULL AUTO_INCREMENT,
  `usuario_id` INT NULL,
  `accion` VARCHAR(48) NOT NULL,
  `entidad` VARCHAR(48) NOT NULL,
  `entidad_id` VARCHAR(48) NULL,
  `detalle` VARCHAR(500) NULL,
  `fecha_hora` TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
  PRIMARY KEY (`id`),
  KEY `idx_bitacora_fecha` (`fecha_hora`),
  KEY `idx_bitacora_usuario` (`usuario_id`),
  CONSTRAINT `fk_bitacora_usuario` FOREIGN KEY (`usuario_id`) REFERENCES `usuarios` (`id`) ON DELETE SET NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

CREATE TABLE `configuracion` (
  `clave` VARCHAR(64) NOT NULL,
  `valor` TEXT NULL,
  `tipo` VARCHAR(16) NOT NULL DEFAULT 'texto',
  `grupo` VARCHAR(32) NOT NULL DEFAULT 'general',
  `descripcion` VARCHAR(255) NULL,
  `updated_at` TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  PRIMARY KEY (`clave`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- ------------------------------------------------------------
-- Datos base: roles, permisos, unidades, estados
-- ------------------------------------------------------------

INSERT INTO `roles` (`id`, `codigo`, `nombre`, `descripcion`) VALUES
(1, 'ADMINISTRADOR', 'Administrador', 'Acceso total al sistema.'),
(2, 'SUPERVISOR', 'Supervisor', 'Catálogos, inventario, ventas, reportes y respaldos.'),
(3, 'OPERADOR', 'Operador', 'Ventas y consulta de reportes.');

INSERT INTO `permisos` (`id`, `codigo`, `nombre`, `modulo`) VALUES
(1, 'ventas.crear', 'Registrar ventas', 'ventas'),
(2, 'ventas.cancelar', 'Cancelar ventas', 'ventas'),
(3, 'clientes.gestionar', 'Gestionar clientes', 'clientes'),
(4, 'proveedores.gestionar', 'Gestionar proveedores', 'proveedores'),
(5, 'inventario.gestionar', 'Gestionar productos e inventario', 'inventario'),
(6, 'usuarios.gestionar', 'Gestionar usuarios y roles', 'usuarios'),
(7, 'reportes.ver', 'Consultar reportes', 'reportes'),
(8, 'configuracion.gestionar', 'Gestionar configuración', 'configuracion'),
(9, 'respaldos.gestionar', 'Generar respaldos', 'respaldos');

-- Administrador: todos
INSERT INTO `rol_permisos` (`rol_id`, `permiso_id`)
SELECT 1, `id` FROM `permisos`;

-- Supervisor: todos menos usuarios
INSERT INTO `rol_permisos` (`rol_id`, `permiso_id`)
SELECT 2, `id` FROM `permisos` WHERE `codigo` <> 'usuarios.gestionar';

-- Operador: ventas y reportes
INSERT INTO `rol_permisos` (`rol_id`, `permiso_id`)
SELECT 3, `id` FROM `permisos` WHERE `codigo` IN ('ventas.crear', 'reportes.ver');

-- Contraseñas de demostración: admin123, super123, oper123
INSERT INTO `usuarios` (`id`, `usuario`, `password_hash`, `nombre_completo`, `rol_id`, `activo`) VALUES
(1, 'admin', SHA2('admin123', 256), 'Administrador', 1, 1),
(2, 'supervisor', SHA2('super123', 256), 'Supervisor', 2, 1),
(3, 'operador', SHA2('oper123', 256), 'Operador', 3, 1);

INSERT INTO `categorias` (`id`, `codigo`, `nombre`, `orden`) VALUES
(1, 'SABRITAS_BOTANAS', 'Sabritas y Botanas', 1),
(2, 'GALLETAS', 'Galletas', 2),
(3, 'PANES', 'Panes', 3),
(4, 'VERDURAS', 'Verduras', 4),
(5, 'FRITURAS_MANDADO', 'Frituras y Mandado', 5),
(6, 'NEVERA_HELADOS', 'Nevera y Helados', 6),
(7, 'BEBIDAS', 'Bebidas', 7),
(8, 'DULCES', 'Dulces', 8),
(9, 'CIGARROS_OTROS', 'Cigarros y Otros', 9),
(10, 'OTROS', 'Otros', 99);

INSERT INTO `unidades_medida` (`id`, `codigo`, `nombre`, `abreviatura`, `permite_decimales`) VALUES
(1, 'PIEZA', 'Pieza', 'pza', 0),
(2, 'KILO', 'Kilogramo', 'kg', 1),
(3, 'GRAMO', 'Gramo', 'g', 1),
(4, 'CIEN_GRAMOS', '100 gramos', '100 g', 1),
(5, 'LITRO', 'Litro', 'L', 1),
(6, 'MILILITRO', 'Mililitro', 'ml', 1),
(7, 'PAQUETE', 'Paquete', 'paq', 0),
(8, 'ROLLO', 'Rollo', 'rollo', 0),
(9, 'CAJETILLA', 'Cajetilla', 'caj', 0),
(10, 'BOLSA', 'Bolsa', 'bolsa', 0),
(11, 'CAJA', 'Caja', 'caja', 0),
(12, 'BOTELLA', 'Botella', 'bot', 0),
(13, 'LATA', 'Lata', 'lata', 0),
(14, 'VASO', 'Vaso', 'vaso', 0),
(15, 'TAPA', 'Tapa', 'tapa', 0),
(16, 'FRASCO', 'Frasco', 'frasco', 0),
(17, 'BARRA', 'Barra', 'barra', 0),
(18, 'SOBRE', 'Sobre', 'sobre', 0);

INSERT INTO `metodos_pago` (`id`, `codigo`, `nombre`) VALUES
(1, 'EFECTIVO', 'Efectivo'),
(2, 'TARJETA', 'Tarjeta'),
(3, 'TRANSFERENCIA', 'Transferencia'),
(4, 'CREDITO', 'Crédito');

INSERT INTO `estados_venta` (`id`, `codigo`, `nombre`) VALUES
(1, 'COMPLETADA', 'Completada'),
(2, 'CREDITO', 'A crédito'),
(3, 'CANCELADA', 'Cancelada');

INSERT INTO `estados_cuenta` (`id`, `codigo`, `nombre`) VALUES
(1, 'PENDIENTE', 'Pendiente'),
(2, 'PAGADA', 'Pagada'),
(3, 'CANCELADA', 'Cancelada');

INSERT INTO `tipos_movimiento` (`id`, `codigo`, `nombre`, `signo`) VALUES
(1, 'ENTRADA', 'Entrada de inventario', 1),
(2, 'SALIDA', 'Salida de inventario', -1),
(3, 'AJUSTE', 'Ajuste de inventario', 0),
(4, 'VENTA', 'Venta', -1),
(5, 'DEVOLUCION', 'Devolución', 1),
(6, 'CANCELACION', 'Cancelación de venta', 1);

INSERT INTO `clientes` (`id`, `codigo`, `rfc`, `nombre`, `direccion`, `telefono`, `email`, `limite_credito`, `activo`) VALUES
(1, 'PUBLICO', 'XAXX010101000', 'PÚBLICO EN GENERAL', 'Sin dirección registrada', '0000000000', 'publico@example.com', 0.00, 1),
(2, 'CLI-0002', 'DEMO010101AB1', 'Cliente de Prueba', 'Calle Demo 123', '5555555555', 'cliente@example.com', 500.00, 1);

INSERT INTO `proveedores` (`id`, `codigo`, `rfc`, `nombre`, `contacto`, `direccion`, `telefono`, `email`, `activo`) VALUES
(1, 'PROV-0001', 'DEMO010101XY2', 'Proveedor General', 'Compras', 'Av. Proveedor 456', '5555555556', 'proveedor@example.com', 1);

INSERT INTO `configuracion` (`clave`, `valor`, `tipo`, `grupo`, `descripcion`) VALUES
('producto_nombre', 'Pymesoft', 'texto', 'identidad', 'Nombre visible del producto.'),
('color_primario', '#7CBEE8', 'color', 'identidad', 'Color principal de botones y acentos.'),
('color_secundario', '#FFD366', 'color', 'identidad', 'Color secundario de acciones y superficies.'),
('color_acento', '#A8D8F5', 'color', 'identidad', 'Color de fondo y superficies de apoyo.'),
('logo_path', NULL, 'ruta', 'identidad', 'Ruta del icono personalizado; vacío usa el logo del proyecto.');

-- ------------------------------------------------------------
-- Inventario inicial
-- Los precios y existencias se dejan en cero para que se
-- capturen desde la operación real. El catálogo sí queda cargado.
-- ------------------------------------------------------------

-- Inventario inicial generado a partir de la lista de productos.
-- Los precios y existencias quedan en cero; se capturan en la operación.

INSERT INTO `productos` (`id`, `sku`, `nombre`, `categoria_id`, `marca`, `descripcion`, `activo`) VALUES
(1, 'P001', 'Papas Sabritas Original', 1, 'Sabritas', NULL, 1),
(2, 'P002', 'Papas Sabritas Adobadas', 1, 'Sabritas', NULL, 1),
(3, 'P003', 'Doritos Nacho', 1, 'Doritos', NULL, 1),
(4, 'P004', 'Doritos Flamin Hot', 1, 'Doritos', NULL, 1),
(5, 'P005', 'Cheetos Torciditos', 1, 'Cheetos', NULL, 1),
(6, 'P006', 'Cheetos Bolitas', 1, 'Cheetos', NULL, 1),
(7, 'P007', 'Fritos Limón y Sal', 1, 'Fritos', NULL, 1),
(8, 'P008', 'Ruffles Queso', 1, 'Ruffles', NULL, 1),
(9, 'P009', 'Chicharrones Sabritas', 1, 'Sabritas', NULL, 1),
(10, 'P010', 'Cacahuates Japoneses', 1, 'Sabritas', NULL, 1),
(11, 'P011', 'Cacahuates Enchilados', 1, 'Sabritas', NULL, 1),
(12, 'P012', 'Galletas Marías', 2, 'Marías', NULL, 1),
(13, 'P013', 'Galletas Emperador Chocolate', 2, 'Emperador', NULL, 1),
(14, 'P014', 'Galletas Emperador Vainilla', 2, 'Emperador', NULL, 1),
(15, 'P015', 'Galletas Chokis', 2, 'Chokis', NULL, 1),
(16, 'P016', 'Galletas Oreo', 2, 'Oreo', NULL, 1),
(17, 'P017', 'Galletas Principe', 2, 'Principe', NULL, 1),
(18, 'P018', 'Galletas Saladas / Crackers', 2, 'Crackers', NULL, 1),
(19, 'P019', 'Galletas Animalitos', 2, 'Animalitos', NULL, 1),
(20, 'P020', 'Galletas Surtido Rico', 2, 'Surtido Rico', NULL, 1),
(21, 'P021', 'Pan Blanco Bimbo', 3, 'Bimbo', NULL, 1),
(22, 'P022', 'Pan Integral Bimbo', 3, 'Bimbo', NULL, 1),
(23, 'P023', 'Pan Dulce Surtido', 3, NULL, NULL, 1),
(24, 'P024', 'Conchas', 3, NULL, NULL, 1),
(25, 'P025', 'Donas Azucaradas', 3, NULL, NULL, 1),
(26, 'P026', 'Roles de Canela', 3, NULL, NULL, 1),
(27, 'P027', 'Pan para Hot Dog', 3, 'Bimbo', NULL, 1),
(28, 'P028', 'Pan para Hamburguesa', 3, 'Bimbo', NULL, 1),
(29, 'P029', 'Tortillas de Harina', 3, NULL, NULL, 1),
(30, 'P030', 'Jitomate', 4, NULL, NULL, 1),
(31, 'P031', 'Cebolla Blanca', 4, NULL, NULL, 1),
(32, 'P032', 'Papa Blanca', 4, NULL, NULL, 1),
(33, 'P033', 'Zanahoria', 4, NULL, NULL, 1),
(34, 'P034', 'Chile Serrano', 4, NULL, NULL, 1),
(35, 'P035', 'Chile Jalapeño', 4, NULL, NULL, 1),
(36, 'P036', 'Limón', 4, NULL, NULL, 1),
(37, 'P037', 'Aguacate', 4, NULL, NULL, 1),
(38, 'P038', 'Repollo', 4, NULL, NULL, 1),
(39, 'P039', 'Lechuga', 4, NULL, NULL, 1),
(40, 'P040', 'Pepino', 4, NULL, NULL, 1),
(41, 'P041', 'Chicharrones de Harina', 5, NULL, NULL, 1),
(42, 'P042', 'Frituras de Maíz', 5, NULL, NULL, 1),
(43, 'P043', 'Avena Quaker', 5, 'Quaker', NULL, 1),
(44, 'P044', 'Arroz', 5, NULL, NULL, 1),
(45, 'P045', 'Frijol Pinto', 5, NULL, NULL, 1),
(46, 'P046', 'Azúcar', 5, NULL, NULL, 1),
(47, 'P047', 'Sal', 5, NULL, NULL, 1),
(48, 'P048', 'Aceite Vegetal', 5, NULL, NULL, 1),
(49, 'P049', 'Harina de Maíz Maseca', 5, 'Maseca', NULL, 1),
(50, 'P050', 'Harina de Trigo', 5, NULL, NULL, 1),
(51, 'P051', 'Latas de Atún en Agua', 5, NULL, NULL, 1),
(52, 'P052', 'Latas de Atún en Aceite', 5, NULL, NULL, 1),
(53, 'P053', 'Sardinas', 5, NULL, NULL, 1),
(54, 'P054', 'Frijoles Refritos Lata', 5, NULL, NULL, 1),
(55, 'P055', 'Sopa Maruchan', 5, 'Maruchan', NULL, 1),
(56, 'P056', 'Leche Entera', 5, NULL, NULL, 1),
(57, 'P057', 'Huevo', 5, NULL, NULL, 1),
(58, 'P058', 'Café Soluble', 5, NULL, NULL, 1),
(59, 'P059', 'Papel Higiénico', 5, NULL, NULL, 1),
(60, 'P060', 'Jabón de Baño', 5, NULL, NULL, 1),
(61, 'P061', 'Detergente', 5, NULL, NULL, 1),
(62, 'P062', 'Paleta Magnum Clásica', 6, 'Magnum', NULL, 1),
(63, 'P063', 'Paleta Magnum Almendras', 6, 'Magnum', NULL, 1),
(64, 'P064', 'Paleta Cornetto', 6, 'Cornetto', NULL, 1),
(65, 'P065', 'Paleta Solero', 6, 'Solero', NULL, 1),
(66, 'P066', 'Helado Holanda Bote', 6, 'Holanda', NULL, 1),
(67, 'P067', 'Helado Nestlé Bote', 6, 'Nestlé', NULL, 1),
(68, 'P068', 'Paleta de Hielo Surtida', 6, NULL, NULL, 1),
(69, 'P069', 'Paleta de Leche Surtida', 6, NULL, NULL, 1),
(70, 'P070', 'Bolis / Hielitos', 6, NULL, NULL, 1),
(71, 'P071', 'Coca-Cola', 7, 'Coca-Cola', NULL, 1),
(72, 'P072', 'Coca-Cola Sin Azúcar', 7, 'Coca-Cola', NULL, 1),
(73, 'P073', 'Pepsi', 7, 'Pepsi', NULL, 1),
(74, 'P074', 'Pepsi Black', 7, 'Pepsi', NULL, 1),
(75, 'P075', 'Fanta Naranja', 7, 'Fanta', NULL, 1),
(76, 'P076', 'Sprite', 7, 'Sprite', NULL, 1),
(77, 'P077', 'Manzanita Sol', 7, 'Manzanita Sol', NULL, 1),
(78, 'P078', 'Jugos Jumex', 7, 'Jumex', NULL, 1),
(79, 'P079', 'Jugos Del Valle', 7, 'Del Valle', NULL, 1),
(80, 'P080', 'Néctar Boing', 7, 'Boing', NULL, 1),
(81, 'P081', 'Agua Natural', 7, NULL, NULL, 1),
(82, 'P082', 'Agua Mineral', 7, NULL, NULL, 1),
(83, 'P083', 'Bebida Energética', 7, NULL, NULL, 1),
(84, 'P084', 'Cerveza', 7, NULL, NULL, 1),
(85, 'P085', 'Paletas Payaso', 8, NULL, NULL, 1),
(86, 'P086', 'Paletas Tutsi Pop', 8, NULL, NULL, 1),
(87, 'P087', 'Chicles Trident', 8, 'Trident', NULL, 1),
(88, 'P088', 'Chicles Bubbaloo', 8, 'Bubbaloo', NULL, 1),
(89, 'P089', 'Gomitas Panditas', 8, 'Panditas', NULL, 1),
(90, 'P090', 'Gomitas Lombrices', 8, NULL, NULL, 1),
(91, 'P091', 'Chocolates Carlos V', 8, 'Carlos V', NULL, 1),
(92, 'P092', 'Chocolates Snickers', 8, 'Snickers', NULL, 1),
(93, 'P093', 'Mazapán', 8, 'De la Rosa', NULL, 1),
(94, 'P094', 'Tamarindos', 8, NULL, NULL, 1),
(95, 'P095', 'Dulces Surtidos a Granel', 8, NULL, NULL, 1),
(96, 'P096', 'Marlboro Rojo', 9, 'Marlboro', NULL, 1),
(97, 'P097', 'Marlboro Gold', 9, 'Marlboro', NULL, 1),
(98, 'P098', 'Camel', 9, 'Camel', NULL, 1),
(99, 'P099', 'Pall Mall', 9, 'Pall Mall', NULL, 1),
(100, 'P100', 'Benson', 9, 'Benson', NULL, 1),
(101, 'P101', 'Encendedor', 9, NULL, NULL, 1),
(102, 'P102', 'Hojas Blancas Tamaño Carta', 9, NULL, NULL, 1),
(103, 'P103', 'Hojas Blancas Tamaño Oficio', 9, NULL, NULL, 1),
(104, 'P104', 'Cuadernos', 9, NULL, NULL, 1),
(105, 'P105', 'Plumas / Lápices', 9, NULL, NULL, 1),
(106, 'P106', 'Pilas AA / AAA', 9, NULL, NULL, 1);

INSERT INTO `presentaciones` (`producto_id`, `sku`, `nombre`, `unidad_id`, `contenido_cantidad`, `contenido_unidad_id`, `precio_compra`, `precio_venta`, `stock`, `stock_min`, `stock_max`, `predeterminada`, `activo`) VALUES
(1, 'P001-01', 'Bolsa 45 g', 1, 45, 3, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(1, 'P001-02', 'Bolsa 105 g', 1, 105, 3, 0.00, 0.00, 0.000, 0.000, 0.000, 0, 1),
(2, 'P002-01', 'Bolsa 45 g', 1, 45, 3, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(2, 'P002-02', 'Bolsa 105 g', 1, 105, 3, 0.00, 0.00, 0.000, 0.000, 0.000, 0, 1),
(3, 'P003-01', 'Bolsa 62 g', 1, 62, 3, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(3, 'P003-02', 'Bolsa 120 g', 1, 120, 3, 0.00, 0.00, 0.000, 0.000, 0.000, 0, 1),
(4, 'P004-01', 'Bolsa 62 g', 1, 62, 3, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(4, 'P004-02', 'Bolsa 120 g', 1, 120, 3, 0.00, 0.00, 0.000, 0.000, 0.000, 0, 1),
(5, 'P005-01', 'Bolsa 52 g', 1, 52, 3, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(5, 'P005-02', 'Bolsa 110 g', 1, 110, 3, 0.00, 0.00, 0.000, 0.000, 0.000, 0, 1),
(6, 'P006-01', 'Bolsa 52 g', 1, 52, 3, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(6, 'P006-02', 'Bolsa 110 g', 1, 110, 3, 0.00, 0.00, 0.000, 0.000, 0.000, 0, 1),
(7, 'P007-01', 'Bolsa 55 g', 1, 55, 3, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(8, 'P008-01', 'Bolsa 55 g', 1, 55, 3, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(8, 'P008-02', 'Bolsa 120 g', 1, 120, 3, 0.00, 0.00, 0.000, 0.000, 0.000, 0, 1),
(9, 'P009-01', 'Bolsa 55 g', 1, 55, 3, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(10, 'P010-01', 'Bolsa 55 g', 1, 55, 3, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(10, 'P010-02', 'Bolsa 100 g', 1, 100, 3, 0.00, 0.00, 0.000, 0.000, 0.000, 0, 1),
(11, 'P011-01', 'Bolsa 55 g', 1, 55, 3, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(12, 'P012-01', 'Paquete 144 g', 1, 144, 3, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(12, 'P012-02', 'Rollo', 8, NULL, NULL, 0.00, 0.00, 0.000, 0.000, 0.000, 0, 1),
(13, 'P013-01', 'Paquete 91 g', 1, 91, 3, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(14, 'P014-01', 'Paquete 91 g', 1, 91, 3, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(15, 'P015-01', 'Paquete 90 g', 1, 90, 3, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(16, 'P016-01', 'Paquete 114 g', 1, 114, 3, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(17, 'P017-01', 'Paquete 95 g', 1, 95, 3, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(18, 'P018-01', 'Paquete 120 g', 1, 120, 3, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(19, 'P019-01', 'Bolsa 200 g', 1, 200, 3, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(20, 'P020-01', 'Caja 500 g', 1, 500, 3, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(21, 'P021-01', 'Bolsa 680 g', 1, 680, 3, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(22, 'P022-01', 'Bolsa 680 g', 1, 680, 3, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(23, 'P023-01', 'Pieza individual', 1, NULL, NULL, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(24, 'P024-01', 'Pieza individual', 1, NULL, NULL, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(25, 'P025-01', 'Pieza', 1, NULL, NULL, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(25, 'P025-02', 'Paquete 2 piezas', 1, 2, 1, 0.00, 0.00, 0.000, 0.000, 0.000, 0, 1),
(26, 'P026-01', 'Paquete 2 piezas', 1, 2, 1, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(27, 'P027-01', 'Paquete 8 piezas', 1, 8, 1, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(28, 'P028-01', 'Paquete 8 piezas', 1, 8, 1, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(29, 'P029-01', 'Paquete 10 piezas', 1, 10, 1, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(30, 'P030-01', 'A granel (kilo)', 2, NULL, NULL, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(30, 'P030-02', 'Pieza', 1, NULL, NULL, 0.00, 0.00, 0.000, 0.000, 0.000, 0, 1),
(31, 'P031-01', 'A granel (kilo)', 2, NULL, NULL, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(31, 'P031-02', 'Pieza', 1, NULL, NULL, 0.00, 0.00, 0.000, 0.000, 0.000, 0, 1),
(32, 'P032-01', 'A granel (kilo)', 2, NULL, NULL, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(33, 'P033-01', 'A granel (kilo)', 2, NULL, NULL, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(34, 'P034-01', 'Kilo', 2, NULL, NULL, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(34, 'P034-02', '100 g', 4, 100, 3, 0.00, 0.00, 0.000, 0.000, 0.000, 0, 1),
(35, 'P035-01', 'Kilo', 2, NULL, NULL, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(35, 'P035-02', '100 g', 4, 100, 3, 0.00, 0.00, 0.000, 0.000, 0.000, 0, 1),
(36, 'P036-01', 'Kilo', 2, NULL, NULL, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(36, 'P036-02', 'Pieza', 1, NULL, NULL, 0.00, 0.00, 0.000, 0.000, 0.000, 0, 1),
(37, 'P037-01', 'Pieza', 1, NULL, NULL, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(37, 'P037-02', 'Kilo', 2, NULL, NULL, 0.00, 0.00, 0.000, 0.000, 0.000, 0, 1),
(38, 'P038-01', 'Pieza', 1, NULL, NULL, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(39, 'P039-01', 'Pieza', 1, NULL, NULL, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(40, 'P040-01', 'Pieza', 1, NULL, NULL, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(41, 'P041-01', 'Bolsa 100 g', 1, 100, 3, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(41, 'P041-02', 'Bolsa 200 g', 1, 200, 3, 0.00, 0.00, 0.000, 0.000, 0.000, 0, 1),
(42, 'P042-01', 'Bolsa 100 g', 1, 100, 3, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(43, 'P043-01', 'Bolsa 400 g', 1, 400, 3, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(43, 'P043-02', 'Bolsa 800 g', 1, 800, 3, 0.00, 0.00, 0.000, 0.000, 0.000, 0, 1),
(44, 'P044-01', 'Bolsa 1 kg', 1, 1, 2, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(45, 'P045-01', 'Bolsa 1 kg', 1, 1, 2, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(46, 'P046-01', 'Bolsa 1 kg', 1, 1, 2, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(47, 'P047-01', 'Bolsa 1 kg', 1, 1, 2, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(48, 'P048-01', 'Botella 900 ml', 1, 900, 6, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(48, 'P048-02', 'Botella 1 L', 1, 1, 5, 0.00, 0.00, 0.000, 0.000, 0.000, 0, 1),
(49, 'P049-01', 'Bolsa 1 kg', 1, 1, 2, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(50, 'P050-01', 'Bolsa 1 kg', 1, 1, 2, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(51, 'P051-01', 'Lata 140 g', 1, 140, 3, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(52, 'P052-01', 'Lata 140 g', 1, 140, 3, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(53, 'P053-01', 'Lata 120 g', 1, 120, 3, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(54, 'P054-01', 'Lata 430 g', 1, 430, 3, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(55, 'P055-01', 'Vaso 64 g', 1, 64, 3, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(56, 'P056-01', 'Tetrapack 1 L', 1, 1, 5, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(57, 'P057-01', 'Tapa 30 piezas', 1, 30, 1, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(57, 'P057-02', 'Kilo', 2, NULL, NULL, 0.00, 0.00, 0.000, 0.000, 0.000, 0, 1),
(58, 'P058-01', 'Frasco 100 g', 1, 100, 3, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(58, 'P058-02', 'Frasco 200 g', 1, 200, 3, 0.00, 0.00, 0.000, 0.000, 0.000, 0, 1),
(59, 'P059-01', 'Paquete 4 rollos', 1, 4, 8, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(60, 'P060-01', 'Barra 150 g', 1, 150, 3, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(61, 'P061-01', 'Bolsa 1 kg', 1, 1, 2, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(62, 'P062-01', 'Pieza 80 ml', 1, 80, 6, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(63, 'P063-01', 'Pieza 80 ml', 1, 80, 6, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(64, 'P064-01', 'Pieza 100 ml', 1, 100, 6, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(65, 'P065-01', 'Pieza 90 ml', 1, 90, 6, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(66, 'P066-01', 'Bote 1 L', 1, 1, 5, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(67, 'P067-01', 'Bote 1 L', 1, 1, 5, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(68, 'P068-01', 'Pieza 70 ml', 1, 70, 6, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(69, 'P069-01', 'Pieza 70 ml', 1, 70, 6, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(70, 'P070-01', 'Bolsa individual', 1, NULL, NULL, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(71, 'P071-01', 'Lata 355 ml', 1, 355, 6, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(71, 'P071-02', 'Botella 600 ml', 1, 600, 6, 0.00, 0.00, 0.000, 0.000, 0.000, 0, 1),
(71, 'P071-03', 'Botella 1.25 L', 1, 1.25, 5, 0.00, 0.00, 0.000, 0.000, 0.000, 0, 1),
(71, 'P071-04', 'Botella 2.5 L', 1, 2.5, 5, 0.00, 0.00, 0.000, 0.000, 0.000, 0, 1),
(72, 'P072-01', 'Lata 355 ml', 1, 355, 6, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(72, 'P072-02', 'Botella 600 ml', 1, 600, 6, 0.00, 0.00, 0.000, 0.000, 0.000, 0, 1),
(73, 'P073-01', 'Lata 355 ml', 1, 355, 6, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(73, 'P073-02', 'Botella 600 ml', 1, 600, 6, 0.00, 0.00, 0.000, 0.000, 0.000, 0, 1),
(73, 'P073-03', 'Botella 2 L', 1, 2, 5, 0.00, 0.00, 0.000, 0.000, 0.000, 0, 1),
(74, 'P074-01', 'Lata 355 ml', 1, 355, 6, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(75, 'P075-01', 'Botella 600 ml', 1, 600, 6, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(76, 'P076-01', 'Botella 600 ml', 1, 600, 6, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(77, 'P077-01', 'Botella 600 ml', 1, 600, 6, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(78, 'P078-01', 'Tetrapack 1 L', 1, 1, 5, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(78, 'P078-02', 'Lata 355 ml', 1, 355, 6, 0.00, 0.00, 0.000, 0.000, 0.000, 0, 1),
(79, 'P079-01', 'Botella 600 ml', 1, 600, 6, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(79, 'P079-02', 'Botella 1 L', 1, 1, 5, 0.00, 0.00, 0.000, 0.000, 0.000, 0, 1),
(80, 'P080-01', 'Tetrapack 500 ml', 1, 500, 6, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(80, 'P080-02', 'Tetrapack 1 L', 1, 1, 5, 0.00, 0.00, 0.000, 0.000, 0.000, 0, 1),
(81, 'P081-01', 'Botella 600 ml', 1, 600, 6, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(81, 'P081-02', 'Botella 1 L', 1, 1, 5, 0.00, 0.00, 0.000, 0.000, 0.000, 0, 1),
(82, 'P082-01', 'Botella 600 ml', 1, 600, 6, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(83, 'P083-01', 'Lata 473 ml', 1, 473, 6, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(84, 'P084-01', 'Lata 355 ml', 1, 355, 6, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(84, 'P084-02', 'Caguama', 1, 940, 6, 0.00, 0.00, 0.000, 0.000, 0.000, 0, 1),
(85, 'P085-01', 'Pieza', 1, NULL, NULL, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(86, 'P086-01', 'Pieza', 1, NULL, NULL, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(87, 'P087-01', 'Paquete 5 piezas', 1, 5, 1, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(88, 'P088-01', 'Pieza', 1, NULL, NULL, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(89, 'P089-01', 'Bolsa 100 g', 1, 100, 3, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(90, 'P090-01', 'Bolsa 100 g', 1, 100, 3, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(91, 'P091-01', 'Pieza 20 g', 1, 20, 3, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(92, 'P092-01', 'Pieza 48 g', 1, 48, 3, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(93, 'P093-01', 'Pieza 28 g', 1, 28, 3, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(94, 'P094-01', 'Pieza', 1, NULL, NULL, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(94, 'P094-02', 'Bolsa', 10, NULL, NULL, 0.00, 0.00, 0.000, 0.000, 0.000, 0, 1),
(95, 'P095-01', 'Pieza', 1, NULL, NULL, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(95, 'P095-02', '100 g', 4, 100, 3, 0.00, 0.00, 0.000, 0.000, 0.000, 0, 1),
(96, 'P096-01', 'Cajetilla 20 piezas', 9, 20, 1, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(96, 'P096-02', 'Pieza suelta', 1, NULL, NULL, 0.00, 0.00, 0.000, 0.000, 0.000, 0, 1),
(97, 'P097-01', 'Cajetilla 20 piezas', 9, 20, 1, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(97, 'P097-02', 'Pieza suelta', 1, NULL, NULL, 0.00, 0.00, 0.000, 0.000, 0.000, 0, 1),
(98, 'P098-01', 'Cajetilla 20 piezas', 9, 20, 1, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(98, 'P098-02', 'Pieza suelta', 1, NULL, NULL, 0.00, 0.00, 0.000, 0.000, 0.000, 0, 1),
(99, 'P099-01', 'Cajetilla 20 piezas', 9, 20, 1, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(99, 'P099-02', 'Pieza suelta', 1, NULL, NULL, 0.00, 0.00, 0.000, 0.000, 0.000, 0, 1),
(100, 'P100-01', 'Cajetilla 20 piezas', 9, 20, 1, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(100, 'P100-02', 'Pieza suelta', 1, NULL, NULL, 0.00, 0.00, 0.000, 0.000, 0.000, 0, 1),
(101, 'P101-01', 'Pieza', 1, NULL, NULL, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(102, 'P102-01', 'Paquete 100 hojas', 7, 100, 1, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(102, 'P102-02', 'Pieza', 1, NULL, NULL, 0.00, 0.00, 0.000, 0.000, 0.000, 0, 1),
(103, 'P103-01', 'Paquete 100 hojas', 7, 100, 1, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(103, 'P103-02', 'Pieza', 1, NULL, NULL, 0.00, 0.00, 0.000, 0.000, 0.000, 0, 1),
(104, 'P104-01', 'Pieza', 1, NULL, NULL, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(105, 'P105-01', 'Pieza', 1, NULL, NULL, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(106, 'P106-01', 'Par AA (2 piezas)', 1, 2, 1, 0.00, 0.00, 0.000, 0.000, 0.000, 1, 1),
(106, 'P106-02', 'Par AAA (2 piezas)', 1, 2, 1, 0.00, 0.00, 0.000, 0.000, 0.000, 0, 1);

-- Proveedor general por defecto para cada presentación.
INSERT INTO `producto_proveedores` (`producto_id`, `presentacion_id`, `proveedor_id`, `codigo_proveedor`, `precio_compra`, `predeterminado`)
SELECT `producto_id`, `id`, 1, NULL, 0.00, 1 FROM `presentaciones`;

-- ------------------------------------------------------------
-- Vistas de apoyo para reportes y KPIs
-- ------------------------------------------------------------

CREATE OR REPLACE VIEW `v_inventario` AS
SELECT
  pr.`id` AS presentacion_id,
  pr.`sku`,
  p.`nombre` AS producto,
  pr.`nombre` AS presentacion,
  c.`nombre` AS categoria,
  u.`nombre` AS unidad,
  pr.`precio_compra`,
  pr.`precio_venta`,
  pr.`stock`,
  pr.`stock_min`,
  pr.`stock_max`,
  pr.`stock` * pr.`precio_venta` AS valor_inventario,
  pr.`activo`,
  (SELECT pv.`nombre` FROM `producto_proveedores` pp
     JOIN `proveedores` pv ON pv.`id` = pp.`proveedor_id`
    WHERE pp.`presentacion_id` = pr.`id` AND pp.`predeterminado` = 1
    LIMIT 1) AS proveedor
FROM `presentaciones` pr
JOIN `productos` p ON p.`id` = pr.`producto_id`
JOIN `categorias` c ON c.`id` = p.`categoria_id`
JOIN `unidades_medida` u ON u.`id` = pr.`unidad_id`;

CREATE OR REPLACE VIEW `v_stock_bajo` AS
SELECT * FROM `v_inventario`
WHERE `activo` = 1 AND `stock_min` > 0 AND `stock` <= `stock_min`;

CREATE OR REPLACE VIEW `v_ventas_diarias` AS
SELECT
  DATE(`fecha_hora`) AS fecha,
  COUNT(*) AS tickets,
  SUM(`subtotal`) AS subtotal,
  SUM(`iva`) AS iva,
  SUM(`total`) AS total
FROM `ventas` v
JOIN `estados_venta` e ON e.`id` = v.`estado_id`
WHERE e.`codigo` <> 'CANCELADA'
GROUP BY DATE(`fecha_hora`);

CREATE OR REPLACE VIEW `v_cartera` AS
SELECT
  c.`id` AS cliente_id,
  c.`nombre` AS cliente,
  SUM(cc.`saldo`) AS saldo,
  COUNT(cc.`id`) AS cuentas
FROM `cuentas_por_cobrar` cc
JOIN `clientes` c ON c.`id` = cc.`cliente_id`
JOIN `estados_cuenta` ec ON ec.`id` = cc.`estado_id`
WHERE ec.`codigo` = 'PENDIENTE'
GROUP BY c.`id`, c.`nombre`;

CREATE OR REPLACE VIEW `v_productos_mas_vendidos` AS
SELECT
  p.`nombre` AS producto,
  pr.`nombre` AS presentacion,
  SUM(vd.`cantidad`) AS unidades,
  SUM(vd.`subtotal`) AS importe
FROM `venta_detalles` vd
JOIN `presentaciones` pr ON pr.`id` = vd.`presentacion_id`
JOIN `productos` p ON p.`id` = pr.`producto_id`
JOIN `ventas` v ON v.`id` = vd.`venta_id`
JOIN `estados_venta` e ON e.`id` = v.`estado_id`
WHERE e.`codigo` <> 'CANCELADA'
GROUP BY p.`nombre`, pr.`nombre`;

CREATE OR REPLACE VIEW `v_ventas_por_usuario` AS
SELECT
  u.`nombre_completo` AS usuario,
  COUNT(v.`id`) AS tickets,
  SUM(v.`total`) AS total
FROM `ventas` v
JOIN `usuarios` u ON u.`id` = v.`usuario_id`
JOIN `estados_venta` e ON e.`id` = v.`estado_id`
WHERE e.`codigo` <> 'CANCELADA'
GROUP BY u.`id`, u.`nombre_completo`;
