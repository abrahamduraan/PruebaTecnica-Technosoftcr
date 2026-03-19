Imports Microsoft.AspNetCore.Mvc
Imports Personas.Business
Imports Personas.Business.DTOs

<Route("api/[controller]")>
<ApiController>
Public Class DireccionesController
    Inherits ControllerBase

    Private ReadOnly _service As PersonaService

    Public Sub New(service As PersonaService)
        _service = service
    End Sub

    <HttpGet("{id}")>
    Public Async Function GetDireccionById(id As Integer) As Task(Of IActionResult)
        Dim result = Await _service.GetDireccionById(id)

        If result Is Nothing Then
            Return NotFound(New With {.message = "Dirección no encontrada."})
        End If

        Return Ok(result)
    End Function

    <HttpPut("{id}")>
    Public Async Function UpdateDireccion(id As Integer, <FromBody> request As DireccionUpdateDto) As Task(Of IActionResult)
        If request Is Nothing Then
            Return BadRequest(New With {.message = "Los datos de la dirección son requeridos."})
        End If

        Try
            Dim updated = Await _service.UpdateDireccion(id, request)

            If Not updated Then
                Return NotFound(New With {.message = "Dirección no encontrada."})
            End If

            Return Ok(New With {.message = "Dirección actualizada correctamente."})
        Catch ex As ApplicationException
            Return BadRequest(New With {.message = ex.Message})
        End Try
    End Function

    <HttpDelete("{id}")>
    Public Async Function DeleteDireccion(id As Integer) As Task(Of IActionResult)
        Try
            Dim deleted = Await _service.DeleteDireccion(id)

            If Not deleted Then
                Return NotFound(New With {.message = "Dirección no encontrada."})
            End If

            Return Ok(New With {.message = "Dirección eliminada correctamente."})
        Catch ex As ApplicationException
            Return BadRequest(New With {.message = ex.Message})
        End Try
    End Function

End Class