Imports Personas.Data
Imports Personas.Repository
Imports Personas.Business.DTOs
Imports System.Net.Mail

Public Class PersonaService

    Private ReadOnly _repo As PersonaRepository

    Public Sub New(repo As PersonaRepository)
        _repo = repo
    End Sub

    Public Async Function GetPersonas(search As String, page As Integer, pageSize As Integer) As Task(Of List(Of Persona))
        If page < 1 Then page = 1
        If pageSize < 1 Then pageSize = 10
        If pageSize > 100 Then pageSize = 100

        Return Await _repo.GetPersonas(search, page, pageSize)
    End Function

    Public Async Function GetById(id As Integer) As Task(Of Persona)
        Return Await _repo.GetById(id)
    End Function

    Public Async Function Create(request As PersonaCreateDto) As Task(Of Persona)
        ValidarPersona(request)

        If request.direcciones Is Nothing OrElse request.direcciones.Count = 0 Then
            Throw New ApplicationException("La persona debe tener al menos una dirección.")
        End If

        Dim principales As Integer = request.direcciones.Where(Function(x) x.es_principal = True).Count()
        If principales <> 1 Then
            Throw New ApplicationException("Debe existir una sola dirección principal.")
        End If

        If Await _repo.ExistsIdentificacion(request.identificacion) Then
            Throw New ApplicationException("La identificación ya existe.")
        End If

        Dim persona As New Persona With {
            .identificacion = request.identificacion.Trim(),
            .nombre = request.nombre.Trim(),
            .apellidos = request.apellidos.Trim(),
            .fecha_nacimiento = request.fecha_nacimiento,
            .correo = request.correo.Trim(),
            .telefono = request.telefono.Trim(),
            .activo = True,
            .eliminado = False,
            .fecha_registro = DateTime.Now,
            .fecha_eliminacion = Nothing,
            .Direcciones = request.direcciones.Select(Function(d) New Direccion With {
                .provincia = d.provincia.Trim(),
                .canton = d.canton.Trim(),
                .distrito = d.distrito.Trim(),
                .direccion_exacta = d.direccion_exacta.Trim(),
                .es_principal = d.es_principal
            }).ToList()
        }

        Return Await _repo.Create(persona)
    End Function

    Public Async Function Update(id As Integer, request As PersonaUpdateDto) As Task(Of Boolean)
        ValidarPersonaUpdate(request)

        Dim persona = Await _repo.GetById(id)
        If persona Is Nothing Then Return False

        If Not persona.activo Then
            Throw New ApplicationException("No se puede editar una persona inactiva.")
        End If

        If Await _repo.ExistsIdentificacion(request.identificacion, id) Then
            Throw New ApplicationException("La identificación ya existe.")
        End If

        persona.identificacion = request.identificacion.Trim()
        persona.nombre = request.nombre.Trim()
        persona.apellidos = request.apellidos.Trim()
        persona.fecha_nacimiento = request.fecha_nacimiento
        persona.correo = request.correo.Trim()
        persona.telefono = request.telefono.Trim()

        Return Await _repo.Update(persona)
    End Function

    Public Async Function CambiarEstado(id As Integer, activo As Boolean) As Task(Of Boolean)
        Dim persona = Await _repo.GetById(id)
        If persona Is Nothing Then Return False

        Return Await _repo.CambiarEstado(persona, activo)
    End Function

    Public Async Function DeleteLogical(id As Integer) As Task(Of Boolean)
        Dim persona = Await _repo.GetById(id)
        If persona Is Nothing Then Return False

        Return Await _repo.DeleteLogical(id)
    End Function

    Public Async Function AddDireccion(personaId As Integer, request As DireccionCreateDto) As Task(Of Direccion)
        ValidarDireccion(request)

        Dim persona = Await _repo.GetById(personaId)
        If persona Is Nothing Then Return Nothing

        If Not persona.activo Then
            Throw New ApplicationException("No se pueden agregar direcciones a una persona inactiva.")
        End If

        If request.es_principal Then
            Dim direcciones = Await _repo.GetDireccionesByPersonaId(personaId)
            For Each dir As Direccion In direcciones
                If dir.es_principal Then
                    dir.es_principal = False
                    Await _repo.UpdateDireccion(dir)
                End If
            Next
        End If

        Dim nuevaDireccion As New Direccion With {
            .persona_id = personaId,
            .provincia = request.provincia.Trim(),
            .canton = request.canton.Trim(),
            .distrito = request.distrito.Trim(),
            .direccion_exacta = request.direccion_exacta.Trim(),
            .es_principal = request.es_principal
        }

        Return Await _repo.AddDireccion(nuevaDireccion)
    End Function

    Public Async Function UpdateDireccion(id As Integer, request As DireccionUpdateDto) As Task(Of Boolean)
        ValidarDireccionUpdate(request)

        Dim direccion = Await _repo.GetDireccionById(id)
        If direccion Is Nothing Then Return False

        If request.es_principal Then
            Dim direcciones = Await _repo.GetDireccionesByPersonaId(direccion.persona_id)
            For Each dir As Direccion In direcciones
                If dir.direccion_id <> id AndAlso dir.es_principal Then
                    dir.es_principal = False
                    Await _repo.UpdateDireccion(dir)
                End If
            Next
        End If

        direccion.provincia = request.provincia.Trim()
        direccion.canton = request.canton.Trim()
        direccion.distrito = request.distrito.Trim()
        direccion.direccion_exacta = request.direccion_exacta.Trim()
        direccion.es_principal = request.es_principal

        Return Await _repo.UpdateDireccion(direccion)
    End Function

    Public Async Function DeleteDireccion(id As Integer) As Task(Of Boolean)
        Dim direccion = Await _repo.GetDireccionById(id)
        If direccion Is Nothing Then Return False

        Dim direcciones = Await _repo.GetDireccionesByPersonaId(direccion.persona_id)

        If direcciones.Count = 1 Then
            Throw New ApplicationException("No se puede eliminar la única dirección de la persona.")
        End If

        If direccion.es_principal Then
            Throw New ApplicationException("No se puede eliminar la dirección principal. Debe asignar otra dirección principal primero.")
        End If

        Return Await _repo.DeleteDireccion(direccion)
    End Function

    Public Async Function GetDireccionesByPersona(id As Integer) As Task(Of List(Of Direccion))
        Return Await _repo.GetDireccionesByPersona(id)
    End Function

    Public Async Function GetDireccionById(id As Integer) As Task(Of Direccion)
        Return Await _repo.GetDireccionById(id)
    End Function

    Private Sub ValidarPersona(request As PersonaCreateDto)
        If request Is Nothing Then Throw New ApplicationException("Los datos de la persona son requeridos.")
        If String.IsNullOrWhiteSpace(request.identificacion) Then Throw New ApplicationException("La identificación es requerida.")
        If String.IsNullOrWhiteSpace(request.nombre) Then Throw New ApplicationException("El nombre es requerido.")
        If String.IsNullOrWhiteSpace(request.apellidos) Then Throw New ApplicationException("Los apellidos son requeridos.")
        If String.IsNullOrWhiteSpace(request.correo) Then Throw New ApplicationException("El correo es requerido.")

        Try
            Dim mail As New MailAddress(request.correo)
        Catch ex As Exception
            Throw New ApplicationException("El correo no tiene un formato válido.")
        End Try

        If String.IsNullOrWhiteSpace(request.telefono) Then Throw New ApplicationException("El teléfono es requerido.")
    End Sub

    Private Sub ValidarPersonaUpdate(request As PersonaUpdateDto)
        If request Is Nothing Then Throw New ApplicationException("Los datos de la persona son requeridos.")
        If String.IsNullOrWhiteSpace(request.identificacion) Then Throw New ApplicationException("La identificación es requerida.")
        If String.IsNullOrWhiteSpace(request.nombre) Then Throw New ApplicationException("El nombre es requerido.")
        If String.IsNullOrWhiteSpace(request.apellidos) Then Throw New ApplicationException("Los apellidos son requeridos.")
        If String.IsNullOrWhiteSpace(request.correo) Then Throw New ApplicationException("El correo es requerido.")

        Try
            Dim mail As New MailAddress(request.correo)
        Catch ex As Exception
            Throw New ApplicationException("El correo no tiene un formato válido.")
        End Try

        If String.IsNullOrWhiteSpace(request.telefono) Then Throw New ApplicationException("El teléfono es requerido.")
    End Sub

    Private Sub ValidarDireccion(request As DireccionCreateDto)
        If request Is Nothing Then Throw New ApplicationException("Los datos de la dirección son requeridos.")
        If String.IsNullOrWhiteSpace(request.provincia) Then Throw New ApplicationException("La provincia es requerida.")
        If String.IsNullOrWhiteSpace(request.canton) Then Throw New ApplicationException("El cantón es requerido.")
        If String.IsNullOrWhiteSpace(request.distrito) Then Throw New ApplicationException("El distrito es requerido.")
        If String.IsNullOrWhiteSpace(request.direccion_exacta) Then Throw New ApplicationException("La dirección exacta es requerida.")
    End Sub

    Private Sub ValidarDireccionUpdate(request As DireccionUpdateDto)
        If request Is Nothing Then Throw New ApplicationException("Los datos de la dirección son requeridos.")
        If String.IsNullOrWhiteSpace(request.provincia) Then Throw New ApplicationException("La provincia es requerida.")
        If String.IsNullOrWhiteSpace(request.canton) Then Throw New ApplicationException("El cantón es requerido.")
        If String.IsNullOrWhiteSpace(request.distrito) Then Throw New ApplicationException("El distrito es requerido.")
        If String.IsNullOrWhiteSpace(request.direccion_exacta) Then Throw New ApplicationException("La dirección exacta es requerida.")
    End Sub

End Class