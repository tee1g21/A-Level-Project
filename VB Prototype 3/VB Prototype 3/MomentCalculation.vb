Public Class MomentCalculation

    Private Property V1 As Double
    Private Property V2 As Double
    Private Property M1 As Double
    Private Property M2 As Double
    Private Property S1 As Double
    Private Property S2 As Double
    Private Const t As Double = 0.01

    Public Sub New(v1 As Double, v2 As Double, m1 As Double, m2 As Double, s1 As Double, s2 As Double)
        Me.V1 = v1
        Me.V2 = v2
        Me.M1 = m1
        Me.M2 = m2
        Me.S1 = s1
        Me.S2 = s2
    End Sub

    Public Sub CalculateDisplacement()
        S1 += V1 * t
        S2 += V2 * t
    End Sub

    Public Sub CalculateVelocity(magnetic As Boolean)
        If magnetic = True Then
            Dim VF = (V1 * M1 + V2 * M2) / (M1 + M2)
            V1 = VF
            V2 = VF
        Else
            Dim VF1 = ((M1 - M2) * V1 + 2 * M2 * V2) / (M1 + M2)
            Dim VF2 = ((M2 - M1) * V2 + 2 * M1 * V1) / (M1 + M2)
            V1 = VF1
            V2 = VF2
        End If
    End Sub

    Public Sub SingleVelocity(type As Integer)
        If type = 1 Then
            V2 = V1
        Else
            V1 = V2
        End If
    End Sub

    Public Sub InvertVelocity(type As Integer)
        If type = 1 Then
            V1 = -V1
        Else
            V2 = -V2
        End If
    End Sub

    Public Function GetS1() As Double
        GetS1 = S1
    End Function

    Public Function GetS2() As Double
        GetS2 = S2
    End Function

    Public Function GetV1() As Double
        GetV1 = V1
    End Function

    Public Function GetV2() As Double
        GetV2 = V2
    End Function

    Public Function GetM1() As Double
        GetM1 = M1
    End Function

    Public Function GetM2() As Double
        GetM2 = M2
    End Function


End Class
