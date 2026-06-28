Option Strict On
Option Explicit On
Option Infer On

Public Class CartItem
    Public Property Product As Product = New Product()
    Public Property Quantity As Integer = 1
    Public Property Customization As String = String.Empty

    Public ReadOnly Property LineTotal As Decimal
        Get
            Return Product.Price * Quantity
        End Get
    End Property
End Class
