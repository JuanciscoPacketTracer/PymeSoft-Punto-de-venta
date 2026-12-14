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

-- __INVENTORY__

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
