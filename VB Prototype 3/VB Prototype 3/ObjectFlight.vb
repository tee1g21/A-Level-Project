Public Class ObjectFlight

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        Form1.Show()
        Me.Close()
    End Sub

    Dim XOrigin As Integer
    Dim YOrigin As Integer
    Dim diameter As Integer
    Dim obj As Rectangle
    Dim c As SuvatCalculation
    Dim running As Boolean = False
    Dim interval As Double = 0.1

    Private Sub ObjectFlight_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown
        XOrigin = 5
        YOrigin = Panel.Height - 3
        diameter = 15
        obj = New Rectangle(XOrigin, YOrigin - diameter, diameter, diameter)
        btn_exact.Hide()
    End Sub

    Private Sub Panel_Paint(sender As Object, e As PaintEventArgs) Handles Panel.Paint
        e.Graphics.DrawEllipse(New Pen(Color.Black, 1), obj)
    End Sub

    Private Sub Panel_MouseClick(sender As Object, e As MouseEventArgs) Handles Panel.MouseClick
        Dim x As Integer = e.X - XOrigin
        Dim y As Integer = -(e.Y - YOrigin)
        Dim a As Double = Math.Atan(y / x)
        Dim DegA As Double = a * 180 / Math.PI

        Dim check As Validation = New Validation("Velocity", 0, 150, txt_velocity.Text, "u")
        If check.IsValid = False Then
            txt_velocity.Clear()
        Else
            Dim u As Double = check.GetValue()
            c = New SuvatCalculation(0, 0, 0, u, a, interval)
            running = True
            If btn_RealTime.Text = "10x Speed" Then
                RealTime(False)
            Else
                RealTime(True)
            End If
            btn_exact.Hide()
            btn_exact.Text = "Exact Values: Off"
            txt_angle.Text = Math.Round(DegA, 2).ToString()
            txt_Uv.Text = Math.Round(c.GetUv(), 2).ToString()
            txt_Uh.Text = Math.Round(c.GetUh(), 2).ToString()
            Timer.Start()
        End If
    End Sub

    Private Sub Timer_Tick(sender As Object, e As EventArgs) Handles Timer.Tick
        c.CalculateDisplacement()
        obj.X = XOrigin + Convert.ToInt32(c.GetSh)
        obj.Y = YOrigin - diameter - Convert.ToInt32(c.GetSv)
        Panel.Invalidate()
        DataFill()
        If obj.X >= Panel.Width - obj.Width - 3 OrElse obj.Y >= YOrigin - obj.Height + 1 Then
            Timer.Stop()
            running = False
            btn_exact.Show()
            PanelBounds(False)
        End If
    End Sub

    Private Sub PanelBounds(exact As Boolean)
        If obj.X >= Panel.Width - obj.Width - 3 Then

            obj.X = Panel.Width - obj.Width - 3
            If exact = False Then
                txt_Sh.Text = "≈980"
            Else
                txt_Sh.Text = Math.Round(c.GetSh(), 2).ToString()
            End If
        End If

        If obj.Y + obj.Height >= YOrigin - obj.Height + 1 Then
            obj.Y = YOrigin - obj.Height
            If exact = False Then
                txt_Sv.Text = "≈0"
            Else
                txt_Sv.Text = Math.Round(c.GetSv(), 2).ToString()
            End If
        End If

    End Sub

    Private Sub btn_exact_Click(sender As Object, e As EventArgs) Handles btn_exact.Click
        If btn_exact.Text = "Exact Values: Off" Then
            btn_exact.Text = "Exact Values: On"
            PanelBounds(True)
        Else
            btn_exact.Text = "Exact Values: Off"
            PanelBounds(False)
        End If
    End Sub

    Private Sub btn_RealTime_Click(sender As Object, e As EventArgs) Handles btn_RealTime.Click
        If btn_RealTime.Text = "10x Speed" Then
            btn_RealTime.Text = "Real Time"
            RealTime(True)
        Else
            btn_RealTime.Text = "10x Speed"
            RealTime(False)
        End If
    End Sub

    Private Sub RealTime(isReal As Boolean)
        If isReal = True Then
            If running = True Then
                c.SetTInterval(True)
            Else
                interval = 0.01
            End If
        Else
            If running = True Then
                c.SetTInterval(False)
            Else
                interval = 0.1
            End If
        End If
    End Sub

    Sub DataFill()
        txt_Sv.Text = Math.Round(c.GetSv(), 2).ToString()
        txt_Sh.Text = Math.Round(c.GetSh(), 2).ToString()
        txt_Vv.Text = Math.Round(c.GetVv(), 2).ToString()
        txt_Vh.Text = Math.Round(c.GetVh(), 2).ToString()
        txt_V.Text = Math.Round(c.GetV(), 2).ToString()
        txt_t.Text = Math.Round(c.GetT(), 2).ToString()
    End Sub


End Class