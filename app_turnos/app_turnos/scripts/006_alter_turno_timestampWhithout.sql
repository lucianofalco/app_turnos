ALTER TABLE turno
ALTER COLUMN fecha_inicio TYPE timestamp without time zone;

ALTER TABLE turno
ALTER COLUMN fecha_fin TYPE timestamp without time zone;

SELECT
column_name,
data_type
FROM information_schema.columns
WHERE table_name='turno';

--1cb31324-707d-4a69-b159-ba2f14134989


