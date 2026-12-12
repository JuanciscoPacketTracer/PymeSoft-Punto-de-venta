-- ============================================================
-- PymeSoftJuan · Base de datos `bdpymes`
-- Esquema y datos de demostración
--
-- Basado en el respaldo original de bdpymes (MySQL 5.7, 2024).
-- Los datos personales del respaldo original se reemplazaron por
-- datos ficticios para poder publicar el repositorio.
--
-- ATENCIÓN: este script elimina y recrea las tablas de `bdpymes`.
-- Si ya tienes datos, genera un respaldo antes de importarlo.
--
-- Importar con:
--   mysql -u root -p < db/bdpymes.sql
-- ============================================================

CREATE DATABASE IF NOT EXISTS `bdpymes`
  DEFAULT CHARACTER SET utf8
  COLLATE utf8_general_ci;

USE `bdpymes`;
-- MySQL dump 10.13  Distrib 5.7.17, for Win32 (AMD64)
--
-- Host: localhost    Database: bdpymes
-- ------------------------------------------------------
-- Server version	5.7.17-log

/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8 */;
/*!40103 SET @OLD_TIME_ZONE=@@TIME_ZONE */;
/*!40103 SET TIME_ZONE='+00:00' */;
/*!40014 SET @OLD_UNIQUE_CHECKS=@@UNIQUE_CHECKS, UNIQUE_CHECKS=0 */;
/*!40014 SET @OLD_FOREIGN_KEY_CHECKS=@@FOREIGN_KEY_CHECKS, FOREIGN_KEY_CHECKS=0 */;
/*!40101 SET @OLD_SQL_MODE=@@SQL_MODE, SQL_MODE='NO_AUTO_VALUE_ON_ZERO' */;
/*!40111 SET @OLD_SQL_NOTES=@@SQL_NOTES, SQL_NOTES=0 */;

--
-- Table structure for table `articulos`
--

DROP TABLE IF EXISTS `articulos`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `articulos` (
  `CodiArti` varchar(16) NOT NULL,
  `DescArti` varchar(72) NOT NULL,
  `PrecCompArti` float(16,2) NOT NULL,
  `PrecVentArti` float(16,2) NOT NULL,
  `ExisArti` int(8) NOT NULL,
  `StocMinArti` int(8) NOT NULL,
  `StocMaxArti` int(8) NOT NULL,
  `proveedores_IdProv` int(8) NOT NULL,
  PRIMARY KEY (`CodiArti`,`proveedores_IdProv`),
  KEY `fk_articulos_proveedores1_idx` (`proveedores_IdProv`),
  CONSTRAINT `fk_articulos_proveedores1` FOREIGN KEY (`proveedores_IdProv`) REFERENCES `proveedores` (`IdProv`) ON DELETE NO ACTION ON UPDATE NO ACTION
) ENGINE=InnoDB DEFAULT CHARSET=utf8;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `articulos`
--

