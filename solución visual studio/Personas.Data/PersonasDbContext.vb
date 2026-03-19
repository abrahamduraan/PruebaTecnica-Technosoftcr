Imports Microsoft.EntityFrameworkCore

Public Class PersonasDbContext
    Inherits DbContext

    Public Sub New(options As DbContextOptions(Of PersonasDbContext))
        MyBase.New(options)
    End Sub

    Public Property Personas As DbSet(Of Persona)
    Public Property Direcciones As DbSet(Of Direccion)

    Protected Overrides Sub OnModelCreating(modelBuilder As ModelBuilder)
        MyBase.OnModelCreating(modelBuilder)

        modelBuilder.Entity(Of Persona)() _
            .HasKey(Function(p) p.persona_id)

        modelBuilder.Entity(Of Direccion)() _
            .HasKey(Function(d) d.direccion_id)

        modelBuilder.Entity(Of Persona)() _
            .HasIndex(Function(p) p.identificacion) _
            .IsUnique()

        modelBuilder.Entity(Of Persona)() _
            .Property(Function(p) p.activo) _
            .HasDefaultValue(True)

        modelBuilder.Entity(Of Persona)() _
            .Property(Function(p) p.eliminado) _
            .HasDefaultValue(False)

        modelBuilder.Entity(Of Persona)() _
            .Property(Function(p) p.fecha_registro) _
            .HasDefaultValueSql("GETDATE()")

        modelBuilder.Entity(Of Persona)() _
            .Property(Function(p) p.fecha_eliminacion) _
            .IsRequired(False)

        modelBuilder.Entity(Of Persona)() _
            .HasMany(Function(p) p.Direcciones) _
            .WithOne(Function(d) d.Persona) _
            .HasForeignKey(Function(d) d.persona_id) _
            .OnDelete(DeleteBehavior.NoAction)

        modelBuilder.Entity(Of Direccion)() _
            .HasIndex(Function(d) d.persona_id)

    End Sub

End Class