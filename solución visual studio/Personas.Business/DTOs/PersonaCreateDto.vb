Namespace DTOs
    Public Class PersonaCreateDto
        Public Property identificacion As String
        Public Property nombre As String
        Public Property apellidos As String
        Public Property fecha_nacimiento As Date
        Public Property correo As String
        Public Property telefono As String
        Public Property direcciones As List(Of DireccionCreateDto)
    End Class
End Namespace