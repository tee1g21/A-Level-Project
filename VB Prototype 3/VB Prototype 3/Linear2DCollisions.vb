Public Class Linear2DCollisions
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Form1.Show()
        Me.Close()
    End Sub

    Dim balls As New List(Of Rectangle)
    Dim v() As Vector
    Dim s() As Vector
    Dim Position() As Vector

    Private Sub btn_start_Click(sender As Object, e As EventArgs) Handles btn_start.Click

    End Sub


    Private Sub Panel_MouseClick(sender As Object, e As MouseEventArgs) Handles Panel.MouseClick
        Dim massCheck As Validation = New Validation("Mass", 10, 500, txt_mass2D.Text, "m")
        Dim velCheck As Validation = New Validation("Velocity", 0, 1000, txt_vel2D.Text, "v")
        Dim angCheck As Validation = New Validation("Bearing", 0, 360, txt_bearing2D.Text, "m")

        Dim vValid As Boolean = velCheck.IsValid()
        Dim mValid As Boolean = massCheck.IsValid()
        Dim bValid As Boolean = angCheck.IsValid()

        Dim x As Integer = e.X - CInt(massCheck.GetValue() / 2)
        Dim y As Integer = e.Y - CInt(massCheck.GetValue() / 2)



        If vValid = True And mValid = True And bValid = True Then
            balls.Add(New Rectangle(x, y, CInt(massCheck.GetValue()), CInt(massCheck.GetValue())))
        End If

        Panel.Invalidate()
    End Sub

    Private Sub Panel_Paint(sender As Object, e As PaintEventArgs) Handles Panel.Paint
        For Each ball In balls
            e.Graphics.DrawEllipse(New Pen(Color.Black, 1), ball)
        Next
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click

    End Sub
End Class