-- ======================================================
-- DATOS DE PRUEBA - APP TURNOS
-- ======================================================

-----------------------------
-- COMERCIO
-----------------------------
INSERT INTO comercio
(comercio, telefono_whatsapp, hora_apertura, hora_cierre)
VALUES
('Complejo Deportivo Norte', '3815551111', '09:00', '18:00');

-----------------------------
-- RECURSOS
-----------------------------
INSERT INTO recurso
(
    id_comercio,
    recurso,
    tipo_recurso,
    precio_base,
    porcentaje_sena,
    esta_activo,
    duracion_turno_minutos
)
SELECT
    id_comercio,
    'Cancha 1',
    'Fútbol',
    20000,
    30,
    true,
    60
FROM comercio
WHERE comercio='Complejo Deportivo Norte';

INSERT INTO recurso
(
    id_comercio,
    recurso,
    tipo_recurso,
    precio_base,
    porcentaje_sena,
    esta_activo,
    duracion_turno_minutos
)
SELECT
    id_comercio,
    'Cancha 2',
    'Fútbol',
    22000,
    30,
    true,
    60
FROM comercio
WHERE comercio='Complejo Deportivo Norte';

INSERT INTO recurso
(
    id_comercio,
    recurso,
    tipo_recurso,
    precio_base,
    porcentaje_sena,
    esta_activo,
    duracion_turno_minutos
)
SELECT
    id_comercio,
    'Cancha Paddle',
    'Paddle',
    18000,
    20,
    true,
    90
FROM comercio
WHERE comercio='Complejo Deportivo Norte';

-----------------------------
-- CLIENTES
-----------------------------
INSERT INTO cliente
(id_comercio,nombre_cliente,telefono)
SELECT id_comercio,'Juan Pérez','3814000001'
FROM comercio
WHERE comercio='Complejo Deportivo Norte';

INSERT INTO cliente
(id_comercio,nombre_cliente,telefono)
SELECT id_comercio,'María Gómez','3814000002'
FROM comercio
WHERE comercio='Complejo Deportivo Norte';

INSERT INTO cliente
(id_comercio,nombre_cliente,telefono)
SELECT id_comercio,'Carlos Ruiz','3814000003'
FROM comercio
WHERE comercio='Complejo Deportivo Norte';

-----------------------------
-- USUARIOS
-----------------------------
INSERT INTO usuario
(
    id_comercio,
    email,
    password_hash,
    rol,
    nombre_usuario
)
SELECT
    id_comercio,
    'admin@complejo.com',
    '123456',
    'Administrador',
    'Administrador'
FROM comercio
WHERE comercio='Complejo Deportivo Norte';

INSERT INTO usuario
(
    id_comercio,
    email,
    password_hash,
    rol,
    nombre_usuario
)
SELECT
    id_comercio,
    'empleado@complejo.com',
    '123456',
    'Empleado',
    'Empleado 1'
FROM comercio
WHERE comercio='Complejo Deportivo Norte';

--------------------------------------------------------
-- TURNOS
--------------------------------------------------------

-- Cancha 1
INSERT INTO turno
(
    id_recurso,
    id_cliente,
    id_usuario_creador,
    fecha_inicio,
    fecha_fin,
    estado_turno
)
SELECT
    r.id_recurso,
    c.id_cliente,
    u.id_usuario,
    '2026-07-22 09:00',
    '2026-07-22 10:00',
    'Reservado'
FROM recurso r
JOIN comercio co ON co.id_comercio=r.id_comercio
JOIN cliente c ON c.nombre_cliente='Juan Pérez'
JOIN usuario u ON u.nombre_usuario='Administrador'
WHERE r.recurso='Cancha 1'
AND co.comercio='Complejo Deportivo Norte';

INSERT INTO turno
(
    id_recurso,
    id_cliente,
    id_usuario_creador,
    fecha_inicio,
    fecha_fin,
    estado_turno
)
SELECT
    r.id_recurso,
    c.id_cliente,
    u.id_usuario,
    '2026-07-22 11:00',
    '2026-07-22 12:00',
    'Reservado'
FROM recurso r
JOIN comercio co ON co.id_comercio=r.id_comercio
JOIN cliente c ON c.nombre_cliente='María Gómez'
JOIN usuario u ON u.nombre_usuario='Administrador'
WHERE r.recurso='Cancha 1'
AND co.comercio='Complejo Deportivo Norte';

INSERT INTO turno
(
    id_recurso,
    id_cliente,
    id_usuario_creador,
    fecha_inicio,
    fecha_fin,
    estado_turno
)
SELECT
    r.id_recurso,
    c.id_cliente,
    u.id_usuario,
    '2026-07-22 15:00',
    '2026-07-22 16:00',
    'Reservado'
