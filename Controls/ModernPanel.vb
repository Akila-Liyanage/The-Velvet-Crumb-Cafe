Option Strict On
Option Explicit On
Option Infer On

Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms

Public Class ModernPanel
    Inherits Panel

    Private _cornerRadius As Integer = 22
    Private _surfaceColor As Color = Theme.WarmWhite
    Private _borderColor As Color = Theme.Border
    Private _borderWidth As Integer = 1

    Public Sub New()
        SetStyle(ControlStyles.UserPaint Or
                 ControlStyles.AllPaintingInWmPaint Or
                 ControlStyles.OptimizedDoubleBuffer Or
                 ControlStyles.ResizeRedraw, True)
        BackColor = _surfaceColor
        Padding = New Padding(16)
        UpdateRegionShape()
    End Sub

    Public Property CornerRadius As Integer
        Get
            Return _cornerRadius
        End Get
        Set(value As Integer)
            _cornerRadius = Math.Max(2, value)
            UpdateRegionShape()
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

    Public Property BorderColor As Color
        Get
            Return _borderColor
        End Get
        Set(value As Color)
            _borderColor = value
            Invalidate()
        End Set
    End Property

    Public Property BorderWidth As Integer
        Get
            Return _borderWidth
        End Get
        Set(value As Integer)
            _borderWidth = Math.Max(0, value)
            Invalidate()
        End Set
    End Property

    Protected Overrides Sub OnResize(e As EventArgs)
        MyBase.OnResize(e)
        UpdateRegionShape()
    End Sub

    Protected Overrides Sub OnPaintBackground(e As PaintEventArgs)
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
        e.Graphics.PixelOffsetMode = PixelOffsetMode.HighQuality
        Dim rect As New Rectangle(0, 0, Math.Max(1, Width - 1), Math.Max(1, Height - 1))
        Using path As GraphicsPath = CreateRoundedPath(rect, _cornerRadius)
            Using brush As New SolidBrush(_surfaceColor)
                e.Graphics.FillPath(brush, path)
            End Using
            If _borderWidth > 0 Then
                Using pen As New Pen(_borderColor, _borderWidth)
                    pen.Alignment = PenAlignment.Inset
                    e.Graphics.DrawPath(pen, path)
                End Using
            End If
        End Using
    End Sub

    Private Sub UpdateRegionShape()
        If Width <= 0 OrElse Height <= 0 Then Return
        Using path As GraphicsPath = CreateRoundedPath(New Rectangle(0, 0, Width, Height), _cornerRadius)
            Dim oldRegion As Region = Region
            Region = New Region(path)
            If oldRegion IsNot Nothing Then oldRegion.Dispose()
        End Using
    End Sub

    Private Shared Function CreateRoundedPath(rect As Rectangle, radius As Integer) As GraphicsPath
        Dim path As New GraphicsPath()
        Dim safeRadius As Integer = Math.Min(radius, Math.Min(rect.Width, rect.Height) \ 2)
        Dim diameter As Integer = safeRadius * 2
        If diameter <= 2 Then
            path.AddRectangle(rect)
            Return path
        End If

        path.AddArc(rect.Left, rect.Top, diameter, diameter, 180, 90)
        path.AddArc(rect.Right - diameter, rect.Top, diameter, diameter, 270, 90)
        path.AddArc(rect.Right - diameter, rect.Bottom - diameter, diameter, diameter, 0, 90)
        path.AddArc(rect.Left, rect.Bottom - diameter, diameter, diameter, 90, 90)
        path.CloseFigure()
        Return path
    End Function
End Class
