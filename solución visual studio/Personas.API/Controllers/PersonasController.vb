Imports Microsoft.AspNetCore.Mvc
Imports Personas.Business
Imports Personas.Business.DTOs

<Route("api/[controller]")>
<ApiController>
Public Class PersonasController
    Inherits ControllerBase

    Private ReadOnly _service As PersonaService

    Public Sub New(service As PersonaService)
        _service = service
    End Sub

    <HttpGet>
    Public Async Function GetPersonas(Optional search As String = "", Optional page As Integer = 1, Optional pageSize As Integer = 10) As Task(Of IActionResult)
        Dim result = Await _service.GetPersonas(search, page, pageSize)
        Return Ok(result)
    End Function

    <HttpGet("{id}")>
    Public Async Function GetById(id As Integer) As Task(Of IActionResult)
        Dim result = Await _service.GetById(id)

        If result Is Nothing Then
            Return NotFound(New With {.message = "Persona no encontrada."})
        End If

        Return Ok(result)
    End Function

    <HttpPost>
    Public Async Function Create(<FromBody> request As PersonaCreateDto) As Task(Of IActionResult)
        If request Is Nothing Then
            Return BadRequest(New With {.message = "Los datos de la persona son requeridos."})
        End If

        Try
            Dim result = Await _service.Create(request)
            Return CreatedAtAction(NameOf(GetById), New With {.id = result.persona_id}, result)
        Catch ex As ApplicationException
            Return BadRequest(New With {.message = ex.Message})
        End Try
    End Function

    <HttpPut("{id}")>
    Public Async Function Update(id As Integer, <FromBody> request As PersonaUpdateDto) As Task(Of IActionResult)
        If request Is Nothing Then
            Return BadRequest(New With {.message = "Los datos de la persona son requeridos."})
        End If

        Try
            Dim updated = Await _service.Update(id, request)

            If Not updated Then
                Return NotFound(New With {.message = "Persona no encontrada."})
            End If

            Return Ok(New With {.message = "Persona actualizada correctamente."})
        Catch ex As ApplicationException
            Return BadRequest(New With {.message = ex.Message})
        End Try
    End Function

    <HttpPatch("{id}/estado")>
    Public Async Function CambiarEstado(id As Integer, <FromBody> request As CambiarEstadoDto) As Task(Of IActionResult)
        If request Is Nothing Then
            Return BadRequest(New With {.message = "Los datos son requeridos."})
        End If

        Try
            Dim updated = Await _service.CambiarEstado(id, request.activo)

            If Not updated Then
                Return NotFound(New With {.message = "Persona no encontrada."})
            End If

            Return Ok(New With {.message = "Estado actualizado correctamente."})
        Catch ex As ApplicationException
            Return BadRequest(New With {.message = ex.Message})
        End Try
    End Function

    <HttpDelete("{id}")>
    Public Async Function DeletePersona(id As Integer) As Task(Of IActionResult)
        Try
            Dim deleted = Await _service.DeleteLogical(id)

            If Not deleted Then
                Return NotFound(New With {.message = "Persona no encontrada."})
            End If

            Return Ok(New With {.message = "Persona eliminada lógicamente correctamente."})
        Catch ex As ApplicationException
            Return BadRequest(New With {.message = ex.Message})
        End Try
    End Function

    <HttpPost("{id}/direcciones")>
    Public Async Function AddDireccion(id As Integer, <FromBody> request As DireccionCreateDto) As Task(Of IActionResult)
        If request Is Nothing Then
            Return BadRequest(New With {.message = "Los datos de la dirección son requeridos."})
        End If

        Try
            Dim result = Await _service.AddDireccion(id, request)

            If result Is Nothing Then
                Return NotFound(New With {.message = "Persona no encontrada."})
            End If

            Return Ok(result)
        Catch ex As ApplicationException
            Return BadRequest(New With {.message = ex.Message})
        End Try
    End Function

    <HttpGet("{id}/direcciones")>
    Public Async Function GetDirecciones(id As Integer) As Task(Of IActionResult)
        Dim result = Await _service.GetDireccionesByPersona(id)
        Return Ok(result)
    End Function

End Class