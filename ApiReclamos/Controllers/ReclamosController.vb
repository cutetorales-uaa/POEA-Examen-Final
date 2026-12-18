Imports Microsoft.AspNetCore.Mvc

<ApiController, Route("api/reclamos")>
Public Class ReclamosController
    Inherits ControllerBase
    Private ReadOnly servicio As ReclamoService

    Public Sub New(service As ReclamoService)
        servicio = service
    End Sub

    <HttpPost>
    Public Function Registrar(<FromBody> dto As ReclamoCreateDTO) As IActionResult
        Dim resultado = servicio.Registrar(dto)
        If resultado Is Nothing Then Return BadRequest(New With {.mensaje = "La categoría no existe o está inactiva."})
        Return CreatedAtAction(NameOf(Obtener), New With {.id = resultado.ReclamoID}, resultado)
    End Function

    <HttpGet>
    Public Function Listar() As IActionResult
        Return Ok(servicio.Listar())
    End Function

    <HttpGet("{id:int}")>
    Public Function Obtener(id As Integer) As IActionResult
        Dim resultado = servicio.Obtener(id)
        If resultado Is Nothing Then Return NotFound(New With {.mensaje = "Reclamo inexistente."})
        Return Ok(resultado)
    End Function

    <HttpPut("{id:int}/estado")>
    Public Function CambiarEstado(id As Integer, <FromBody> dto As EstadoUpdateDTO) As IActionResult
        Try
            Dim resultado = servicio.CambiarEstado(id, dto.EstadoID)
            If resultado Is Nothing Then Return NotFound(New With {.mensaje = "Reclamo inexistente."})
            Return Ok(resultado)
        Catch ex As ArgumentException
            Return BadRequest(New With {.mensaje = ex.Message})
        End Try
    End Function
End Class
