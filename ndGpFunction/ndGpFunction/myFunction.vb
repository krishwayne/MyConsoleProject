Module myFunction

    Function gradePoint(ByVal score As Double, ByVal courseUnit As Double)
        Dim gp As Double
        If (score > 100) Or (score < 0) Then
            Console.WriteLine("INVALID INPUT!! ENTER SCORE FROM 0-100")
            Console.ReadLine()
        Else

            If ((score >= 75)) And ((score <= 100)) Then
                gp = 4.0 * courseUnit

            ElseIf ((score >= 70)) And ((score <= 74.9)) Then
                gp = 3.5 * courseUnit
            ElseIf ((score >= 60)) And ((score <= 69.9)) Then
                gp = 3.0 * courseUnit
            ElseIf ((score >= 50)) And ((score <= 59.9)) Then
                gp = 2.5 * courseUnit
            ElseIf ((score >= 40)) And ((score <= 49.9)) Then
                gp = 2.0 * courseUnit
            Else
                gp = 1.99 * courseUnit

            End If
        End If

        Return gp



    End Function

    Function gradeTitle(ByVal gradePoint As Double)
        Dim grade As String

        If ((gradePoint >= 3.5)) And ((gradePoint <= 4.0)) Then
            grade = "DISTINCTION"
        ElseIf ((gradePoint >= 3.0)) And ((gradePoint <= 3.5)) Then
            grade = "UPPER CLASS"
        ElseIf ((gradePoint >= 2.5)) And ((gradePoint <= 3.0)) Then
            grade = "LOWER CLASS"
        ElseIf ((gradePoint >= 2.0)) And ((gradePoint < 2.5)) Then
            grade = "PASS"
        Else
            grade = "FAIL"
        End If

        Return grade

    End Function

End Module
