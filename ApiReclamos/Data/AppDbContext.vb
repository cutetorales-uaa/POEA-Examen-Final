Imports Microsoft.EntityFrameworkCore

Public Class AppDbContext
    Inherits DbContext

    Public Sub New(options As DbContextOptions(Of AppDbContext))
        MyBase.New(options)
    End Sub

    Public Property CategoriasReclamos As DbSet(Of Categoria)
    Public Property EstadosReclamos As DbSet(Of Estado)
    Public Property Reclamos As DbSet(Of Reclamo)

    Protected Overrides Sub OnModelCreating(modelBuilder As ModelBuilder)
        Dim entidad = modelBuilder.Entity(Of Reclamo)()
        entidad.HasAlternateKey(Function(r) r.NumeroReclamo)
        entidad.HasOne(Function(r) r.Categoria).WithMany().HasForeignKey(Function(r) r.CategoriaID).OnDelete(DeleteBehavior.Restrict)
        entidad.HasOne(Function(r) r.Estado).WithMany().HasForeignKey(Function(r) r.EstadoID).OnDelete(DeleteBehavior.Restrict)
    End Sub
End Class
