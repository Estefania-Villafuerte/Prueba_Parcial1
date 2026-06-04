USE LibreriaDB;

SELECT 
    l.titulo,
    l.genero,
    a.nombre AS autor,
    i.cantidad,
    i.precio
FROM Libros l
INNER JOIN Autores a 
ON l.id_autor = a.id_autor
INNER JOIN Inventario i 
ON l.id_libro = i.id_libro;

DELETE FROM Inventario
WHERE id_libro = 2;

DELETE FROM Libros
WHERE id_libro = 2;