LOCK TABLES `articulos` WRITE;
/*!40000 ALTER TABLE `articulos` DISABLE KEYS */;
INSERT INTO `articulos` VALUES ('1','Café molido 500 g',85.00,129.00,24,5,40,1),('2','Refresco 600 ml',12.00,18.00,48,10,80,1),('3','Galletas de avena',9.50,15.00,3,5,30,1);
/*!40000 ALTER TABLE `articulos` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `clientes`
--

DROP TABLE IF EXISTS `clientes`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `clientes` (
  `IdClie` int(8) NOT NULL AUTO_INCREMENT,
  `RFCClie` varchar(56) NOT NULL,
  `NombClie` varchar(64) NOT NULL,
  `DireClie` varchar(64) NOT NULL,
  `TeleClie` varchar(16) NOT NULL,
  `EmaiClie` varchar(64) NOT NULL,
  PRIMARY KEY (`IdClie`)
) ENGINE=InnoDB AUTO_INCREMENT=4 DEFAULT CHARSET=utf8;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `clientes`
--

LOCK TABLES `clientes` WRITE;
/*!40000 ALTER TABLE `clientes` DISABLE KEYS */;
INSERT INTO `clientes` VALUES (1,'XAXX010101000','PÚBLICO EN GENERAL','Sin dirección registrada','0000000000','publico@example.com'),(2,'DEMO010101AB1','Cliente de Prueba','Calle Demo 123','5555555555','cliente@example.com');
/*!40000 ALTER TABLE `clientes` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `contenidoticket`
--

DROP TABLE IF EXISTS `contenidoticket`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `contenidoticket` (
  `IdContTick` int(48) NOT NULL AUTO_INCREMENT,
  `CantArti` int(8) NOT NULL,
  `TotaArti` float(16,2) NOT NULL,
  `articulos_CodiArti` varchar(16) NOT NULL,
  `encabezadoticket_IdEncaTick` int(24) NOT NULL,
  PRIMARY KEY (`IdContTick`,`articulos_CodiArti`,`encabezadoticket_IdEncaTick`),
  KEY `fk_contenidoticket_articulos_idx` (`articulos_CodiArti`),
  KEY `fk_contenidoticket_encabezadoticket1_idx` (`encabezadoticket_IdEncaTick`),
  CONSTRAINT `fk_contenidoticket_articulos` FOREIGN KEY (`articulos_CodiArti`) REFERENCES `articulos` (`CodiArti`) ON DELETE NO ACTION ON UPDATE NO ACTION,
  CONSTRAINT `fk_contenidoticket_encabezadoticket1` FOREIGN KEY (`encabezadoticket_IdEncaTick`) REFERENCES `encabezadoticket` (`IdEncaTick`) ON DELETE NO ACTION ON UPDATE NO ACTION
) ENGINE=InnoDB AUTO_INCREMENT=5 DEFAULT CHARSET=utf8;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `contenidoticket`
--

LOCK TABLES `contenidoticket` WRITE;
/*!40000 ALTER TABLE `contenidoticket` DISABLE KEYS */;
INSERT INTO `contenidoticket` VALUES (1,2,258.00,'1',1),(2,1,18.00,'2',1);
/*!40000 ALTER TABLE `contenidoticket` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `deudas`
--

DROP TABLE IF EXISTS `deudas`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `deudas` (
  `CanDeu` float NOT NULL,
  `clientes_IdClie` int(8) NOT NULL,
  PRIMARY KEY (`CanDeu`,`clientes_IdClie`),
  KEY `fk_Deudas_clientes1_idx` (`clientes_IdClie`),
  CONSTRAINT `fk_Deudas_clientes1` FOREIGN KEY (`clientes_IdClie`) REFERENCES `clientes` (`IdClie`) ON DELETE NO ACTION ON UPDATE NO ACTION
) ENGINE=InnoDB DEFAULT CHARSET=utf8;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `deudas`
--

LOCK TABLES `deudas` WRITE;
/*!40000 ALTER TABLE `deudas` DISABLE KEYS */;
INSERT INTO `deudas` VALUES (150.00,2);
/*!40000 ALTER TABLE `deudas` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `encabezadoticket`
--

DROP TABLE IF EXISTS `encabezadoticket`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `encabezadoticket` (
  `IdEncaTick` int(24) NOT NULL AUTO_INCREMENT,
  `TotaTick` float(16,2) NOT NULL,
  `PagoTick` float(16,2) NOT NULL,
  `CambTick` float(8,2) NOT NULL,
  `FechTick` varchar(8) NOT NULL,
  `HoraTick` varchar(8) NOT NULL,
  `clientes_IdClie` int(8) NOT NULL,
  `usuarios_IdUsu` int(8) NOT NULL,
  PRIMARY KEY (`IdEncaTick`,`clientes_IdClie`,`usuarios_IdUsu`),
  KEY `fk_encabezadoticket_clientes1_idx` (`clientes_IdClie`),
  KEY `fk_encabezadoticket_usuarios1_idx` (`usuarios_IdUsu`),
  CONSTRAINT `fk_encabezadoticket_clientes1` FOREIGN KEY (`clientes_IdClie`) REFERENCES `clientes` (`IdClie`) ON DELETE NO ACTION ON UPDATE NO ACTION,
  CONSTRAINT `fk_encabezadoticket_usuarios1` FOREIGN KEY (`usuarios_IdUsu`) REFERENCES `usuarios` (`IdUsu`) ON DELETE NO ACTION ON UPDATE NO ACTION
) ENGINE=InnoDB AUTO_INCREMENT=5 DEFAULT CHARSET=utf8;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `encabezadoticket`
--

LOCK TABLES `encabezadoticket` WRITE;
/*!40000 ALTER TABLE `encabezadoticket` DISABLE KEYS */;
INSERT INTO `encabezadoticket` VALUES (1,320.16,350.00,29.84,'10/12/26','10:15',2,1);
/*!40000 ALTER TABLE `encabezadoticket` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `proveedores`
--

DROP TABLE IF EXISTS `proveedores`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `proveedores` (
  `IdProv` int(8) NOT NULL AUTO_INCREMENT,
  `RFCProv` varchar(16) NOT NULL,
  `NombProv` varchar(64) NOT NULL,
  `DireProv` varchar(64) NOT NULL,
  `TeleProv` char(16) NOT NULL,
  `EmaiProv` varchar(64) NOT NULL,
  PRIMARY KEY (`IdProv`)
) ENGINE=InnoDB AUTO_INCREMENT=2 DEFAULT CHARSET=utf8;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `proveedores`
--

LOCK TABLES `proveedores` WRITE;
/*!40000 ALTER TABLE `proveedores` DISABLE KEYS */;
INSERT INTO `proveedores` VALUES (1,'DEMO010101XY2','Distribuidora de Prueba','Av. Proveedor 456','5555555556','proveedor@example.com');
/*!40000 ALTER TABLE `proveedores` ENABLE KEYS */;
UNLOCK TABLES;

