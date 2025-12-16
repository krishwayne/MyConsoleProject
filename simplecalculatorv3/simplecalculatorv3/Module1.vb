Module Module1

    Sub Main()
        Dim firstNumber, secondNumber, result As Double
        Dim choice As Integer
        Console.WriteLine("THIS SOFTWARE CALCULATE BASIC ARITHMETIC OPERATIONS")

        Console.WriteLine("ENTER FIRST NUMBER")
        firstNumber = Console.ReadLine()

        Console.WriteLine("ENTER 1 FOR SUM")
        Console.WriteLine("ENTER 2 FOR DIFFERENCE")
        Console.WriteLine("ENTER 3 FOR PRODUCT")
        Console.WriteLine("ENTER 4 FOR FRACTION")

        Console.WriteLine("ENTER CHOICE")
        choice = Console.ReadLine()
        If (choice > 4) Then

            Console.WriteLine("invalid choice! press only 1,2,3 or 4 only ")
            Console.ReadLine()
        End If

        Console.WriteLine("ENTER SECOND NUMBER")
        secondNumber = Console.ReadLine()

        If (choice = 1) Then
            result = firstNumber + secondNumber
            Console.WriteLine("SUM IS " & result.ToString)

        ElseIf (choice = 2) Then
            result = firstNumber - secondNumber
            Console.WriteLine("DIFFERENCE IS " & result.ToString)

        ElseIf (choice = 3) Then
            result = firstNumber * secondNumber
            Console.WriteLine("PRODUCT IS " & result.ToString)

        ElseIf (choice = 4) Then
            result = firstNumber / secondNumber
            If (secondNumber = 0) Then
                Console.WriteLine("Error! cannot be divided by 0")
            Else
                Console.WriteLine(" fraction is " & result.ToString)
                Console.WriteLine("invalid choice! press only 1,2,3 or 4 only ")
            End If

            Console.ReadLine()

        End If
        Console.ReadLine()





    End Sub

End Module
