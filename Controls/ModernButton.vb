Option Strict On
Option Explicit On
Option Infer On

Imports System.Drawing
Imports System.Drawing.Drawing2D
Imports System.Windows.Forms

Public Class ModernButton
    Inherits Button

    Private _cornerRadius As Integer = 18
    Private _fillColor As Color = Theme.Burgundy
    Private _hoverColor As Color = Theme.BurgundyHover
    Private _pressedColor As Color = Theme.BurgundyDark
    Private _borderColor As Color = Theme.Burgundy
    Private _borderWidth As Integer = 0
    Private _currentFill As Color

    Public Sub New()
        SetStyle(ControlStyles.UserPaint Or
                 ControlStyles.AllPaintingInWmPaint Or
                 ControlStyles.OptimizedDoubleBuffer Or
                 ControlStyles.ResizeRedraw, True)

        FlatStyle = FlatStyle.Flat
        FlatAppearance.BorderSize = 0
        FlatAppearance.MouseDownBackColor = Color.Transparent
        FlatAppearance.MouseOverBackColor = Color.Transparent
        UseVisualStyleBackColor = False
        Cursor = Cursors.Hand
        BackColor = _fillColor
        ForeColor = Color.White
        Font = Theme.BodySemibold(10.0F)
        Height = 48
        TabStop = True
        _currentFill = _fillColor
        UpdateRoundedRegion()
    End Sub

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

    Public Property FillColor As Color
        Get
            Return _fillColor
        End Get
        Set(value As Color)
            _fillColor = value
            _currentFill = value
            BackColor = value
            Invalidate()
        End Set
    End Property

    Public Property HoverColor As Color
        Get
            Return _hoverColor
        End Get
        Set(value As Color)
            _hoverColor = value
        End Set
    End Property

    Public Property PressedColor As Color
        Get
            Return _pressedColor
        End Get
        Set(value As Color)
            _pressedColor = value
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
        UpdateRoundedRegion()
    End Sub

    Protected Overrides Sub OnEnabledChanged(e As EventArgs)
        MyBase.OnEnabledChanged(e)
        Invalidate()
    End Sub

    Protected Overrides Sub OnMouseEnter(e As EventArgs)
        MyBase.OnMouseEnter(e)
        If Enabled Then
            _currentFill = _hoverColor
            BackColor = _currentFill
            Invalidate()
        End If
    End Sub

    Protected Overrides Sub OnMouseLeave(e As EventArgs)
        MyBase.OnMouseLeave(e)
        _currentFill = _fillColor
        BackColor = _currentFill
        Invalidate()
    End Sub

    Protected Overrides Sub OnMouseDown(mevent As MouseEventArgs)
        MyBase.OnMouseDown(mevent)
        If Enabled AndAlso mevent.Button = MouseButtons.Left Then
            _currentFill = _pressedColor
            BackColor = _currentFill
            Invalidate()
        End If
    End Sub

    Protected Overrides Sub OnMouseUp(mevent As MouseEventArgs)
        MyBase.OnMouseUp(mevent)
        _currentFill = If(Enabled AndAlso ClientRectangle.Contains(mevent.Location), _hoverColor, _fillColor)
        BackColor = _currentFill
        Invalidate()
    End Sub

    Protected Overrides Sub OnPaintBackground(pevent As PaintEventArgs)
        'The control region is already rounded. Painting only the visible region
        'prevents the black rectangular corners that can appear with transparent
        'WinForms buttons at different DPI settings.
        pevent.Graphics.Clear(_currentFill)
    End Sub

    Protected Overrides Sub OnPaint(e As PaintEventArgs)
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias
        e.Graphics.PixelOffsetMode = PixelOffsetMode.HighQuality

        Dim rect As New Rectangle(0, 0, Math.Max(1, Width - 1), Math.Max(1, Height - 1))
        Using path As GraphicsPath = CreateRoundedPath(rect, _cornerRadius)
            Dim fill As Color = If(Enabled, _currentFill, Blend(_currentFill, Theme.Cream, 0.45F))
            Using brush As New SolidBrush(fill)
                e.Graphics.FillPath(brush, path)
            End Using

            If _borderWidth > 0 Then
                Using pen As New Pen(_borderColor, _borderWidth)
                    pen.Alignment = PenAlignment.Inset
                    e.Graphics.DrawPath(pen, path)
                End Using
            End If
        End Using

        Dim textColor As Color = If(Enabled, ForeColor, Blend(ForeColor, Theme.MutedText, 0.55F))
        Dim flags As TextFormatFlags = TextFormatFlags.HorizontalCenter Or
                                       TextFormatFlags.VerticalCenter Or
                                       TextFormatFlags.NoPadding Or
                                       TextFormatFlags.EndEllipsis
        If Text.Contains(Environment.NewLine, StringComparison.Ordinal) Then
            flags = flags Or TextFormatFlags.WordBreak
        Else
            flags = flags Or TextFormatFlags.SingleLine
        End If

        Dim textRect As Rectangle = ClientRectangle
        textRect.Inflate(-8, -4)
        TextRenderer.DrawText(e.Graphics, Text, Font, textRect, textColor, flags)

        If Focused AndAlso ShowFocusCues Then
            Dim focusRect As Rectangle = ClientRectangle
            focusRect.Inflate(-7, -7)
            ControlPaint.DrawFocusRectangle(e.Graphics, focusRect, textColor, Color.Transparent)
        End If
    End Sub

    Private Sub UpdateRoundedRegion()
        If Width <= 0 OrElse Height <= 0 Then Return
        Using path As GraphicsPath = CreateRoundedPath(New Rectangle(0, 0, Width, Height), _cornerRadius)
            Dim oldRegion As Region = Region
            Region = New Region(path)
            If oldRegion IsNot Nothing Then oldRegion.Dispose()
        End Using
    End Sub

    Private Shared Function Blend(first As Color, second As Color, amount As Single) As Color
        Dim safeAmount As Single = Math.Max(0.0F, Math.Min(1.0F, amount))
        Dim inverse As Single = 1.0F - safeAmount
        Return Color.FromArgb(
            CInt(first.A * inverse + second.A * safeAmount),
            CInt(first.R * inverse + second.R * safeAmount),
            CInt(first.G * inverse + second.G * safeAmount),
            CInt(first.B * inverse + second.B * safeAmount))
    End Function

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
