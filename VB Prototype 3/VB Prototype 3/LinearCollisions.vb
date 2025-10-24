
Public Class LinearCollisions

    Private Sub Button4_Click_1(sender As Object, e As EventArgs) Handles Button4.Click
        Form1.Show()
        Me.Close()
    End Sub

    Dim ball1 As Rectangle
    Dim ball2 As Rectangle
    Dim XOrigin1 As Integer
    Dim XOrigin2 As Integer
    Dim magnetic As Boolean
    Dim start As Boolean = False
    Dim c As MomentCalculation

    Private Sub LinearCollisions_shown(sender As Object, e As EventArgs) Handles MyBase.Shown
        btn_magnets.Text = "Magnets: Off"
        magnetic = False
        btn_pause.Enabled = False
        Dim d = 80
        InitialiseBalls(d, d)
    End Sub

    Private Sub InitialiseBalls(d1 As Integer, d2 As Integer)
        Dim spaceFromX = 125
        XOrigin1 = spaceFromX
        XOrigin2 = Panel.Width - spaceFromX - d2
        ball1 = New Rectangle(XOrigin1, Convert.ToInt32(Panel.Height / 2 - d1 / 2), d1, d1)
        ball2 = New Rectangle(XOrigin2, Convert.ToInt32(Panel.Height / 2 - d2 / 2), d2, d2)
    End Sub

    Private Sub Panel_Paint(sender As Object, e As PaintEventArgs) Handles Panel.Paint
        If magnetic = True Then
            e.Graphics.FillEllipse(Brushes.Blue, ball1)
            e.Graphics.FillEllipse(Brushes.Red, ball2)
        End If
        e.Graphics.DrawEllipse(New Pen(Color.Black, 3), ball1)
        e.Graphics.DrawEllipse(New Pen(Color.Black, 3), ball2)
    End Sub

    Private Sub btn_magnets_Click(sender As Object, e As EventArgs) Handles btn_magnets.Click
        If magnetic = False Then
            magnetic = True
            btn_magnets.Text = "Magnets: On"
        Else
            magnetic = False
            btn_magnets.Text = "Magnets: Off"
        End If
        Panel.Invalidate()
    End Sub

    Private Sub btn_pause_Click(sender As Object, e As EventArgs) Handles btn_pause.Click
        If btn_pause.Text = "Pause" Then
            Timer.Stop()
            btn_pause.Text = "Resume"
        Else
            Timer.Start()
            btn_pause.Text = "Pause"
        End If
    End Sub

    Private Sub btn_start_Click(sender As Object, e As EventArgs) Handles btn_start.Click
        If start = True Then
            TimerStop()
        Else

            Dim mass1Check As Validation = New Validation("Mass 1", 5, 200, txt_1mass.Text, "m")
            Dim vel1Check As Validation = New Validation("Velocity 1", 0, 200, txt_1vel.Text, "v")
            Dim mass2Check As Validation = New Validation("Mass 2", 5, 200, txt_2mass.Text, "m")
            Dim vel2Check As Validation = New Validation("Velocity 2", 0, 200, txt_2vel.Text, "v")

            Dim v1Valid As Boolean = vel1Check.IsValid()
            Dim m1Valid As Boolean = mass1Check.IsValid()
            Dim v2Valid As Boolean = vel2Check.IsValid()
            Dim m2Valid As Boolean = mass2Check.IsValid()

            If m1Valid = False OrElse v1Valid = False OrElse m2Valid = False OrElse v2Valid = False Then
                If m1Valid = False Then
                    txt_1mass.Clear()
                End If
                If v1Valid = False Then
                    txt_1vel.Clear()
                End If
                If m2Valid = False Then
                    txt_2mass.Clear()
                End If
                If v2Valid = False Then
                    txt_2vel.Clear()
                End If
            Else
                c = New MomentCalculation(vel1Check.GetValue() * 10, vel2Check.GetValue() * -10, mass1Check.GetValue(), mass2Check.GetValue(), 0, 0)

                InitialiseBalls(Convert.ToInt32(c.GetM1()), Convert.ToInt32(c.GetM2()))
                Panel.Invalidate()

                start = True
                btn_start.Text = "Stop"
                btn_pause.Enabled = True

                Timer.Start()
            End If

        End If

    End Sub

    Private Sub Timer_Tick(sender As Object, e As EventArgs) Handles Timer.Tick

        If c.GetV1() = 0 And c.GetV2() = 0 Then
            TimerStop()
        End If

        c.CalculateDisplacement()
        ball1.X = XOrigin1 + Convert.ToInt32(c.GetS1())
        ball2.X = XOrigin2 + Convert.ToInt32(c.GetS2())

        txt_currentVel1.Text = Math.Round(c.GetV1 / 10, 1).ToString
        txt_currentVel2.Text = Math.Round(c.GetV2 / 10, 1).ToString

        If (ball1.X + ball1.Width) >= ball2.X Then
            ball2.X = ball1.X + ball1.Width
            c.CalculateVelocity(magnetic)
        End If

        If ball1.X <= 0 Then
            ball1.X = 0
            If c.GetV1() < 0 Then
                c.InvertVelocity(1)
            End If
            If magnetic = True And (ball1.X + ball1.Width) >= ball2.X Then
                ball2.X = ball1.X + ball1.Width
                c.SingleVelocity(1)
            End If
        ElseIf ball2.X + ball2.Width >= Panel.Width - 3 Then
            ball2.X = Panel.Width - ball2.Width - 3
            If c.GetV2() > 0 Then
                c.InvertVelocity(2)
            End If
            If magnetic = True And (ball1.X + ball1.Width) >= ball2.X Then
                ball1.X = ball2.X - ball1.Width
                c.SingleVelocity(2)
            End If
        End If
        Panel.Invalidate()


    End Sub

    Private Sub TimerStop()
        Timer.Stop()
        txt_currentVel1.Clear()
        txt_currentVel2.Clear()
        btn_start.Text = "Start"
        btn_pause.Text = "Pause"
        btn_pause.Enabled = False
        start = False
    End Sub

    Private Sub PauseTest()
        Panel.Invalidate()
        Timer.Stop()
        MsgBox("pause")
        Timer.Start()
    End Sub
End Class