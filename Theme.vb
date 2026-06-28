Option Strict On
Option Explicit On
Option Infer On

Imports System.Drawing
Imports System.Globalization
Imports System.IO

Public Module Theme
    Public ReadOnly Cream As Color = Color.FromArgb(250, 246, 238)
    Public ReadOnly WarmWhite As Color = Color.FromArgb(255, 253, 249)
    Public ReadOnly Burgundy As Color = Color.FromArgb(111, 20, 34)
    Public ReadOnly BurgundyDark As Color = Color.FromArgb(82, 13, 25)
    Public ReadOnly BurgundyHover As Color = Color.FromArgb(132, 31, 47)
    Public ReadOnly Gold As Color = Color.FromArgb(191, 139, 48)
    Public ReadOnly GoldSoft As Color = Color.FromArgb(226, 195, 139)
    Public ReadOnly Border As Color = Color.FromArgb(232, 212, 178)
    Public ReadOnly DarkText As Color = Color.FromArgb(58, 38, 28)
    Public ReadOnly MutedText As Color = Color.FromArgb(116, 99, 85)
    Public ReadOnly Success As Color = Color.FromArgb(178, 127, 40)
    Public ReadOnly SurfaceTint As Color = Color.FromArgb(248, 239, 222)

    Private ReadOnly MoneyCulture As CultureInfo = CultureInfo.GetCultureInfo("en-US")

    Public Function HeadingFont(size As Single, Optional style As FontStyle = FontStyle.Bold) As Font
        Return New Font("Georgia", size, style, GraphicsUnit.Point)
    End Function

    Public Function BodyFont(size As Single, Optional style As FontStyle = FontStyle.Regular) As Font
        Return New Font("Segoe UI", size, style, GraphicsUnit.Point)
    End Function

    Public Function BodySemibold(size As Single) As Font
        Return New Font("Segoe UI Semibold", size, FontStyle.Bold, GraphicsUnit.Point)
    End Function

    Public Function FormatMoney(value As Decimal) As String
        Return "LKR " & value.ToString("N2", MoneyCulture)
    End Function

    Public Function AssetPath(ParamArray parts() As String) As String
        Dim resultPath As String = AppContext.BaseDirectory
        For Each part As String In parts
            resultPath = System.IO.Path.Combine(resultPath, part)
        Next
        Return resultPath
    End Function

    Public Function LoadImageCopy(path As String) As Image
        If String.IsNullOrWhiteSpace(path) OrElse Not File.Exists(path) Then
            Return Nothing
        End If

        Using source As Image = Image.FromFile(path)
            Return New Bitmap(source)
        End Using
    End Function
End Module
