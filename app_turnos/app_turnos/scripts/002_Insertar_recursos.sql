-- ==========================================
-- Recursos del Comercio 1
-- ==========================================

select * from comercio ;

INSERT INTO recurso
(
    id_recurso,
    id_comercio,
    recurso,
    tipo_recurso,
    precio_base,
    porcentaje_sena,
    esta_activo
)
VALUES
(
    gen_random_uuid(),
    'd49e9713-81a5-4300-8e6c-bfc2a8873db1',
    'Cancha 1',
    'Fútbol',
    20000,
    30,
    true
);

INSERT INTO recurso
(
    id_recurso,
    id_comercio,
    recurso,
    tipo_recurso,
    precio_base,
    porcentaje_sena,
    esta_activo
)
VALUES
(
    gen_random_uuid(),
    'd49e9713-81a5-4300-8e6c-bfc2a8873db1',
    'Cancha 2',
    'Fútbol',
    22000,
    30,
    true
);

INSERT INTO recurso
(
    id_recurso,
    id_comercio,
    recurso,
    tipo_recurso,
    precio_base,
    porcentaje_sena,
    esta_activo
)
VALUES
(
    gen_random_uuid(),
    'd49e9713-81a5-4300-8e6c-bfc2a8873db1',
    'Cancha Paddle',
    'Paddle',
    18000,
    20,
    true
);

-- ==========================================
-- Recursos del Comercio 2
-- ==========================================

INSERT INTO recurso
(
    id_recurso,
    id_comercio,
    recurso,
    tipo_recurso,
    precio_base,
    porcentaje_sena,
    esta_activo
)
VALUES
(
    gen_random_uuid(),
    'cfbb53f0-96da-43ff-8d30-213d19111c08',
    'Sillón 1',
    'Peluquería',
    8000,
    10,
    true
);

INSERT INTO recurso
(
    id_recurso,
    id_comercio,
    recurso,
    tipo_recurso,
    precio_base,
    porcentaje_sena,
    esta_activo
)
VALUES
(
    gen_random_uuid(),
    'cfbb53f0-96da-43ff-8d30-213d19111c08',
    'Sillón 2',
    'Peluquería',
    8000,
    10,
    true
);