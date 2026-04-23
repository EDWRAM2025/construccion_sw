-- =============================================
-- ConstruSoftTicket - Script de Base de Datos
-- PostgreSQL
-- =============================================

-- 1. Crear la base de datos
CREATE DATABASE "ConstruSoftTicketDB";

-- 2. Conectarse a la base de datos y crear la tabla de tickets
-- \c ConstruSoftTicketDB

-- CREATE TABLE "Tickets" (
--     "Id" SERIAL PRIMARY KEY,
--     "Title" VARCHAR(200) NOT NULL,
--     "Description" TEXT NOT NULL,
--     "Status" VARCHAR(50) NOT NULL DEFAULT 'Pendiente',
--     "CreatedAt" TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
-- );
