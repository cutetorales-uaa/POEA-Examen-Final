Imports Microsoft.AspNetCore.Mvc
Imports Microsoft.EntityFrameworkCore

<ApiController, Route("api/estados")>
Public Class EstadosController
    Inherits ControllerBase
    Private ReadOnly db As AppDbContext

    Public Sub New(context As AppDbContext)
        db = context
    End Sub

    <HttpGet>
    Public Function Listar() As IActionResult
        Return Ok(db.EstadosReclamos.AsNoTracking().OrderBy(Function(x) x.EstadoID).ToList())
    End Function

    <HttpGet("{id:int}")>
    Public Function Obtener(id As Integer) As IActionResult
        Dim item = db.EstadosReclamos.Find(id)
        If item Is Nothing Then Return NotFound(New With {.mensaje = "Registro inexistente."})
        Return Ok(item)
    End Function
End Class
