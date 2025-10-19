CREATE DATABASE almacen;

CREATE TABLE usuarios (
    Id INT NOT NULL AUTO_INCREMENT,
    NombreUsuario VARCHAR(50) NOT NULL UNIQUE,
    Clave VARCHAR(255) NOT NULL,
    Email VARCHAR(100) NULL,
    PRIMARY KEY (Id)
) ENGINE=InnoDB;
 
 
INSERT INTO usuarios (NombreUsuario, Clave, Email) 
VALUES ('admin', '123456', 'admin@ejemplo.com');
 
create table modulos(
id int PRIMARY key,
nombre varchar(100)
);
 

 
insert into modulos values(1,'productos'),(2,'usuarios');
 
 
create table usuarios_permisos(
id int PRIMARY key,
usuario_id int,
modulo_id int,
permiso_escritura BOOLEAN,
permiso_leer_abrir BOOLEAN,
FOREIGN KEY(usuario_id) REFERENCES usuarios(Id),
FOREIGN KEY(modulo_id) REFERENCES modulos(Id));
 
 
insert into usuarios_permisos VALUES(1,1,1,1,1), (2,1,2,0,0);
 
 
SELECT
    u.Id AS ID_Usuario,
    u.NombreUsuario,
    u.Email,
    m.nombre AS Nombre_Modulo,
    up.permiso_escritura AS Permiso_Escritura,
    up.permiso_leer_abrir AS Permiso_Leer_Abrir
FROM
    usuarios u
JOIN
    usuarios_permisos up ON u.Id = up.usuario_id
JOIN
    modulos m ON up.modulo_id = m.id
WHERE
    u.NombreUsuario = 'admin' AND u.Clave = '123456'
ORDER BY
    u.NombreUsuario, m.nombre;
    
    
    
    
CREATE OR REPLACE VIEW v_Usuarios AS
SELECT
	u.Id,
    u.NombreUsuario,
    u.Clave,
    u.Email
FROM
    usuarios u;
    
    
    

DROP PROCEDURE IF EXISTS p_InsertarUsuario;
CREATE PROCEDURE p_InsertarUsuario
(
 IN _nombre VARCHAR(50),
 IN _clave VARCHAR(255),
 IN _email VARCHAR(100)
)
BEGIN

	DECLARE existe INT DEFAULT 0;
	SELECT COUNT(*) FROM usuarios WHERE NombreUsuario=_nombre INTO existe; 
	
	IF existe=0 THEN
	INSERT INTO usuarios (Id, NombreUsuario, Clave, Email) VALUES (null, _nombre, _clave, _email);
	
	ELSE
	SELECT 'Usuario ya existente.';
	
	END IF;
END;


