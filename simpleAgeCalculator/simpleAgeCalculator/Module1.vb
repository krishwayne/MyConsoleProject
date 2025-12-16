Module Module1

    Sub Main()
        Dim currentDay, currentMonth, currentYear As Integer
        Dim birthDay, birthMonth, birthYear As Integer
        Dim resultDay, resultMonth, resultYear As Integer
        'Dim todaysDate As String

        Console.WriteLine("AGE CALCULATOR")
        Console.WriteLine("---------------------------------")
        'todaysDate=Date.Now

        currentDay = Date.Now.Day
        currentMonth = Date.Now.Month
        currentYear = Date.Now.Year

        Console.WriteLine("today is: " & currentDay.ToString & "/" & currentMonth.ToString & "/" & currentYear.ToString)
        Console.WriteLine("------------------------------------")

        Console.WriteLine("ENTER YOUR BIRTH DAY")
        birthDay = Console.ReadLine()
        Console.WriteLine("------------------------------------")
        Console.WriteLine("ENTER YOUR BIRTH MONTH")
        birthMonth = Console.ReadLine()
        Console.WriteLine("------------------------------------")
        Console.WriteLine("ENTER YOUR BIRTH YEAR")
        birthYear = Console.ReadLine()
        Console.WriteLine("------------------------------------")

        'resultYear = currentYear - birthYear
        If (birthMonth = currentMonth) And (birthDay < currentDay) Then
            resultYear = currentYear - birthYear - 1
        End If

        Console.WriteLine("AGE IS:" & resultYear.ToString & "YEAR")

        'resultMonth=currentMonth - birthMonth
        If (birthMonth = currentMonth) And (birthDay < currentDay) Then
            resultDay = currentYear - birthYear - 1
        End If
        Console.WriteLine("AGE IS:" & resultDay.ToString & "Month")



        Console.ReadLine()


    End Sub

End Module
