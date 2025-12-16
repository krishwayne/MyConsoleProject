Module Module1

    Sub Main()

        Dim mass, velocity, a, b, c, kineticEnergy As Double
        Console.WriteLine("THIS SOFTWARE CALCULATE KINETIC ENERGY")

        Console.WriteLine("ENTER VALUE FOR MASS")
        mass = Console.ReadLine()

        Console.WriteLine("ENTER VALUE FOR VELOCITY")
        velocity = Console.ReadLine()

        a = velocity * velocity
        b = mass * a
        C = 1 / 2 * b
        kineticEnergy = c
        Console.WriteLine("KINETIC ENERGY IS " + kineticEnergy.ToString)


        Console.ReadLine()

    End Sub

End Module
