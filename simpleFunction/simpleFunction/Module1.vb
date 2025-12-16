Module Module1

    Sub Main()
        Dim firstNumber, secondNumber, answer As Double
        Dim op As Integer

        Console.WriteLine("simple calculator")
        Console.WriteLine("ENTER FIRST NUMBER")
        firstNumber = Console.ReadLine()

        Console.WriteLine("FOR ADDITION PRESS 1")
        Console.WriteLine("FOR MULTIPLICATION PRESS 2")
        op = Console.ReadLine()
        Console.WriteLine("ENTER SECOND NUMBER")
        secondNumber = Console.ReadLine




        answer = myFunction.simpleCal(firstNumber, op, secondNumber)
        If (answer = 0) Then
            Console.WriteLine("ERROR!! KINDLY FOLLOW THE INSTRUCTIONS GIVEN")
        Else
            Console.WriteLine("result is " & answer)

        End If


        Console.ReadLine()








    End Sub

End Module
