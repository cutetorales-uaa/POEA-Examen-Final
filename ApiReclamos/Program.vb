Imports Microsoft.AspNetCore.Builder
Imports Microsoft.EntityFrameworkCore
Imports Microsoft.Extensions.DependencyInjection
Imports Microsoft.Extensions.Configuration
Imports Microsoft.Extensions.Hosting
Imports System.Text.Json.Serialization

Module Program
    Sub Main(args As String())
        Dim builder = WebApplication.CreateBuilder(args)
        builder.Services.AddControllers().AddJsonOptions(
            Sub(o) o.JsonSerializerOptions.UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow)
        builder.Services.AddProblemDetails()
        builder.Services.AddEndpointsApiExplorer()
        builder.Services.AddSwaggerGen()
        builder.Services.AddDbContext(Of AppDbContext)(
            Sub(o) o.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")))
        builder.Services.AddScoped(Of ReclamoRepository)()
        builder.Services.AddScoped(Of ReclamoService)()

        Dim app = builder.Build()
        app.UseExceptionHandler()
        If app.Environment.IsDevelopment() Then
            app.UseSwagger()
            app.UseSwaggerUI()
        End If
        app.MapControllers()
        app.Run()
    End Sub
End Module
