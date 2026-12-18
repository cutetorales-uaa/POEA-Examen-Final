Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel.DataAnnotations.Schema

Public Class Categoria
    Public Property CategoriaID As Integer
    <Required, MaxLength(100)>
    Public Property Nombre As String
    <Required, MaxLength(100)>
    Public Property Descripcion As String
    Public Property Estado As Boolean
End Class

Public Class Estado
    Public Property EstadoID As Integer
    <Required, MaxLength(100)>
    Public Property Descripcion As String
End Class

Public Class Reclamo
    Public Property ReclamoID As Integer
    <Required, MaxLength(30)>
    Public Property NumeroReclamo As String
    <Required, MaxLength(150)>
    Public Property NombreSolicitante As String
    <Required, MaxLength(30)>
    Public Property Documento As String
    <Required, MaxLength(150)>
    Public Property Asunto As String
    Public Property CategoriaID As Integer
    Public Property Categoria As Categoria
    <Required>
    Public Property Descripcion As String
    Public Property EstadoID As Integer
    Public Property Estado As Estado
    <Column(TypeName:="datetime")>
    Public Property FechaRegistro As DateTime
End Class