FROM recurso r
JOIN comercio co ON co.id_comercio=r.id_comercio
JOIN cliente c ON c.nombre_cliente='Carlos Ruiz'
JOIN usuario u ON u.nombre_usuario='Administrador'
WHERE r.recurso='Cancha 1'
AND co.comercio='Complejo Deportivo Norte';

--------------------------------------------------------
-- CANCHA 2
--------------------------------------------------------

INSERT INTO turno
(
    id_recurso,
    id_cliente,
    id_usuario_creador,
    fecha_inicio,
    fecha_fin,
    estado_turno
)
SELECT
    r.id_recurso,
    c.id_cliente,
    u.id_usuario,
    '2026-07-22 10:00',
    '2026-07-22 11:00',
    'Reservado'
FROM recurso r
JOIN comercio co ON co.id_comercio=r.id_comercio
JOIN cliente c ON c.nombre_cliente='Juan Pérez'
JOIN usuario u ON u.nombre_usuario='Administrador'
WHERE r.recurso='Cancha 2'
AND co.comercio='Complejo Deportivo Norte';

INSERT INTO turno
(
    id_recurso,
    id_cliente,
    id_usuario_creador,
    fecha_inicio,
    fecha_fin,
    estado_turno
)
SELECT
    r.id_recurso,
    c.id_cliente,
    u.id_usuario,
    '2026-07-22 13:00',
    '2026-07-22 14:00',
    'Reservado'
FROM recurso r
JOIN comercio co ON co.id_comercio=r.id_comercio
JOIN cliente c ON c.nombre_cliente='María Gómez'
JOIN usuario u ON u.nombre_usuario='Administrador'
WHERE r.recurso='Cancha 2'
AND co.comercio='Complejo Deportivo Norte';

--------------------------------------------------------
-- PADDLE (90 minutos)
--------------------------------------------------------

INSERT INTO turno
(
    id_recurso,
    id_cliente,
    id_usuario_creador,
    fecha_inicio,
    fecha_fin,
    estado_turno
)
SELECT
    r.id_recurso,
    c.id_cliente,
    u.id_usuario,
    '2026-07-22 09:00',
    '2026-07-22 10:30',
    'Reservado'
FROM recurso r
JOIN comercio co ON co.id_comercio=r.id_comercio
JOIN cliente c ON c.nombre_cliente='Carlos Ruiz'
JOIN usuario u ON u.nombre_usuario='Administrador'
WHERE r.recurso='Cancha Paddle'
AND co.comercio='Complejo Deportivo Norte';

INSERT INTO turno
(
    id_recurso,
    id_cliente,
    id_usuario_creador,
    fecha_inicio,
    fecha_fin,
    estado_turno
)
SELECT
    r.id_recurso,
    c.id_cliente,
    u.id_usuario,
    '2026-07-22 12:00',
    '2026-07-22 13:30',
    'Reservado'
FROM recurso r
JOIN comercio co ON co.id_comercio=r.id_comercio
JOIN cliente c ON c.nombre_cliente='Juan Pérez'
JOIN usuario u ON u.nombre_usuario='Administrador'
WHERE r.recurso='Cancha Paddle'
AND co.comercio='Complejo Deportivo Norte';




INSERT INTO turno
(
 id_turno,
 id_recurso,
 id_cliente,
 fecha_inicio,
 fecha_fin,
 estado_turno,
 precio_turno
)
VALUES
(
 gen_random_uuid(),
 '1cb31324-707d-4a69-b159-ba2f14134989',
 '8a612a5f-9f2d-4909-be2e-5195e0d36ec1',
 '2026-07-21 12:00:00',
 '2026-07-21 13:00:00',
 'Confirmado',
 5000
);

UPDATE turno
SET fecha_inicio='2026-07-21 12:30:00',
    fecha_fin='2026-07-21 13:30:00'
WHERE id_recurso='1cb31324-707d-4a69-b159-ba2f14134989';


UPDATE comercio
SET hora_apertura = '08:00:00',
    hora_cierre = '23:00:00'
WHERE id_comercio = 'bb14f005-7c08-47e2-b6e6-51dce54a9aef';


SELECT 
    r.id_recurso,
    r.recurso,
    c.id_comercio,
    c.comercio,
    c.hora_apertura,
    c.hora_cierre
FROM recurso r
JOIN comercio c 
ON r.id_comercio = c.id_comercio
WHERE r.id_recurso = '1cb31324-707d-4a69-b159-ba2f14134989';

UPDATE comercio
SET 
    hora_apertura = '20:00:00',
    hora_cierre = '02:00:00'
WHERE id_comercio = 'bb14f005-7c08-47e2-b6e6-51dce54a9aef';

SELECT 
    id_comercio,
    comercio,
    hora_apertura,
    hora_cierre
FROM comercio
WHERE id_comercio = 'bb14f005-7c08-47e2-b6e6-51dce54a9aef';

select * from recurso
where id_comercio = 'bb14f005-7c08-47e2-b6e6-51dce54a9aef';