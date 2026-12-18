Imports Microsoft.EntityFrameworkCore

Public Class ReclamoRepository
    Private ReadOnly db As AppDbContext

    Public Sub New(context As AppDbContext)
        db = context
    End Sub

    Public Function CategoriaActiva(id As Integer) As Boolean
        Return db.CategoriasReclamos.Any(Function(c) c.CategoriaID = id AndAlso c.Estado)
    End Function

    Public Function Pendiente() As Estado
        Return db.EstadosReclamos.FirstOrDefault(Function(e) e.Descripcion = "Pendiente")
    End Function

    Public Function ExisteEstado(id As Integer) As Boolean
        Return db.EstadosReclamos.Any(Function(e) e.EstadoID = id)
    End Function

    Public Sub Insertar(item As Reclamo)
        db.Reclamos.Add(item)
        db.SaveChanges()
    End Sub

    Public Function ActualizarEstado(id As Integer, estadoID As Integer) As Boolean
        Dim item = db.Reclamos.Find(id)
        If item Is Nothing Then Return False
        item.EstadoID = estadoID
        db.SaveChanges()
        Return True
    End Function

    ' EF genera los JOIN al proyectar las dos propiedades de navegación.
    Public Function Consulta() As IQueryable(Of ReclamoResponseDTO)
        Return db.Reclamos.AsNoTracking().Select(
            Function(r) New ReclamoResponseDTO With {
                .ReclamoID = r.ReclamoID, .NumeroReclamo = r.NumeroReclamo,
                .NombreSolicitante = r.NombreSolicitante, .Documento = r.Documento,
                .Asunto = r.Asunto, .CategoriaID = r.CategoriaID,
                .NombreCategoria = r.Categoria.Nombre, .Descripcion = r.Descripcion,
                .EstadoID = r.EstadoID, .NombreEstado = r.Estado.Descripcion,
                .FechaRegistro = r.FechaRegistro
            })
    End Function
End Class
