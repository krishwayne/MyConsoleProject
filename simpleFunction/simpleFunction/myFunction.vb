Module myFunction
    Public Sub sayHello()
        Console.WriteLine("HELLO HOW ARE YOU?")
    End Sub
    Function simpleCal(ByVal firstNUMBER As Double, ByVal op As Double, ByVal secondNumber As Double)

        Dim result As Double
        If (op = 1) Then
            result = firstNUMBER + secondNumber
        ElseIf (op = 2) Then

            result = firstNUMBER * secondNumber
        Else

            result = 0

        End If

        Return result

    End Function

End Module
