Public Class Validation
    Private Property Name As String
    Private Property LB As Double
    Private Property UB As Double
    Private Property Value As String
    Private Property Symbol As String
    Private Property CheckedValue As Double

    Public Sub New(name As String, lB As Double, uB As Double, value As String, symbol As String)
        Me.Name = name
        Me.LB = lB
        Me.UB = uB
        Me.Value = value
        Me.Symbol = symbol
    End Sub

    Public Function IsValid() As Boolean
        IsValid = True
        If Double.TryParse(Value, CheckedValue) = False Then
            MsgBox("Enter Numerical " & Name)
            IsValid = False
        Else
            If CheckedValue > UB Or CheckedValue < LB Then
                IsValid = False
                MsgBox("Enter " & Name & ": " & LB.ToString() & " ≤ " & Symbol & " ≤ " & UB.ToString())
            End If
        End If
    End Function

    Public Function GetValue() As Double
        GetValue = CheckedValue
    End Function
End Class
