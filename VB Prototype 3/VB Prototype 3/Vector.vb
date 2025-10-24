Public Class Vector

    Private Property X As Double
    Public Property gsX As Double
        Get
            Return X
        End Get
        Set(value As Double)
            X = value
        End Set
    End Property
    Private Property Y As Double
    Public Property gsY As Double
        Get
            Return Y
        End Get
        Set(value As Double)
            Y = value
        End Set
    End Property

    Public Sub New(x As Double, y As Double)
        Me.X = x
        Me.Y = y
    End Sub

    Public Function GetMagnitude() As Double
        GetMagnitude = Math.Sqrt(X * X + Y * Y)
    End Function

    Public Function GetDirection() As Double
        GetDirection = Math.Atan2(Y, X)
    End Function

    Public Sub ReverseVector()
        X = -X
        Y = -Y
    End Sub


End Class
