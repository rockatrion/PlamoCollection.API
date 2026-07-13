select current_database();
SELECT current_user;
SELECT version();

CREATE TABLE prueba (
    id INTEGER PRIMARY KEY,
    nombre VARCHAR(50)
);

select * from prueba;

INSERT INTO prueba VALUES (1, 'Hola Plamo');

DROP TABLE prueba;

CREATE TABLE usuario (
    id_usuario BIGSERIAL PRIMARY KEY,
    username VARCHAR(50) NOT NULL UNIQUE,
    password_hash VARCHAR(255) NOT NULL,
    email VARCHAR(100) UNIQUE,
    nombre VARCHAR(100),
    estado CHAR(1) NOT NULL DEFAULT 'A',
    fecha_creacion TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    fecha_ultimo_login TIMESTAMP,
    intentos_fallidos INTEGER DEFAULT 0,
    bloqueado CHAR(1) NOT NULL DEFAULT 'N'
);

CREATE TABLE sesion_usuario (
    id_sesion BIGSERIAL PRIMARY KEY,
    id_usuario BIGINT NOT NULL,
    token VARCHAR(500) NOT NULL,
    fecha_inicio TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    fecha_expiracion TIMESTAMP NOT NULL,
    activo CHAR(1) NOT NULL DEFAULT 'S',
    CONSTRAINT fk_sesion_usuario 
        FOREIGN KEY (id_usuario) REFERENCES usuario(id_usuario)
);

Diferencias importantes:

select * from usuario;






INSERT INTO usuario (username, password_hash, email, nombre)
VALUES ('admin', '$2b$10$ejemplo_hash_admin', 'admin@empresa.com', 'Administrador del Sistema');

INSERT INTO usuario (username, password_hash, email, nombre)
VALUES ('jperez', '$2b$10$ejemplo_hash_jperez', 'jperez@empresa.com', 'Juan Perez');

UPDATE usuario
SET password_hash = '$2a$11$3Kj8sA9........'
WHERE username = 'admin';


SELECT username, length(password_hash), password_hash
FROM usuario;


INSERT INTO usuario 
(username, password_hash, email, nombre)
VALUES
('admin', '$2y$10$J8sFCW/4YbCfPJo5S3oUJu2cOTc8h7aVfMX1FFotN02sOWa4CFfUi', 'admin@empresa.com', 'Administrador del Sistema');


INSERT INTO usuario 
(username, password_hash, email, nombre)
VALUES
('jperez', '$2y$10$J8sFCW/4YbCfPJo5S3oUJu2cOTc8h7aVfMX1FFotN02sOWa4CFfUi', 'jperez@empresa.com', 'Juan Perez');


ALTER TABLE usuario
ADD COLUMN fecha_ultimo_login TIMESTAMP,
ADD COLUMN intentos_fallidos INTEGER DEFAULT 0,
ADD COLUMN bloqueado CHAR(1) DEFAULT 'N' NOT NULL;


ALTER TABLE usuario
ALTER COLUMN intentos_fallidos SET DEFAULT 0;

ALTER TABLE usuario
ALTER COLUMN estado SET DEFAULT 'A';

ALTER TABLE usuario
ALTER COLUMN bloqueado SET DEFAULT 'N';