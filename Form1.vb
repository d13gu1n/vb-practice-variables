Public Class Form1
    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        'Esto es un comentario

        'Declaración de variables y constantes
        Dim edad As Integer = 25
        Dim edad2 As Integer = 25
        Dim sumaEdades As Integer = edad + edad2
        Dim nombre As String = "Antonio"
        Dim fecha As Date = "31/01/1980"
        Dim adulto As Boolean = True

        'MsgBox(nombre + ", " + Convert.ToString(edad))
        MsgBox(sumaEdades)
    End Sub
End Class
