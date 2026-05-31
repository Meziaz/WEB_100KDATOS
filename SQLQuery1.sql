USE InvoiceSystem;

INSERT INTO Customers (Name, LastName, Email, Phone, Address, CreatedAt) VALUES
('Pedro', 'Ramírez', 'pedro.ramirez@email.com', '0981234567', 'Av. Norte 100', GETDATE()),
('Sofía', 'Castro', 'sofia.castro@email.com', '0972345678', 'Calle Sur 200', GETDATE()),
('Diego', 'Herrera', 'diego.herrera@email.com', '0963456789', 'Av. Este 300', GETDATE()),
('Valeria', 'Moreno', 'valeria.moreno@email.com', '0954567890', 'Calle Oeste 400', GETDATE()),
('Andrés', 'Jiménez', 'andres.jimenez@email.com', '0945678901', 'Av. Central 500', GETDATE()),
('Camila', 'Vargas', 'camila.vargas@email.com', '0936789012', 'Calle Nueva 600', GETDATE()),
('Ricardo', 'Flores', 'ricardo.flores@email.com', '0927890123', 'Av. Vieja 700', GETDATE()),
('Isabella', 'Mendoza', 'isabella.mendoza@email.com', '0918901234', 'Calle Larga 800', GETDATE()),
('Fernando', 'Ortega', 'fernando.ortega@email.com', '0909012345', 'Av. Corta 900', GETDATE()),
('Gabriela', 'Ramos', 'gabriela.ramos@email.com', '0991023456', 'Calle Alta 1000', GETDATE()),
('Sebastián', 'Cruz', 'sebastian.cruz@email.com', '0982134567', 'Av. Baja 1100', GETDATE()),
('Valentina', 'Reyes', 'valentina.reyes@email.com', '0973245678', 'Calle Media 1200', GETDATE()),
('Mateo', 'Guzmán', 'mateo.guzman@email.com', '0964356789', 'Av. Grande 1300', GETDATE()),
('Daniela', 'Salazar', 'daniela.salazar@email.com', '0955467890', 'Calle Pequeña 1400', GETDATE()),
('Alejandro', 'Vega', 'alejandro.vega@email.com', '0946578901', 'Av. Larga 1500', GETDATE()),
('Natalia', 'Paredes', 'natalia.paredes@email.com', '0937689012', 'Calle Corta 1600', GETDATE()),
('Emilio', 'Cabrera', 'emilio.cabrera@email.com', '0928790123', 'Av. Nueva 1700', GETDATE()),
('Lucía', 'Aguilar', 'lucia.aguilar@email.com', '0919801234', 'Calle Vieja 1800', GETDATE()),
('Pablo', 'Romero', 'pablo.romero@email.com', '0900912345', 'Av. Alta 1900', GETDATE()),
('Carolina', 'Peña', 'carolina.pena@email.com', '0991023457', 'Calle Baja 2000', GETDATE());




USE InvoiceSystem;

INSERT INTO Products (Code, Name, Price, Stock, CreatedAt) VALUES
('P009', 'Tablet Samsung', 450.00, 25, GETDATE()),
('P010', 'iPhone 14', 999.00, 10, GETDATE()),
('P011', 'Audífonos Sony', 120.00, 40, GETDATE()),
('P012', 'Cámara Canon', 750.00, 8, GETDATE()),
('P013', 'Proyector Epson', 580.00, 5, GETDATE()),
('P014', 'Router TP-Link', 65.00, 30, GETDATE()),
('P015', 'Switch 24 puertos', 180.00, 12, GETDATE()),
('P016', 'UPS APC 1000VA', 220.00, 15, GETDATE()),
('P017', 'Monitor LG 27', 380.00, 10, GETDATE()),
('P018', 'Webcam Logitech', 95.00, 35, GETDATE()),
('P019', 'SSD 500GB', 110.00, 50, GETDATE()),
('P020', 'Memoria RAM 16GB', 75.00, 45, GETDATE()),
('P021', 'Tarjeta Gráfica RTX', 850.00, 6, GETDATE()),
('P022', 'Fuente Poder 600W', 90.00, 20, GETDATE()),
('P023', 'Gabinete ATX', 70.00, 18, GETDATE()),
('P024', 'Placa Base ASUS', 320.00, 9, GETDATE()),
('P025', 'Procesador Intel i7', 480.00, 7, GETDATE()),
('P026', 'Enfriador CPU', 55.00, 25, GETDATE()),
('P027', 'Hub USB 7 puertos', 35.00, 60, GETDATE()),
('P028', 'Cable HDMI 5m', 15.00, 100, GETDATE());

select * from Products;


USE InvoiceSystem;

INSERT INTO Products (Code, Name, Price, Stock, CreatedAt) VALUES
('P009', 'Tablet Samsung', 450.00, 25, GETDATE()),
('P010', 'iPhone 14', 999.00, 10, GETDATE()),
('P011', 'Audífonos Sony', 120.00, 40, GETDATE()),
('P012', 'Cámara Canon', 750.00, 8, GETDATE()),
('P013', 'Proyector Epson', 580.00, 5, GETDATE()),
('P014', 'Router TP-Link', 65.00, 30, GETDATE()),
('P015', 'Switch 24 puertos', 180.00, 12, GETDATE()),
('P016', 'UPS APC 1000VA', 220.00, 15, GETDATE()),
('P017', 'Monitor LG 27', 380.00, 10, GETDATE()),
('P018', 'Webcam Logitech', 95.00, 35, GETDATE()),
('P019', 'SSD 500GB', 110.00, 50, GETDATE()),
('P020', 'Memoria RAM 16GB', 75.00, 45, GETDATE()),
('P022', 'Tarjeta Gráfica RTX', 850.00, 6, GETDATE()),
('P023', 'Fuente Poder 600W', 90.00, 20, GETDATE()),
('P024', 'Gabinete ATX', 70.00, 18, GETDATE()),
('P025', 'Placa Base ASUS', 320.00, 9, GETDATE()),
('P026', 'Procesador Intel i7', 480.00, 7, GETDATE()),
('P027', 'Enfriador CPU', 55.00, 25, GETDATE()),
('P028', 'Hub USB 7 puertos', 35.00, 60, GETDATE()),
('P029', 'Cable HDMI 5m', 15.00, 100, GETDATE());


select * from Products;
select * from Customers;
select * from Invoices;
select * from InvoiceDetails;