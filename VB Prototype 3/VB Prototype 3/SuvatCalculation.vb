Public Class SuvatCalculation
    Private Property Sv As Double
    Private Property Sh As Double
    Private Property Uv As Double
    Private Property Uh As Double
    Private Property t As Double
    Private Property Interval As Double = 0.1
    Private Const g As Double = -9.81

    Public Sub New(sv As Double, sh As Double, t As Double, u As Double, a As Double, interval As Double)
        Me.Sv = sv
        Me.Sh = sh
        Uv = u * Math.Sin(a)
        Uh = u * Math.Cos(a)
        Me.t = t
        Me.Interval = interval
    End Sub

    Public Sub SetTInterval(realtime As Boolean)
        If realtime = True Then
            Interval = 0.01
        Else
            Interval = 0.1
        End If
    End Sub

    Public Sub CalculateDisplacement()
        t += Interval
        Sv = Uv * t + 0.5 * g * t ^ 2
        Sh = Uh * t
    End Sub

    Public Function GetSv() As Double
        GetSv = Sv
    End Function

    Public Function GetSh() As Double
        GetSh = Sh
    End Function

    Public Function GetUv() As Double
        GetUv = Uv
    End Function

    Public Function GetUh() As Double
        GetUh = Uh
    End Function

    Public Function GetVv() As Double
        GetVv = Uv + g * t
    End Function

    Public Function GetVh() As Double
        GetVh = Uh
    End Function

    Public Function GetV() As Double
        GetV = Math.Sqrt((Uv + g * t) * (Uv + g * t) + Uh * Uh)
    End Function

    Public Function GetT() As Double
        GetT = t
    End Function

End Class
