Module Module1

    Sub Main()
        Dim firstNumber, secondNumber, chioce, result As Double

        Console.WriteLine("SIMPLE CALCULATOR OF TWO NUMBER")
        Console.WriteLine("--------------------------------")

        Console.WriteLine("ENTER 1 TO CALCULATE SUM")
        Console.WriteLine("--------------------------------")


        Console.WriteLine("ENTER 2 TO CALCULATE PRODUCT")
        Console.WriteLine("--------------------------------")


        Console.WriteLine("ENTER 3 TO CALCUALTE FRACTION")
        Console.WriteLine("--------------------------------")


        Console.WriteLine("ENTER 4 TO CALCULATE DIFFERENCE")
        Console.WriteLine("--------------------------------")


        Console.WriteLine("ENTER YOUR CHOICE")
        chioce = Console.ReadLine()

        Console.WriteLine("ENTER FIRST NUMBER")
        firstNumber = Console.ReadLine
        Console.WriteLine("--------------------------------")

        Console.WriteLine("ENTER SECOND NUMBER")
        secondNumber = Console.ReadLine()
        Console.WriteLine("--------------------------------")


        If (chioce = 1) Then
            result = firstNumber + secondNumber
            Console.WriteLine("SUM IS " & result.ToString("N"))

        ElseIf (chioce = 2) Then
            result = firstNumber * secondNumber
            Console.WriteLine("PRODUCT IS " & result.ToString("N"))

        ElseIf (chioce = 3) Then
            result = firstNumber / secondNumber
            Console.WriteLine("FRACTION IS " & result.ToString("N"))
        ElseIf (chioce = 4) Then
            result = firstNumber - secondNumber
            Console.WriteLine("DIFFERENCE IS " & result.ToString("N"))

        Else : Console.WriteLine("Invalid choice")

        End If

    End Sub

End Module
