Imports Microsoft.AspNetCore.Builder
Imports Microsoft.Extensions.DependencyInjection
Imports Microsoft.Extensions.Hosting
Imports Microsoft.EntityFrameworkCore
Imports Personas.Data
Imports Personas.Repository
Imports Personas.Business

Public Module Program
    Public Sub Main(args As String())
        Dim builder = WebApplication.CreateBuilder(args)

        builder.Services.AddDbContext(Of PersonasDbContext)(
            Sub(options As DbContextOptionsBuilder)
                options.UseSqlServer(builder.Configuration("ConnectionStrings:DefaultConnection"))
            End Sub)

        builder.Services.AddScoped(Of PersonaRepository)()
        builder.Services.AddScoped(Of PersonaService)()

        builder.Services.AddControllers()
        builder.Services.AddEndpointsApiExplorer()
        builder.Services.AddSwaggerGen()

        builder.Services.AddCors(
            Sub(options)
                options.AddPolicy("AllowAll",
                    Sub(policy)
                        policy.AllowAnyOrigin().
                               AllowAnyMethod().
                               AllowAnyHeader()
                    End Sub)
            End Sub)

        Dim app = builder.Build()

        app.UseSwagger()
        app.UseSwaggerUI()

        app.UseCors("AllowAll")
        app.UseAuthorization()

        app.MapControllers()

        app.Run()
    End Sub
End Module