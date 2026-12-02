-- Ejecutar DESPUÉS de 01_schema.sql (tablas vacías, los IDs inician en 1)
INSERT INTO estatus (nombre) VALUES ('Ingreso'), ('En Revisión'), ('En Mantenimiento'), ('Listo');

INSERT INTO empleado (nombre, tipo_empleado, celular) VALUES
('Roberto Salinas',   1, '8112345601'),
('Patricia Gómez',    1, '8112345602'),
('Luis Hernández',    2, '8112345603'),
('Marco Treviño',     2, '8112345604'),
('Andrea Ruiz',       2, '8112345605'),
('Jorge Cantú',       2, '8112345606'),
('Daniela Ortega',    2, '8112345607'),
('Fernando Leal',     2, '8112345608'),
('Sofía Villarreal',  2, '8112345609'),
('Ricardo Mendoza',   2, '8112345610');

INSERT INTO cliente (nombre, apellido, celular) VALUES
('Carlos',   'Martínez', '8181000001'),
('María',    'López',    '8181000002'),
('José',     'García',   '8181000003'),
('Ana',      'Rodríguez','8181000004'),
('Miguel',   'Sánchez',  '8181000005'),
('Laura',    'Ramírez',  '8181000006'),
('Pedro',    'Torres',   '8181000007'),
('Elena',    'Flores',   '8181000008'),
('Diego',    'Vázquez',  '8181000009'),
('Valeria',  'Castillo', '8181000010');

INSERT INTO auto (marca, placa) VALUES
('Nissan',     'RTK-123-A'),
('Toyota',     'MNB-456-B'),
('Chevrolet',  'LPQ-789-C'),
('Volkswagen', 'XZY-321-D'),
('Ford',       'HGF-654-E'),
('Honda',      'QWE-987-F'),
('Mazda',      'ASD-147-G'),
('Kia',        'ZXC-258-H'),
('Hyundai',    'POI-369-J'),
('Renault',    'LKJ-159-K');

INSERT INTO servicio (id_auto, id_cliente, id_empleado, id_estatus, detalle, kilometraje, fecha_ingreso, fecha_salida) VALUES
(1, 1,  3, 1, 'Cambio de aceite y filtros',          45200,  CURRENT_DATE,      NULL),
(2, 2,  4, 2, 'Ruido en frenos delanteros',          78350,  CURRENT_DATE,      NULL),
(3, 3,  3, 3, 'Cambio de banda de distribución',    112400,  CURRENT_DATE,      NULL),
(4, 4,  5, 4, 'Alineación y balanceo',               33100,  CURRENT_DATE,      CURRENT_DATE),
(5, 5,  4, 3, 'Reparación de aire acondicionado',    67900,  CURRENT_DATE - 1,  NULL),
(6, 6,  5, 4, 'Cambio de batería',                   90500,  CURRENT_DATE - 3,  CURRENT_DATE - 1),
(7, 7,  6, 4, 'Revisión de suspensión',              58800,  CURRENT_DATE - 7,  CURRENT_DATE - 4),
(8, 8,  3, 4, 'Afinación mayor',                    101200,  CURRENT_DATE - 12, CURRENT_DATE - 9),
(9, 9,  6, 4, 'Cambio de clutch',                    87650,  CURRENT_DATE - 20, CURRENT_DATE - 15),
(10,10, 7, 1, 'Diagnóstico de falla de motor',       24300,  CURRENT_DATE,      NULL);
