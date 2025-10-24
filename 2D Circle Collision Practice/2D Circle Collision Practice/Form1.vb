Public Class Form1

    Dim m() As Double = {200, 100}
    Dim VMags() As Double = {500, 100}
    Dim InputAngles() As Double = {30, 310}

    Dim balls(1) As Rectangle
    Dim StartPos(3) As Double
    Dim Angles() As Double = {(InputAngles(0) - 90) * Math.PI / 180, (InputAngles(1) - 90) * Math.PI / 180}
    Dim V(1) As Vector
    Dim S(1) As Vector
    Dim CurrentPos(1) As Vector

    Private Sub Form1_Shown(sender As Object, e As EventArgs) Handles MyBase.Shown

        Dim spaceFromX = 125
        StartPos(0) = spaceFromX
        StartPos(1) = Me.Width - spaceFromX - CInt(m(1))
        StartPos(2) = CInt(Me.Height / 2 - m(0) / 2)
        StartPos(3) = CInt(Me.Height / 2 - m(1) / 2)
        balls(0) = New Rectangle(CInt(StartPos(0)), CInt(StartPos(2)), CInt(m(0)), CInt(m(0)))
        balls(1) = New Rectangle(CInt(StartPos(1)), CInt(StartPos(3)), CInt(m(1)), CInt(m(1)))

        For i = 0 To 1
            S(i) = New Vector(0, 0)
        Next
        For i = 0 To 1
            V(i) = New Vector(VMags(i) * Math.Cos(Angles(i)), VMags(i) * Math.Sin(Angles(i)))
        Next

        CurrentPos(0) = New Vector(StartPos(0), StartPos(2))
        CurrentPos(1) = New Vector(StartPos(1), StartPos(3))

        Timer.Start()
    End Sub

    Private Sub Timer_Tick(sender As Object, e As EventArgs) Handles Timer.Tick

        For i = 0 To 1
            S(i).gsX = V(i).gsX * 0.01
            S(i).gsY = V(i).gsY * 0.01
            
            CurrentPos(i).gsX += S(i).gsX
            CurrentPos(i).gsY += S(i).gsY
        Next

        Dim Centres(1) As Vector
        For i = 0 To 1
            Centres(i) = New Vector(CurrentPos(i).gsX + m(i) / 2, CurrentPos(i).gsY + m(i) / 2)
        Next
        Dim d = New Vector(Centres(1).gsX - Centres(0).gsX, Centres(1).gsY - Centres(0).gsY)

        Dim Distance As Double = d.GetMagnitude()
        If Distance < (m(0) + m(1)) / 2 Then

            Dim A As Double = d.GetDirection()
            Dim correction = (m(0) + m(1)) / 2 - Distance
            correction = correction / 2
            Dim VAngles() As Double = {V(0).GetDirection(), V(1).GetDirection()}

            CurrentPos(0).gsX -= correction * Math.Cos(VAngles(0))
            CurrentPos(0).gsY -= correction * Math.Sin(VAngles(0))
            CurrentPos(1).gsX -= correction * Math.Cos(VAngles(1))
            CurrentPos(1).gsY -= correction * Math.Sin(VAngles(1))


            CalculateNewVelocities(A)
        End If
       
        For i = 0 To S.Length - 1
            If CurrentPos(i).gsX + m(i) > Me.Width - 17 Then
                CurrentPos(i).gsX = Me.Width - 17 - m(i)
                V(i).gsX = -V(i).gsX
            ElseIf CurrentPos(i).gsX < 0 Then
                CurrentPos(i).gsX = 0
                V(i).gsX = -V(i).gsX
            End If
            If CurrentPos(i).gsY + m(i) > Me.Height - 40 Then
                CurrentPos(i).gsY = Me.Height - 40 - m(i)
                V(i).gsY = -V(i).gsY
            ElseIf CurrentPos(i).gsY < 0 Then
                CurrentPos(i).gsY = 0
                V(i).gsY = -V(i).gsY
            End If
        Next

        For i = 0 To 1
            balls(i).X = CInt(CurrentPos(i).gsX)
            balls(i).Y = CInt(CurrentPos(i).gsY)
        Next

        Me.Invalidate()
    End Sub

    Sub CalculateNewVelocities(A As Double)
        Dim RV(1) As Vector
        For i = 0 To 1
            RV(i) = New Vector(Math.Cos(A) * V(i).gsX + Math.Sin(A) * V(i).gsY, -Math.Sin(A) * V(i).gsX + Math.Cos(A) * V(i).gsY)
        Next
        Dim RVXF(1) As Double
        RVXF(0) = ((m(0) - m(1)) * RV(0).gsX + 2 * m(1) * RV(1).gsX) / (m(0) + m(1))
        RVXF(1) = ((m(1) - m(0)) * RV(1).gsX + 2 * m(0) * RV(0).gsX) / (m(0) + m(1))
        For i = 0 To 1
            V(i).gsX = Math.Cos(A) * RVXF(i) - Math.Sin(A) * RV(i).gsY
            V(i).gsY = Math.Sin(A) * RVXF(i) + Math.Cos(A) * RV(i).gsY
        Next
    End Sub

    Private Sub Form1_Paint(sender As Object, e As PaintEventArgs) Handles MyBase.Paint
        For i = 0 To balls.Length - 1
            e.Graphics.FillEllipse(Brushes.Orange, balls(i))
        Next
    End Sub

    Private Sub ReverseVelocity()
        For i = 0 To 1
            V(i).ReverseVector()
        Next
    End Sub

    Private Sub Form1_MouseClick(sender As Object, e As MouseEventArgs) Handles MyBase.MouseClick
        MsgBox(e.X.ToString() & " " & e.Y.ToString())
    End Sub

    Private Sub PauseTest()
        Me.Invalidate()
        Timer.Stop()
        MsgBox("pause")
        Timer.Start()
    End Sub
End Class