--
-- Table structure for table `usuarios`
--

DROP TABLE IF EXISTS `usuarios`;
/*!40101 SET @saved_cs_client     = @@character_set_client */;
/*!40101 SET character_set_client = utf8 */;
CREATE TABLE `usuarios` (
  `IdUsu` int(8) NOT NULL AUTO_INCREMENT,
  `NombUsua` varchar(20) NOT NULL,
  `ClavUsua` varchar(20) NOT NULL,
  `RolUsua` varchar(13) NOT NULL,
  PRIMARY KEY (`IdUsu`)
) ENGINE=InnoDB AUTO_INCREMENT=3 DEFAULT CHARSET=utf8;
/*!40101 SET character_set_client = @saved_cs_client */;

--
-- Dumping data for table `usuarios`
--

LOCK TABLES `usuarios` WRITE;
/*!40000 ALTER TABLE `usuarios` DISABLE KEYS */;
INSERT INTO `usuarios` VALUES (1,'admin','admin123','ADMINISTRADOR'),(2,'supervisor','super123','SUPERVISOR'),(3,'operador','oper123','OPERADOR');
/*!40000 ALTER TABLE `usuarios` ENABLE KEYS */;
UNLOCK TABLES;
/*!40103 SET TIME_ZONE=@OLD_TIME_ZONE */;

/*!40101 SET SQL_MODE=@OLD_SQL_MODE */;
/*!40014 SET FOREIGN_KEY_CHECKS=@OLD_FOREIGN_KEY_CHECKS */;
/*!40014 SET UNIQUE_CHECKS=@OLD_UNIQUE_CHECKS */;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
/*!40111 SET SQL_NOTES=@OLD_SQL_NOTES */;

-- Dump completed on 2024-11-22 10:03:40
