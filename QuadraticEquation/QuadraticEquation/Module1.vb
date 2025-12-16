Module Module1

    Sub Main()
        Dim b, a, c, d, e, f, g, h1, h2, i, x1, x2 As Double
        Console.WriteLine("THIS SOFTWARE CALCULATE QUADRATIC EQUATION USING ALMIGHTY FORMULAE")
        Console.WriteLine("ENTER VALUE FOR B")
        b = Console.ReadLine
        Console.WriteLine("ENTER VALUE FOR A")
        a = Console.ReadLine
        Console.WriteLine("ENTER VALUE FOR C")
        c = Console.ReadLine
        d = b * b
        e = 4 * a * c
        f = d - e
        g = Math.Sqrt(f)
        h1 = -b + g
        h2 = -b - g
        i = 2 * a
        x1 = h1 / i
        x2 = h2 / i
        Console.WriteLine("x1 is" + x1.ToString)
        Console.WriteLine("x2 is" + x2.ToString)

        Console.ReadLine()



    End Sub

End Module