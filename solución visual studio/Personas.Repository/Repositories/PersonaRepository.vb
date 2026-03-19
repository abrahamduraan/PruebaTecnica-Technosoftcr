Imports Personas.Data
Imports Microsoft.EntityFrameworkCore

Public Class PersonaRepository

    Private ReadOnly _context As PersonasDbContext

    Public Sub New(context As PersonasDbContext)
        _context = context
    End Sub

    Public Async Function GetPersonas(search As String, page As Integer, pageSize As Integer) As Task(Of List(Of Persona))
        Dim query = _context.Personas _
            .Include(Function(p) p.Direcciones) _
            .Where(Function(p) p.eliminado = False) _
            .AsQueryable()

        If Not String.IsNullOrWhiteSpace(search) Then
            query = query.Where(Function(p) p.identificacion.Contains(search) OrElse
                                            p.nombre.Contains(search) OrElse
                                            p.apellidos.Contains(search))
        End If

        query = query.OrderBy(Function(p) p.persona_id) _
                     .Skip((page - 1) * pageSize) _
                     .Take(pageSize)

        Return Await query.ToListAsync()
    End Function

    Public Async Function GetById(id As Integer) As Task(Of Persona)
        Return Await _context.Personas _
            .Include(Function(p) p.Direcciones) _
            .FirstOrDefaultAsync(Function(p) p.persona_id = id AndAlso p.eliminado = False)
    End Function

    Public Async Function ExistsIdentificacion(identificacion As String, Optional excludeId As Integer = 0) As Task(Of Boolean)
        Return Await _context.Personas.AnyAsync(Function(p) p.identificacion = identificacion AndAlso
                                                            p.persona_id <> excludeId AndAlso
                                                            p.eliminado = False)
    End Function

    Public Async Function Create(persona As Persona) As Task(Of Persona)
        persona.eliminado = False
        persona.fecha_eliminacion = Nothing

        _context.Personas.Add(persona)
        Await _context.SaveChangesAsync()
        Return persona
    End Function

    Public Async Function Update(persona As Persona) As Task(Of Boolean)
        Dim existing = Await _context.Personas _
            .FirstOrDefaultAsync(Function(p) p.persona_id = persona.persona_id AndAlso p.eliminado = False)

        If existing Is Nothing Then
            Return False
        End If

        existing.identificacion = persona.identificacion
        existing.nombre = persona.nombre
        existing.apellidos = persona.apellidos
        existing.fecha_nacimiento = persona.fecha_nacimiento
        existing.correo = persona.correo
        existing.telefono = persona.telefono
        existing.activo = persona.activo

        Await _context.SaveChangesAsync()
        Return True
    End Function

    Public Async Function CambiarEstado(persona As Persona, activo As Boolean) As Task(Of Boolean)
        If persona Is Nothing OrElse persona.eliminado = True Then
            Return False
        End If

        persona.activo = activo
        Await _context.SaveChangesAsync()
        Return True
    End Function

    Public Async Function DeleteLogical(id As Integer) As Task(Of Boolean)
        Dim persona = Await _context.Personas _
            .FirstOrDefaultAsync(Function(p) p.persona_id = id AndAlso p.eliminado = False)

        If persona Is Nothing Then
            Return False
        End If

        persona.eliminado = True
        persona.fecha_eliminacion = DateTime.Now

        Await _context.SaveChangesAsync()
        Return True
    End Function

    Public Async Function AddDireccion(direccion As Direccion) As Task(Of Direccion)
        _context.Direcciones.Add(direccion)
        Await _context.SaveChangesAsync()
        Return direccion
    End Function

    Public Async Function GetDireccionById(id As Integer) As Task(Of Direccion)
        Return Await _context.Direcciones.FirstOrDefaultAsync(Function(d) d.direccion_id = id)
    End Function

    Public Async Function GetDireccionesByPersonaId(personaId As Integer) As Task(Of List(Of Direccion))
        Return Await _context.Direcciones _
            .Where(Function(d) d.persona_id = personaId) _
            .ToListAsync()
    End Function

    Public Async Function UpdateDireccion(direccion As Direccion) As Task(Of Boolean)
        _context.Direcciones.Update(direccion)
        Await _context.SaveChangesAsync()
        Return True
    End Function

    Public Async Function DeleteDireccion(direccion As Direccion) As Task(Of Boolean)
        _context.Direcciones.Remove(direccion)
        Await _context.SaveChangesAsync()
        Return True
    End Function

    Public Async Function GetDireccionesByPersona(id As Integer) As Task(Of List(Of Direccion))
        Return Await _context.Direcciones _
            .Where(Function(d) d.persona_id = id) _
            .ToListAsync()
    End Function

End Class