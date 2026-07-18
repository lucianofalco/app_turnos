-- Fecha: 18/07/2026
-- Motivo:
-- Se agrega la duracion de cada turno en minutos para poder

ALTER TABLE recurso
ADD COLUMN duracion_turno_minutos INTEGER NOT NULL DEFAULT 60;