Module Module1

    Sub Main()
        Dim y2, y1, x2, x1, Z, A, slope As Double
        Console.WriteLine("THIS SOFTWARE CALCULATE SLOPE OF A NUMBER")
        Console.WriteLine("ENTER VALUE FOR FIRST Y")
        y2 = Console.ReadLine()
        Console.WriteLine("ENTER VALUE FOR SECOND Y")
        y1 = Console.ReadLine()
        Console.WriteLine("ENTER VALUE FOR FIRST X")
        x2 = Console.ReadLine()
        Console.WriteLine("ENTER VALUE FOR SECOND X")
        x1 = Console.ReadLine()

        Z = y2 - y1
        A = x2 - x1
        slope = Z / A
        Console.WriteLine("THE RESULT FOR SLOPE IS " + slope.ToString)

        Console.ReadLine()



    End Sub

End Module
