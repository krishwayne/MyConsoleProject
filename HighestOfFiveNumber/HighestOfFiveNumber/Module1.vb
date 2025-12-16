Module Module1

    Sub Main()
        Dim firstNumber, secondNumber, thirdNumber, fourthNumber, fifthNumber As Double
        Console.WriteLine("SOFTWARE TO FIND HIGHEST OF FIVE NUMBERS")
        Console.WriteLine("------------------------------------------")
        Console.WriteLine("ENTER YOUR FIRST NUMBER")
        firstNumber = Console.ReadLine()
        Console.WriteLine("------------------------------------------")
        Console.WriteLine("ENTER YOUR SECOND NUMBER")
        secondNumber = Console.ReadLine()
        Console.WriteLine("------------------------------------------")
        Console.WriteLine("ENTER VALUE FOR THIRD NUMBER")
        thirdNumber = Console.ReadLine()
        Console.WriteLine("------------------------------------------")
        Console.WriteLine("ENTER YOUR FOURTH NUMBER")
        fourthNumber = Console.ReadLine()
        Console.WriteLine("------------------------------------------")
        Console.WriteLine("ENTER YOUR FIFTH NUMBER")
        fifthNumber = Console.ReadLine()
        Console.WriteLine("------------------------------------------")

        If (firstNumber > secondNumber) And (firstNumber > thirdNumber) And (firstNumber > fourthNumber) And (firstNumber > fifthNumber) Then
            Console.WriteLine(firstNumber.ToString & " Is the highest number")

        ElseIf (secondNumber > firstNumber) And (secondNumber > thirdNumber) And (secondNumber > fourthNumber) And (secondNumber > fifthNumber) Then
            Console.WriteLine(secondNumber.ToString & " Is the highest number")

        ElseIf (thirdNumber > firstNumber) And (thirdNumber > secondNumber) And (thirdNumber > fourthNumber) And (thirdNumber > fifthNumber) Then
            Console.WriteLine(thirdNumber.ToString & " is the highest number")

        ElseIf (fourthNumber > firstNumber) And (fourthNumber > secondNumber) And (fourthNumber > thirdNumber) And (fourthNumber > fifthNumber) Then
            Console.WriteLine(fourthNumber.ToString & " is the highest number")

        ElseIf (fifthNumber > firstNumber) And (fifthNumber > secondNumber) And (fifthNumber > thirdNumber) And (fifthNumber > fourthNumber) Then
            Console.WriteLine(fifthNumber.ToString & " is the highest number")
        Else
            Console.WriteLine("All NUMBERS ARE THE SAME")
        End If
        Console.ReadLine()







    End Sub

End Module
