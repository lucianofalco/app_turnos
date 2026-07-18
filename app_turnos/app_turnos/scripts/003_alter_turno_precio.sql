-- Fecha: 18/07/2026
-- Motivo:
-- Se agrega el precio del turno para conservar el valor histórico.
ALTER TABLE turno
ADD COLUMN precio_turno NUMERIC(10,2) NOT NULL DEFAULT 0;