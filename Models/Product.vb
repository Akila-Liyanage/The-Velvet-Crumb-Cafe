Option Strict On
Option Explicit On
Option Infer On

Public Class Product
    Public Property Id As Integer
    Public Property Name As String = String.Empty
    Public Property Category As String = String.Empty
    Public Property Description As String = String.Empty
    Public Property Price As Decimal
    Public Property Ingredients As String = String.Empty
    Public Property ImageFile As String = String.Empty
End Class
