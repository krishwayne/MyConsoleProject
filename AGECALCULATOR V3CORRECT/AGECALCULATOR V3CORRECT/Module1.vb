Module Module1

    Sub Main()
        Dim currentDay, currentMonth, currentYear As Integer
        Dim birthDay, birthMonth, birthYear, years, months, days As Integer
        ' Dim todayDate As Date as string

        Dim dateofBirth As New Date
        Dim validDate As Boolean
        Dim repeat As String
        repeat = "Y"
        Do Until (repeat = "N") Or (repeat = "n")

            Console.WriteLine("AGE CALCULATOR")
            Console.WriteLine("==========================================================")
            'todaysDate=Date.NoW

            currentDay = Date.Now.Day
            currentMonth = Date.Now.Month
            currentYear = Date.Now.Year

            Console.WriteLine("TODAY'S DATE: " & currentDay.ToString & "/" & currentMonth.ToString & "/" & currentYear.ToString)

            Console.WriteLine("ENTER YOUR BIRTHDAY : ")
            birthDay = Console.ReadLine()
            If ((birthDay > 31) Or (birthDay < 1)) Then
                Console.WriteLine("ERROR : DAY MUST BE BETTWEEN 1 AND 31")
                Console.ReadLine()
            ElseIf (birthDay < 31) Then
                Console.WriteLine("==========================================================")
                Console.WriteLine("ENTER YOUR BIRTHMONTH : ")
                birthMonth = Console.ReadLine()
                If ((birthMonth > 12) Or (birthMonth < 1)) Then
                    Console.WriteLine("ERROR : MONTH MUST BE BETTWEEN 1 AND 12")
                    Console.ReadLine()
                ElseIf ((birthMonth > 1) Or (birthMonth <= 12)) Then
                    Console.WriteLine("==========================================================")
                    Console.WriteLine("ENTER YOUR BIRTHYEAR: ")
                    birthYear = Console.ReadLine()

                End If
            End If


            If ((birthDay < 1) Or (birthDay > 31)) Then
                Console.WriteLine("ERROR : DAY MUST BE BETTWEEN 1 AND 31")
                Console.ReadLine()

            End If

            If ((birthMonth < 1) Or (birthMonth > 12)) Then
                Console.WriteLine("ERROR: MONTH MUST BE BETWEEN 1 AND 12")
                Console.ReadLine()
                Return
            End If

            If (birthYear.ToString().Length <> 4) Then
                Console.WriteLine("error! year must br 4 digit")
            End If
            validDate = True

            Try
                dateofBirth = New Date(birthYear, birthMonth, birthDay)

            Catch ex As Exception
                validDate = False
            End Try

            If validDate = False Then
                Console.WriteLine("ERROR: The birthYear entered is not valid!")
                Console.ReadLine()
                Return
            End If

            'today = Date.Today
            days = (Today.Day - dateofBirth.Day)
            months = (Today.Month - dateofBirth.Month)
            years = (Today.Year - dateofBirth.Year)

            If (days < 0) Then
                months -= 1
                days += Date.DaysInMonth(Today.Year, If(Today.Month = 1, 12, Today.Month - 1))
            End If

            If (months < 0) Then
                years -= 1
                months += 12
            End If

            If (birthYear < 2025) Then
                Console.WriteLine("Date of Birth: " & dateofBirth.ToString("dd-MM-yyyy"))
                Console.WriteLine()

                Console.WriteLine("Your Age is:" & years & " Years " & months & " Months " & days & " Days ")

            ElseIf (birthYear > 2025) Then
                Console.WriteLine("INVALID YEAR, YEAR CANNOT EXCEED CURRENT YEAR ")
            End If
           
            Console.WriteLine()
            Console.WriteLine("Do you want to calculate again? (ENTER Y FOR YES/ ENTER N FOR NO): ")
            repeat = Console.ReadLine()

        Loop
        Console.WriteLine()
        Console.WriteLine("THANK YOU FOR USING THIS CALCULATOR.")
        


        Console.ReadLine()

    End Sub

End Module
