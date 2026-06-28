Option Strict On
Option Explicit On
Option Infer On

Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms

Public Class ImageFrame
    Inherits Control

    Private _image As Image
    Private _cornerRadius As Integer = 22
    Private _borderColor As Color = Theme.GoldSoft
    Private _surfaceColor As Color = Theme.SurfaceTint
    Private _placeholderTitle As String = "PRODUCT IMAGE"
    Private _cropImage As Boolean = True

    Public Sub New()
        SetStyle(ControlStyles.UserPaint Or
                 ControlStyles.AllPaintingInWmPaint Or
                 ControlStyles.OptimizedDoubleBuffer Or
                 ControlStyles.ResizeRedraw Or
                 ControlStyles.SupportsTransparentBackColor, True)
        BackColor = _surfaceColor
        MinimumSize = New Size(80, 70)
        UpdateRoundedRegion()
    End Sub

    Public Property DisplayImage As Image
        Get
            Return _image
        End Get
        Set(value As Image)
            _image = value
            Invalidate()
        End Set
    End Property

    Public Property CornerRadius As Integer
        Get
            Return _cornerRadius
        End Get
        Set(value As Integer)
            _cornerRadius = Math.Max(2, value)
            UpdateRoundedRegion()
            Invalidate()
        End Set
    End Property

    Public Property BorderColor As Color
        Get
            Return _borderColor
        End Get
        Set(value As Color)
            _borderColor = value
            Invalidate()
        End Set
    End Property

    Public Property SurfaceColor As Color
        Get
            Return _surfaceColor
        End Get
        Set(value As Color)
            _surfaceColor = value
            BackColor = value
            Invalidate()
        End Set
    End Property

    Public Property PlaceholderTitle As String
        Get
            Return _placeholderTitle
        End Get
        Set(value As String)
            _placeholderTitle = value
            Invalidate()
        End Set
    End Property

    Public Property CropImage As Boolean
        Get
            Return _cropImage
        End Get
        Set(value As Boolean)
            _cropImage = value
            Invalidate()
        End Set
    End Property

    Protected Overrides Sub OnResize(e As EventArgs)
        MyBase.OnResize(e)
        UpdateRoundedRegion()
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
        e.Graphics.InterpolationMode = InterpolationMode.HighQualityBicubic
        Dim rect As New Rectangle(0, 0, Math.Max(1, Width - 1), Math.Max(1, Height - 1))
        Using path As GraphicsPath = CreateRoundedPath(rect, _cornerRadius)
            Using backgroundBrush As New SolidBrush(_surfaceColor)
                e.Graphics.FillPath(backgroundBrush, path)
            End Using

            Dim state As GraphicsState = e.Graphics.Save()
            e.Graphics.SetClip(path)
            If _image IsNot Nothing Then
                Dim target As RectangleF = GetImageRectangle(_image.Size, rect, _cropImage)
                e.Graphics.DrawImage(_image, target)
            Else
                DrawPlaceholder(e.Graphics, rect)
            End If
            e.Graphics.Restore(state)

            Using pen As New Pen(_borderColor, 1.4F)
                pen.Alignment = PenAlignment.Inset
                e.Graphics.DrawPath(pen, path)
            End Using
        End Using
    End Sub

    Private Sub UpdateRoundedRegion()
        If Width <= 0 OrElse Height <= 0 Then Return
        Using path As GraphicsPath = CreateRoundedPath(New Rectangle(0, 0, Width, Height), _cornerRadius)
            Dim oldRegion As Region = Region
            Region = New Region(path)
            If oldRegion IsNot Nothing Then oldRegion.Dispose()
        End Using
    End Sub

    Private Sub DrawPlaceholder(g As Graphics, rect As Rectangle)
        Dim centerX As Single = rect.Width / 2.0F
        Dim centerY As Single = rect.Height / 2.0F
        Using pen As New Pen(Theme.Gold, 2.0F)
            Dim iconRect As New RectangleF(centerX - 24, centerY - 36, 48, 38)
            g.DrawRectangle(pen, iconRect.X, iconRect.Y, iconRect.Width, iconRect.Height)
            g.DrawEllipse(pen, centerX + 8, centerY - 30, 8, 8)
            g.DrawLines(pen, New PointF() {
                New PointF(centerX - 18, centerY - 4),
                New PointF(centerX - 4, centerY - 19),
                New PointF(centerX + 4, centerY - 10),
                New PointF(centerX + 18, centerY - 25)
            })
        End Using
        Dim textRect As New Rectangle(12, CInt(centerY + 12), rect.Width - 24, 28)
        TextRenderer.DrawText(g, _placeholderTitle, Theme.BodySemibold(9.0F), textRect, Theme.MutedText,
                              TextFormatFlags.HorizontalCenter Or TextFormatFlags.VerticalCenter Or TextFormatFlags.EndEllipsis)
    End Sub

    Private Shared Function GetImageRectangle(imageSize As Size, bounds As Rectangle, crop As Boolean) As RectangleF
        Dim scaleX As Single = bounds.Width / CSng(imageSize.Width)
        Dim scaleY As Single = bounds.Height / CSng(imageSize.Height)
        Dim scale As Single = If(crop, Math.Max(scaleX, scaleY), Math.Min(scaleX, scaleY))
        Dim width As Single = imageSize.Width * scale
        Dim height As Single = imageSize.Height * scale
        Return New RectangleF((bounds.Width - width) / 2.0F, (bounds.Height - height) / 2.0F, width, height)
    End Function

    Private Shared Function CreateRoundedPath(rect As Rectangle, radius As Integer) As GraphicsPath
        Dim path As New GraphicsPath()
        Dim safeRadius As Integer = Math.Min(radius, Math.Min(rect.Width, rect.Height) \ 2)
        Dim diameter As Integer = safeRadius * 2
        path.AddArc(rect.Left, rect.Top, diameter, diameter, 180, 90)
        path.AddArc(rect.Right - diameter, rect.Top, diameter, diameter, 270, 90)
        path.AddArc(rect.Right - diameter, rect.Bottom - diameter, diameter, diameter, 0, 90)
        path.AddArc(rect.Left, rect.Bottom - diameter, diameter, diameter, 90, 90)
        path.CloseFigure()
        Return path
    End Function
End Class
