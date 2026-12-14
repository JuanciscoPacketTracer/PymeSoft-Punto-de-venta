-- ============================================================
-- PymeSoft · Actualización de identidad del producto
--
-- Úsalo si tu base `pymesoft` ya existía antes de la tabla
-- `configuracion`. Es idempotente: se puede ejecutar más de una vez.
-- ============================================================

USE `pymesoft`;

CREATE TABLE IF NOT EXISTS `configuracion` (
  `clave` VARCHAR(64) NOT NULL,
  `valor` TEXT NULL,
  `tipo` VARCHAR(16) NOT NULL DEFAULT 'texto',
  `grupo` VARCHAR(32) NOT NULL DEFAULT 'general',
  `descripcion` VARCHAR(255) NULL,
  `updated_at` TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
  PRIMARY KEY (`clave`)
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

INSERT INTO `configuracion` (`clave`, `valor`, `tipo`, `grupo`, `descripcion`) VALUES
('producto_nombre', 'Pymesoft', 'texto', 'identidad', 'Nombre visible del producto.'),
('color_primario', '#7CBEE8', 'color', 'identidad', 'Color principal de botones y acentos.'),
('color_secundario', '#FFD366', 'color', 'identidad', 'Color secundario de acciones y superficies.'),
('color_acento', '#A8D8F5', 'color', 'identidad', 'Color de fondo y superficies de apoyo.'),
('logo_path', NULL, 'ruta', 'identidad', 'Ruta del icono personalizado; vacío usa el logo del proyecto.')
ON DUPLICATE KEY UPDATE
  `tipo` = VALUES(`tipo`),
  `grupo` = VALUES(`grupo`),
  `descripcion` = VALUES(`descripcion`);
