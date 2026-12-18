Public Class ReclamoService
    Private ReadOnly repo As ReclamoRepository

    Public Sub New(repository As ReclamoRepository)
        repo = repository
    End Sub

    Public Function Listar() As List(Of ReclamoResponseDTO)
        Return repo.Consulta().OrderByDescending(Function(r) r.ReclamoID).ToList()
    End Function

    Public Function Obtener(id As Integer) As ReclamoResponseDTO
        Return repo.Consulta().FirstOrDefault(Function(r) r.ReclamoID = id)
    End Function

    Public Function Registrar(dto As ReclamoCreateDTO) As ReclamoResponseDTO
        If Not repo.CategoriaActiva(dto.CategoriaID) Then Return Nothing
        Dim inicial = repo.Pendiente()
        If inicial Is Nothing Then Throw New InvalidOperationException("Falta el estado Pendiente en la base.")
        Dim item As New Reclamo With {
            .NumeroReclamo = "REC-" & Guid.NewGuid().ToString("N").Substring(0, 24).ToUpperInvariant(),
            .NombreSolicitante = dto.NombreSolicitante.Trim(),
            .Documento = dto.Documento.Trim(),
            .Asunto = dto.Asunto.Trim(),
            .CategoriaID = dto.CategoriaID,
            .Descripcion = dto.Descripcion.Trim(),
            .EstadoID = inicial.EstadoID,
            .FechaRegistro = DateTime.Now
        }
        repo.Insertar(item)
        Return Obtener(item.ReclamoID)
    End Function

    Public Function CambiarEstado(id As Integer, estadoID As Integer) As ReclamoResponseDTO
        If Not repo.ExisteEstado(estadoID) Then Throw New ArgumentException("El estado no existe.")
        If Not repo.ActualizarEstado(id, estadoID) Then Return Nothing
        Return Obtener(id)
    End Function
End Class
