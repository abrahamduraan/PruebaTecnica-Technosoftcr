Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel.DataAnnotations.Schema
Imports System.Text.Json.Serialization

<Table("Direcciones")>
Public Class Direccion

    <Key>
    Public Property direccion_id As Integer

    Public Property persona_id As Integer
    Public Property provincia As String
    Public Property canton As String
    Public Property distrito As String
    Public Property direccion_exacta As String
    Public Property es_principal As Boolean

    <ForeignKey("persona_id")>
    <JsonIgnore>
    Public Overridable Property Persona As Persona

End Class