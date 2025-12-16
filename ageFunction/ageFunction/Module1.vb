Module Module1

    Sub Main()
        Console.WriteLine("AGE CALCULATOR (YEARS, MONTHS, DAYS)")
        Console.WriteLine("------------------------------------")
        Console.Writeline("ENTER DATE OF BIRTH dob (DD/MM/YYYY)")

        Dim dobInput As String =
            Console.ReadLine()
        Dim dob As Date

        'Force VB to read exactly DD/MM/YYYY
        Try

            dob = Date.ParseExact(dobInput, "dd/MM/yyyy", Globalization.CultureInfo.InvariantCulture)
        Catch ex As Exception
            Console.WriteLine("Invalid Data Format! Please enter DD/MM/YYYY.")
            Console.ReadLine()
            Return
            End
        End Try

        If dob > Date.Today Then
            Console.WriteLine("Data of Birth cannot be in the future")
            Console.ReadLine()
            Return
        End If

        Dim result As String = calculateAge(dob)

        Console.WriteLine()
        Console.WriteLine(result)
        Console.WriteLine()

        Console.WriteLine("Press ENTER to exit...")
        Console.ReadLine()

    End Sub

End Module
