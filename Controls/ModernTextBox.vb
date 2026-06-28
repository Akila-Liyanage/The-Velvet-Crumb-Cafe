Option Strict On
Option Explicit On
Option Infer On

Imports System.ComponentModel
Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms

<DefaultEvent("TextChanged")>
Public Class ModernTextBox
    Inherits UserControl

    Private ReadOnly innerTextBox As TextBox
    Private _cornerRadius As Integer = 15
    Private _borderColor As Color = Theme.Border
    Private _focusedBorderColor As Color = Theme.Gold
    Private _surfaceColor As Color = Theme.WarmWhite
    Private _numericOnly As Boolean

    Public Sub New()
        SetStyle(ControlStyles.UserPaint Or ControlStyles.AllPaintingInWmPaint Or ControlStyles.OptimizedDoubleBuffer Or ControlStyles.ResizeRedraw, True)
        BackColor = _surfaceColor
        Padding = New Padding(14, 11, 14, 9)
        Height = 50
        MinimumSize = New Size(100, 46)

        innerTextBox = New TextBox With {
            .BorderStyle = BorderStyle.None,
            .Dock = DockStyle.Fill,
            .BackColor = _surfaceColor,
            .ForeColor = Theme.DarkText,
            .Font = Theme.BodyFont(10.0F),
            .Margin = New Padding(0)
        }
        Controls.Add(innerTextBox)
        AddHandler innerTextBox.TextChanged, Sub(sender As Object, e As EventArgs) OnTextChanged(e)
        AddHandler innerTextBox.Enter, Sub(sender As Object, e As EventArgs) Invalidate()
        AddHandler innerTextBox.Leave, Sub(sender As Object, e As EventArgs) Invalidate()
        AddHandler innerTextBox.KeyPress, AddressOf InnerTextBoxKeyPress
    End Sub

    Public Overrides Property Text As String
        Get
            If innerTextBox Is Nothing Then Return MyBase.Text
            Return innerTextBox.Text
        End Get
        Set(value As String)
            If innerTextBox Is Nothing Then
                MyBase.Text = value
            Else
                innerTextBox.Text = value
            End If
        End Set
    End Property

    Public Property PlaceholderText As String
        Get
            Return innerTextBox.PlaceholderText
        End Get
        Set(value As String)
            innerTextBox.PlaceholderText = value
        End Set
    End Property

    Public Property Multiline As Boolean
        Get
            Return innerTextBox.Multiline
        End Get
        Set(value As Boolean)
            innerTextBox.Multiline = value
            If value Then
                Padding = New Padding(14, 12, 14, 12)
                innerTextBox.ScrollBars = ScrollBars.Vertical
            Else
                Padding = New Padding(14, 11, 14, 9)
                innerTextBox.ScrollBars = ScrollBars.None
            End If
        End Set
    End Property

    Public Property UseSystemPasswordChar As Boolean
        Get
            Return innerTextBox.UseSystemPasswordChar
        End Get
        Set(value As Boolean)
            innerTextBox.UseSystemPasswordChar = value
        End Set
    End Property

    Public Property MaxLength As Integer
        Get
            Return innerTextBox.MaxLength
        End Get
        Set(value As Integer)
            innerTextBox.MaxLength = value
        End Set
    End Property

    Public Property NumericOnly As Boolean
        Get
            Return _numericOnly
        End Get
        Set(value As Boolean)
            _numericOnly = value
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

    Public Property SurfaceColor As Color
        Get
            Return _surfaceColor
        End Get
        Set(value As Color)
            _surfaceColor = value
            BackColor = value
            innerTextBox.BackColor = value
            Invalidate()
        End Set
    End Property

    Public Sub SelectAllText()
        innerTextBox.SelectAll()
        innerTextBox.Focus()
    End Sub

    Protected Overrides Sub OnResize(e As EventArgs)
        MyBase.OnResize(e)
        UpdateRoundedRegion()
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
        Dim rect As New Rectangle(0, 0, Math.Max(1, Width - 1), Math.Max(1, Height - 1))
        Using path As GraphicsPath = CreateRoundedPath(rect, _cornerRadius)
            Using brush As New SolidBrush(_surfaceColor)
                e.Graphics.FillPath(brush, path)
            End Using
            Using pen As New Pen(If(innerTextBox.Focused, _focusedBorderColor, _borderColor), If(innerTextBox.Focused, 1.8F, 1.0F))
                pen.Alignment = PenAlignment.Inset
                e.Graphics.DrawPath(pen, path)
            End Using
        End Using
        MyBase.OnPaint(e)
    End Sub

    Private Sub UpdateRoundedRegion()
        If Width <= 0 OrElse Height <= 0 Then Return
        Using path As GraphicsPath = CreateRoundedPath(New Rectangle(0, 0, Width, Height), _cornerRadius)
            Dim oldRegion As Region = Region
            Region = New Region(path)
            If oldRegion IsNot Nothing Then oldRegion.Dispose()
        End Using
    End Sub

    Private Sub InnerTextBoxKeyPress(sender As Object, e As KeyPressEventArgs)
        If _numericOnly AndAlso Not Char.IsControl(e.KeyChar) AndAlso Not Char.IsDigit(e.KeyChar) Then
            e.Handled = True
        End If
    End Sub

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
