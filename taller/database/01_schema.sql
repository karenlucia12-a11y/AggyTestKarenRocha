-- PostgreSQL: taller_karen_rocha
CREATE TABLE estatus (
    id     INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    nombre VARCHAR(30) NOT NULL UNIQUE
);

CREATE TABLE cliente (
    id       INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    nombre   VARCHAR(60) NOT NULL,
    apellido VARCHAR(60) NOT NULL,
    celular  VARCHAR(20) NOT NULL
);

CREATE TABLE auto (
    id    INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    marca VARCHAR(50) NOT NULL,
    placa VARCHAR(15) NOT NULL UNIQUE
);

CREATE TABLE empleado (
    id            INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    nombre        VARCHAR(100) NOT NULL,
    tipo_empleado SMALLINT NOT NULL CHECK (tipo_empleado IN (1, 2)), -- 1 Gerente, 2 Empleado
    celular       VARCHAR(20) NOT NULL
);

CREATE TABLE servicio (
    id            INT GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
    id_auto       INT NOT NULL REFERENCES auto(id),
    id_cliente    INT NOT NULL REFERENCES cliente(id),
    id_empleado   INT NOT NULL REFERENCES empleado(id),
    id_estatus    INT NOT NULL REFERENCES estatus(id),
    detalle       VARCHAR(500) NOT NULL,
    kilometraje   INT NOT NULL CHECK (kilometraje >= 0),
    fecha_ingreso DATE NOT NULL,
    fecha_salida  DATE NULL,
    CHECK (fecha_salida IS NULL OR fecha_salida >= fecha_ingreso)
);

CREATE INDEX ix_servicio_fecha_ingreso ON servicio(fecha_ingreso);
CREATE INDEX ix_servicio_fecha_salida  ON servicio(fecha_salida);
CREATE INDEX ix_servicio_empleado      ON servicio(id_empleado);
CREATE INDEX ix_servicio_cliente       ON servicio(id_cliente);
CREATE INDEX ix_servicio_estatus       ON servicio(id_estatus);
