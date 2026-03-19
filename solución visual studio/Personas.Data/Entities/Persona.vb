Imports System.ComponentModel.DataAnnotations
Imports System.ComponentModel.DataAnnotations.Schema

<Table("Personas")>
Public Class Persona

    <Key>
    Public Property persona_id As Integer

    Public Property identificacion As String
    Public Property nombre As String
    Public Property apellidos As String
    Public Property fecha_nacimiento As Date
    Public Property correo As String
    Public Property telefono As String
    Public Property activo As Boolean
    Public Property eliminado As Boolean
    Public Property fecha_registro As DateTime
    Public Property fecha_eliminacion As DateTime?

    Public Overridable Property Direcciones As ICollection(Of Direccion)

End Class