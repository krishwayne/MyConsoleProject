Module Module1

    Sub Main()
        Dim courseCode, courseTitle, unit, score, gradePoint, scorePoint, totalUnit, totalScorePoint As Double
        Console.WriteLine("THIS SOFTWARE TO CALCULATE GRADE POINT")
        Console.WriteLine("------------------------------------------")

        Console.WriteLine("ENTER 101 FOR SWD")
        Console.WriteLine("ENTER 102 FOR DA")
        Console.WriteLine("ENTER 103 FOR NT")
        Console.WriteLine("ENTER 104 FOR WAD")
        Console.WriteLine("ENTER 105 FOR MAD")
        Console.WriteLine("ENTER 106 FOR UIUX")
        Console.WriteLine("------------------------------------------")
        Console.WriteLine("ENTER COURSE CODE")
        courseCode = Console.ReadLine()
        If (courseCode > 106) Then
            Console.WriteLine("INVALID CODE !! ")
            Console.WriteLine("ENTER COURSE CODE AGAIN")
        End If
        Console.WriteLine("------------------------------------------")
        If (courseCode < 106) Then

        End If
        Console.WriteLine("ENTER 1 FOR SOFTWARE DEVELOPMENT")
        Console.WriteLine("ENTER 2 FOR DATA ANALYSIS")
        Console.WriteLine("ENTER 3 FOR NETWORKING")
        Console.WriteLine("ENTER 4 FOR WEB APP DEVELOPMENT")
        Console.WriteLine("ENTER 5 FOR MOBILE APP DEVELOPMENT")
        Console.WriteLine("ENTER 6 FOR UIUX")
        Console.WriteLine("ENTER COURSE TITLE")
        courseTitle = Console.ReadLine()
        Console.WriteLine("-------------------------------------------")
        If (courseTitle > 6) Then
            Console.WriteLine("INVALID CODE")
            Console.WriteLine("ENTER COURSE TITLE AGAIN")
        End If

        If (courseTitle < 6) Then
        End If
        Console.WriteLine("ENTER UNIT")
        unit = Console.ReadLine()
        Console.WriteLine("ENTER SCORE(0-100)")
        score = Console.ReadLine()

        If (score >= 95) Then
            Console.WriteLine("gradePoint = 4.00")
        ElseIf (score >= 70) Then
            Console.WriteLine("gradepoint = 3.50")
        ElseIf (score >= 60) Then
            Console.WriteLine("gradePoint = 3.00")
        ElseIf (score >= 50) Then
            Console.WriteLine("gradePoint = 2.50")
        ElseIf (score >= 40) Then
            Console.WriteLine("gradePoint = 2.00")
        ElseIf (score <= 40) Then
            Console.WriteLine("gradepoint =1.99")

        End If
        Console.WriteLine("ENTER VALUE FOR TOTAL SCORE POINT")
        Console.ReadLine()
        Console.WriteLine("ENTER VALUE FOR TOTAL UNIT")
        Console.ReadLine()

        gradePoint = totalScorePoint / totalUnit
        Console.WriteLine("GRADEPOINT IS " & gradePoint.ToString)


        scorePoint = Console.ReadLine()


    End Sub

End Module
