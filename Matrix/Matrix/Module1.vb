Module Module1

      Main()
    Dim a, b, c, d, e, f, g, h, i, j, k, l, m, n, p, q, r, s, t, u, v, determinant As Double

        console.WriteLine("THIS SOFTWARE CALCULATE MATRIX OF DETERMINANT")
        onsole.WriteLine("ENTER VALUE FOR A")
        a = Console.ReadLine()

        Console.WriteLine("ENTER VALUE FOR B")
        b = Console.ReadLine()

        Console.WriteLine("ENTER VALUE FOR C")
        c = Console.ReadLine()

        Console.WriteLine("ENTER VALUE FOR D")
        d = Console.ReadLine()

        console.WriteLine("ENTER VALUE FOR E")
        e = Console.ReadLine()

        Console.WriteLine("ENTER VALUE FOR F ")
        f = Console.ReadLine()

        console.writeline("ENTER VALUE FOR G")
        g = console.readline()

        Console.WriteLine("ENTER VALUE FOR H")
        h = Console.ReadLine()

        Console.WriteLine("ENTER VALUE FOR I")
        i = Console.ReadLine()

        j = e * i
        k = f * h
        l = j - k
        m = d * i
        n = f * g
        p = m - n
        q = d * h
        r = e + g
        s = q - r
        t = a * l
        u = b * p
        v = c * s
        determinant = t - u + v
        console.WriteLine("THIS RESULT FOR DETERMINANT IS " + determinant.ToString)


        Console.ReadLine()







    End Sub

End Module
