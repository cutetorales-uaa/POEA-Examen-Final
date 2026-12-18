Imports System.ComponentModel.DataAnnotations

Public Class ReclamoCreateDTO
    <Required, StringLength(150)>
    Public Property NombreSolicitante As String
    <Required, StringLength(30)>
    Public Property Documento As String
    <Required, StringLength(150)>
    Public Property Asunto As String
    <Range(1, Integer.MaxValue)>
    Public Property CategoriaID As Integer
    <Required>
    Public Property Descripcion As String
End Class

Public Class EstadoUpdateDTO
    <Range(1, Integer.MaxValue)>
    Public Property EstadoID As Integer
End Class

Public Class ReclamoResponseDTO
    Public Property ReclamoID As Integer
    Public Property NumeroReclamo As String
    Public Property NombreSolicitante As String
    Public Property Documento As String
    Public Property Asunto As String
    Public Property CategoriaID As Integer
    Public Property NombreCategoria As String
    Public Property Descripcion As String
    Public Property EstadoID As Integer
    Public Property NombreEstado As String
    Public Property FechaRegistro As DateTime
End Class
