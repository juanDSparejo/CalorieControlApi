-- phpMyAdmin SQL Dump
-- version 5.2.1
-- https://www.phpmyadmin.net/
--
-- Servidor: 127.0.0.1
-- Tiempo de generación: 08-08-2026 a las 20:33:44
-- Versión del servidor: 10.4.32-MariaDB
-- Versión de PHP: 8.2.12

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Base de datos: `nutritrackdb`
--
CREATE DATABASE nutritrackdb;

use nutritrackdb;
-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `actividadfisica`
--

CREATE TABLE `actividadfisica` (
  `Id` int(11) NOT NULL,
  `Nombre` varchar(50) NOT NULL,
  `Factor` decimal(3,2) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Volcado de datos para la tabla `actividadfisica`
--

INSERT INTO `actividadfisica` (`Id`, `Nombre`, `Factor`) VALUES
(1, 'Sedentario', 1.20),
(2, 'Ligero', 1.38),
(3, 'Moderado', 1.55),
(4, 'Intenso', 1.73),
(5, 'Muy intenso', 1.90);

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `comidas`
--

CREATE TABLE `comidas` (
  `Id` int(11) NOT NULL,
  `UsuarioId` int(11) NOT NULL,
  `TipoComidaId` int(11) NOT NULL,
  `Descripcion` varchar(500) NOT NULL,
  `Calorias` int(11) NOT NULL,
  `FechaRegistro` datetime NOT NULL DEFAULT current_timestamp()
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Volcado de datos para la tabla `comidas`
--

INSERT INTO `comidas` (`Id`, `UsuarioId`, `TipoComidaId`, `Descripcion`, `Calorias`, `FechaRegistro`) VALUES
(2, 1, 1, '3 huevos, 200gm de arroz y 30gm de aguacate', 430, '2026-08-08 10:09:24'),
(3, 1, 2, '300gm de arroz, 300gm de pollo', 656, '2026-08-08 10:16:45'),
(4, 1, 3, '200gm de bollo arina , 300gm carne molida', 589, '2026-08-08 11:43:20');

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `objetivos`
--

CREATE TABLE `objetivos` (
  `Id` int(11) NOT NULL,
  `Nombre` varchar(50) NOT NULL,
  `Descripcion` varchar(200) NOT NULL,
  `AjusteCalorias` int(11) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Volcado de datos para la tabla `objetivos`
--

INSERT INTO `objetivos` (`Id`, `Nombre`, `Descripcion`, `AjusteCalorias`) VALUES
(1, 'Bajar de peso', 'Reducir el consumo calórico diario.', -500),
(2, 'Mantener peso', 'Mantener el peso corporal actual.', 0),
(3, 'Subir de peso', 'Incrementar el consumo calórico diario.', 300);

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `tiposcomida`
--

CREATE TABLE `tiposcomida` (
  `Id` int(11) NOT NULL,
  `Nombre` varchar(30) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Volcado de datos para la tabla `tiposcomida`
--

INSERT INTO `tiposcomida` (`Id`, `Nombre`) VALUES
(2, 'Almuerzo'),
(3, 'Cena'),
(1, 'Desayuno'),
(4, 'Snack');

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `usuarios`
--

CREATE TABLE `usuarios` (
  `Id` int(11) NOT NULL,
  `Nombre` varchar(100) NOT NULL,
  `Email` varchar(150) NOT NULL,
  `FechaNacimiento` date NOT NULL,
  `Peso` decimal(5,2) NOT NULL,
  `Estatura` decimal(4,2) NOT NULL,
  `Sexo` enum('Masculino','Femenino','Otro') NOT NULL,
  `ObjetivoId` int(11) NOT NULL,
  `ActividadFisicaId` int(11) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_general_ci;

--
-- Volcado de datos para la tabla `usuarios`
--

INSERT INTO `usuarios` (`Id`, `Nombre`, `Email`, `FechaNacimiento`, `Peso`, `Estatura`, `Sexo`, `ObjetivoId`, `ActividadFisicaId`) VALUES
(1, 'Juan', 'juansanchez@gmail.com', '2003-08-01', 70.50, 1.70, 'Masculino', 1, 1);

--
-- Índices para tablas volcadas
--

--
-- Indices de la tabla `actividadfisica`
--
ALTER TABLE `actividadfisica`
  ADD PRIMARY KEY (`Id`);

--
-- Indices de la tabla `comidas`
--
ALTER TABLE `comidas`
  ADD PRIMARY KEY (`Id`),
  ADD KEY `FK_Comidas_Usuarios` (`UsuarioId`),
  ADD KEY `FK_Comidas_TiposComida` (`TipoComidaId`);

--
-- Indices de la tabla `objetivos`
--
ALTER TABLE `objetivos`
  ADD PRIMARY KEY (`Id`);

--
-- Indices de la tabla `tiposcomida`
--
ALTER TABLE `tiposcomida`
  ADD PRIMARY KEY (`Id`),
  ADD UNIQUE KEY `Nombre` (`Nombre`);

--
-- Indices de la tabla `usuarios`
--
ALTER TABLE `usuarios`
  ADD PRIMARY KEY (`Id`),
  ADD UNIQUE KEY `Email` (`Email`),
  ADD KEY `FK_Usuarios_Objetivos` (`ObjetivoId`),
  ADD KEY `FK_Usuarios_ActividadFisica` (`ActividadFisicaId`);

--
-- AUTO_INCREMENT de las tablas volcadas
--

--
-- AUTO_INCREMENT de la tabla `actividadfisica`
--
ALTER TABLE `actividadfisica`
  MODIFY `Id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=6;

--
-- AUTO_INCREMENT de la tabla `comidas`
--
ALTER TABLE `comidas`
  MODIFY `Id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=5;

--
-- AUTO_INCREMENT de la tabla `objetivos`
--
ALTER TABLE `objetivos`
  MODIFY `Id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=4;

--
-- AUTO_INCREMENT de la tabla `tiposcomida`
--
ALTER TABLE `tiposcomida`
  MODIFY `Id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=5;

--
-- AUTO_INCREMENT de la tabla `usuarios`
--
ALTER TABLE `usuarios`
  MODIFY `Id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=2;

--
-- Restricciones para tablas volcadas
--

--
-- Filtros para la tabla `comidas`
--
ALTER TABLE `comidas`
  ADD CONSTRAINT `FK_Comidas_TiposComida` FOREIGN KEY (`TipoComidaId`) REFERENCES `tiposcomida` (`Id`),
  ADD CONSTRAINT `FK_Comidas_Usuarios` FOREIGN KEY (`UsuarioId`) REFERENCES `usuarios` (`Id`) ON DELETE CASCADE;

--
-- Filtros para la tabla `usuarios`
--
ALTER TABLE `usuarios`
  ADD CONSTRAINT `FK_Usuarios_ActividadFisica` FOREIGN KEY (`ActividadFisicaId`) REFERENCES `actividadfisica` (`Id`),
  ADD CONSTRAINT `FK_Usuarios_Objetivos` FOREIGN KEY (`ObjetivoId`) REFERENCES `objetivos` (`Id`);
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
