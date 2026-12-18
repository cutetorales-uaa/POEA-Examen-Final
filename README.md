# POEA • Gestión de reclamos

Universidad Autónoma de Asunción · Programación Orientada por Eventos Avanzada  
Visual Basic · ASP.NET Core Web API · .NET 10 · Entity Framework Core · SQL Server

## Puesta en marcha en Windows

1. Instalá el SDK de .NET 10 y SQL Server Express LocalDB. En Visual Studio usá una versión compatible con .NET 10 y la carga de trabajo de ASP.NET.
2. En SQL Server Management Studio o el Explorador de objetos de SQL Server de Visual Studio, conectate a `(localdb)\MSSQLLocalDB` con autenticación de Windows.
3. Abrí **Reclamos.sql** y ejecutá el archivo completo. Crea ReclamosPOEA, sus tres tablas y los datos iniciales. Si una tabla ya existe se conserva sin modificaciones. Para usar otra instancia, ajustá DefaultConnection en ApiReclamos/appsettings.json. En JSON cada barra invertida se escribe dos veces.
4. Abrí **Reclamos.slnx**, seleccioná el perfil ApiReclamos y presioná F5. Desde PowerShell también podés ejecutar `dotnet run --project ApiReclamos` en esta carpeta.
5. Abrí http://localhost:5080/swagger en desarrollo. Importá **Reclamos.postman_collection.json** en Postman, elegí Run collection y ejecutá las 20 solicitudes en orden. Si cambia el puerto, editá baseUrl en la colección. Cada ejecución crea un reclamo y lo deja en proceso.

## Recorrido de prueba

| Método | Ruta | Qué comprobar |
| --- | --- | --- |
| GET | /api/categorias | Solo aparecen las tres activas en una instalación nueva |
| GET | /api/categorias/1 | Devuelve Servicio |
| GET | /api/estados | Incluye Pendiente, En proceso, Resuelto y Cerrado |
| GET | /api/estados/1 | Devuelve Pendiente |
| POST | /api/reclamos | 201, cabecera Location y detalle generado |
| GET | /api/reclamos | Los registros incluyen los nombres de categoría y estado |
| GET | /api/reclamos/{id} | Devuelve el detalle o 404 |
| PUT | /api/reclamos/{id}/estado | Con {"estadoID":2} pasa a En proceso |

El PUT cubre la actualización mencionada en el caso general. Los siete primeros métodos corresponden al listado numerado del examen. La consulta individual de categoría permite ver una inactiva. Solo se puede registrar un reclamo con categoría activa.

### Ejemplo de alta

```json
{
  "nombreSolicitante": "Juan Pérez",
  "documento": "4567890",
  "asunto": "Problema con el servicio",
  "categoriaID": 1,
  "descripcion": "No puedo acceder al servicio solicitado."
}
```

Copiá el reclamoID devuelto para las consultas individuales. Postman lo guarda en la variable id. Probá cambiar categoriaID a 4 o agregar estadoID al alta. Ambos casos deben devolver 400. Para verificar el cambio de estado consultá el mismo ID después del PUT.

## Cómo explicar el código

- **Controllers** recibe HTTP. ApiController valida las anotaciones del DTO y devuelve 400 ante datos inválidos. Program.vb rechaza propiedades JSON ajenas al contrato.
- **DTOs** separa los cinco campos que puede enviar el solicitante de los once campos de respuesta.
- **Servicios** comprueba la categoría, busca Pendiente por descripción y asigna la hora local del servidor. El número usa REC- y 24 caracteres hexadecimales de un GUID. SQL Server garantiza su unicidad.
- **Repositories** guarda el reclamo con SaveChanges. EF completa el ID generado por SQL Server. Consulta usa Select sobre las propiedades de navegación para obtener los nombres mediante JOIN. El filtro por ID se aplica antes de ejecutar la consulta.
- **Data y Models** definen las entidades y las relaciones. Muchos reclamos pueden compartir categoría o estado. Las claves foráneas impiden referencias inexistentes.

## Entrega en GitHub

Desde la carpeta que contiene esta solución, usá Git > Crear repositorio en Visual Studio. Elegí GitHub y un repositorio nuevo, por ejemplo POEA-Examen-Final. Revisá que estén incluidos el proyecto, el script, la colección y esta guía. Excluí bin, obj, .vs y credenciales. Verificá el acceso del docente antes de compartir el enlace. No hace falta modificar el repositorio del parcial.
