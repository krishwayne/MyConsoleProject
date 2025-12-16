Module Module1

    Sub Main()
        Dim choice, com111, com112, com113, com114, com115, GNS101, GNS111, MTH111,com121,com122,com123, com124, com125, com126, GNS121, GNS102, eed126, gns228, As Double
        Dim gpcom111, gpcom112, gpcom113, gpcom114, gpcom115, gpgns101, gpgns111, gpmth111, totalpoint, totalUnit, gpcom121, gpcom122, gpcom123, gpcom124, gpcom125, gpcom126, gpgns121, gpgns102, gpeed126, gpgns228, gP As Double
        Dim grade As String

        Console.WriteLine("MAPOLY NATIONAL DIPLOMA (ND) GRADE POINT CALCULATOR")
        Console.WriteLine("___________________________________________________")
        Console.ReadLine()

        Console.WriteLine("PRESS 1 - FOR NATIONAL DIPLOMA RESULT (ND1)")
        Console.WriteLine("PRESS 2 - FOR NATIONAL DIPLOMA RESULT (ND2)")
        Console.WriteLine("ENTER YOUR CHOICE")
        Console.WriteLine("------------------------------------------")
        choice = Console.ReadLine()



        If (choice = 1) Then
            Console.WriteLine("NATIONAL DIPLOMA (ND1)")
            Console.WriteLine("_______________________")

        ElseIf (choice = 2) Then
            Console.WriteLine("NATIONAL DIPLOMA (ND2)")
        Else
            Console.Write("INVALID CODE !!!")
        End If

        Console.WriteLine("PRESS 1 - FOR  FIRST SEMESTER  RESULT (ND1)")
        Console.WriteLine("PRESS 2 - FOR SECOND SEMESTER  RESULT (ND1)")
        Console.WriteLine("ENTER CHOICE")
        choice = Console.ReadLine()

        If (choice = 1) Then
            Console.WriteLine(" FIRST SEMESTER NATIONAL DIPLOMA RESULT (ND1)")

            Console.WriteLine("ENTER VALUE FOR INTRODUCTION TO COMPUTING (COM111  3UNITS )")
            com111 = Console.ReadLine()

            Console.WriteLine("--------------------------------------")
            Console.WriteLine("ENTER VALUE FOR INTRODUCTION TO DIGITAL ELECTONICS  (COM112 3UNITS)")
            com112 = Console.ReadLine()

            Console.WriteLine("--------------------------------------")
            Console.WriteLine("ENTER VALUE FOR INTRODUCTION TO PROGRAMMING (COM113    3UNITS)")
            com113 = Console.ReadLine()

            Console.WriteLine("--------------------------------------")
            Console.WriteLine("ENTER VALUE FOR INTRODUCTION TO STATISTIC IN COMPUTING(COM114  2UNITS )")
            com114 = Console.ReadLine()

            Console.WriteLine("--------------------------------------")
            Console.WriteLine("ENTER VALUE FOR INTRODUCTION TO COMPUTER APPLICATION PROCESS (COM115  3UNITS)")
            com115 = Console.ReadLine()

            Console.WriteLine("--------------------------------------")
            Console.WriteLine("ENTER VALUE FOR USE OF ENGLISH LANGUAGE (GNS101  2UNITS)")
            GNS101 = Console.ReadLine()

            Console.WriteLine("--------------------------------------")
            Console.WriteLine("ENTER VALUE FOR CITIZENSHIP EDUCATE  (GNS111  2UNITS)")
            GNS111 = Console.ReadLine()

            Console.WriteLine("--------------------------------------")
            Console.WriteLine("ENTER VALUE FOR LOGICAL/LENEAR ALGIBRAL (MTH11  2UNITS)")
            MTH111 = Console.ReadLine()



            If ((com111 >= 75) And (com111 <= 100)) Then
                gpcom111 = 4.0 * 3
            ElseIf ((com111 >= 70) And (com111 <= 74.9)) Then
                gpcom111 = 3.5 * 3
            ElseIf ((com111 >= 60) And (com111 <= 69.9)) Then
                gpcom111 = 3.0 * 3
            ElseIf ((com111 >= 50) And (com111 <= 59.9)) Then
                gpcom111 = 2.5 * 3
            ElseIf ((com111 >= 40) And (com111 <= 49.9)) Then
                gpcom111 = 2.0 * 3
            Else
                gpcom111 = 1.99 * 3


            End If

            If ((com112 >= 75) And (com112 <= 100)) Then
                gpcom112 = 4.0 * 3
            ElseIf ((com112 >= 70) And (com112 <= 74.9)) Then
                gpcom112 = 3.5 * 3
            ElseIf ((com112 >= 60) And (com112 <= 69.9)) Then
                gpcom112 = 3.0 * 3
            ElseIf ((com112 >= 50) And (com112 <= 59.9)) Then
                gpcom112 = 2.5 * 3
            ElseIf ((com112 >= 40) And (com112 <= 49.9)) Then
                gpcom112 = 2.0 * 3
            Else
                gpcom112 = 1.99 * 3


            End If

            If ((com113 >= 75) And (com113 <= 100)) Then
                gpcom113 = 4.0 * 3
            ElseIf ((com113 >= 70) And (com113 <= 74.9)) Then
                gpcom113 = 3.5 * 3
            ElseIf ((com113 >= 60) And (com113 <= 69.9)) Then
                gpcom113 = 3.0 * 3
            ElseIf ((com113 >= 50) And (com113 <= 59.9)) Then
                gpcom113 = 2.5 * 3
            ElseIf ((com113 >= 40) And (com113 <= 49.9)) Then
                gpcom113 = 2.0 * 3
            Else
                gpcom113 = 1.99 * 3

            End If

            If ((com114 >= 75) And (com114 <= 100)) Then
                gpcom114 = 4.0 * 2
            ElseIf ((com114 >= 70) And (com114 <= 74.9)) Then
                gpcom114 = 3.5 * 2
            ElseIf ((com114 >= 60) And (com114 <= 69.9)) Then
                gpcom114 = 3.0 * 2
            ElseIf ((com114 >= 50) And (com114 <= 59.9)) Then
                gpcom114 = 2.5 * 2
            ElseIf ((com114 >= 40) And (com114 <= 49.9)) Then
                gpcom114 = 2.0 * 2
            Else
                gpcom114 = 1.99 * 2
            End If

            If ((com115 >= 75) And (com115 <= 100)) Then
                gpcom115 = 4.0 * 3
            ElseIf ((com115 >= 70) And (com115 <= 74.9)) Then
                gpcom115 = 3.5 * 3
            ElseIf ((com115 >= 60) And (com115 <= 69.9)) Then
                gpcom115 = 3.0 * 3
            ElseIf ((com115 >= 50) And (com115 <= 59.9)) Then
                gpcom115 = 2.5 * 3
            ElseIf ((com115 >= 40) And (com115 <= 49.9)) Then
                gpcom115 = 2.0 * 3
            Else
                gpcom115 = 1.99 * 3
            End If

            If ((GNS101 >= 75) And (GNS101 <= 100)) Then
                gpgns101 = 4.0 * 2
            ElseIf ((GNS101 >= 70) And (GNS101 <= 74.9)) Then
                gpgns101 = 3.5 * 2
            ElseIf ((GNS101 >= 60) And (GNS101 <= 69.9)) Then
                gpgns101 = 3.0 * 2
            ElseIf ((GNS101 >= 50) And (GNS101 <= 59.9)) Then
                gpgns101 = 2.5 * 2
            ElseIf ((GNS101 >= 40) And (GNS101 <= 49.9)) Then
                gpgns101 = 2.0 * 2
            Else
                gpgns101 = 1.99 * 2

            End If

            If ((GNS111 >= 75) And (GNS111 <= 100)) Then
                gpgns111 = 4.0 * 2
            ElseIf ((GNS111 >= 70) And (GNS111 <= 74.9)) Then
                gpgns111 = 3.5 * 2
            ElseIf ((GNS111 >= 60) And (GNS111 <= 69.9)) Then
                gpgns111 = 3.0 * 2
            ElseIf ((GNS111 >= 50) And (GNS111 <= 59.9)) Then
                gpgns111 = 2.5 * 2
            ElseIf ((GNS111 >= 40) And (GNS111 <= 49.9)) Then
                gpgns111 = 2.0 * 2
            Else
                gpgns111 = 1.99 * 2

            End If

            If ((MTH111 >= 75) And (MTH111 <= 100)) Then
                gpmth111 = 4.0 * 2
            ElseIf ((MTH111 >= 70) And (MTH111 <= 74.9)) Then
                gpmth111 = 3.5 * 2
            ElseIf ((MTH111 >= 60) And (MTH111 <= 69.9)) Then
                gpmth111 = 3.0 * 2
            ElseIf ((MTH111 >= 50) And (MTH111 <= 59.9)) Then
                gpmth111 = 2.5 * 2
            ElseIf ((MTH111 >= 40) And (MTH111 <= 49.9)) Then
                gpmth111 = 2.0 * 2
            Else
                gpmth111 = 1.99 * 2

            End If
            totalUnit = 20
            totalpoint = gpcom111 + gpcom112 + gpcom113 + gpcom114 + gpcom115 + gpgns101 + gpgns111 + gpmth111
            gP = totalpoint / totalUnit

            If ((gP >= 3.5) And (gP <= 4.0)) Then
                grade = "distintion"
            ElseIf ((gP >= 3.0) And (gP <= 3.49)) Then
                grade = "upper credit"
            ElseIf ((gP >= 2.5) And (gP <= 2.99)) Then
                grade = "lower credit"
            ElseIf ((gP >= 2.0) And (gP <= 2.49)) Then
                grade = "pass"
            Else
                grade = "carry over"
            End If


        ElseIf (choice = 2) Then


        Else
            Console.WriteLine("INVALID CODE !!!")
            Console.ReadLine()

                End If








        Console.WriteLine("SECOND SEMESTER NATIONAL DIPLOMA RESULT (ND1)")

        Console.WriteLine("ENTER SCORE FOR PROGRAMMING USING C (COM121  3UNITS )")
        com121 = Console.ReadLine()

        Console.WriteLine("--------------------------------------")
        Console.WriteLine("ENTER VALUE FOR INTRODUCTION TO DIGITAL ELECTONICS  (COM112 3UNITS)")
        com122 = Console.ReadLine()

        Console.WriteLine("--------------------------------------")
        Console.WriteLine("ENTER VALUE FOR INTRODUCTION TO PROGRAMMING (COM113    3UNITS)")
        com113 = Console.ReadLine()

        Console.WriteLine("--------------------------------------")
        Console.WriteLine("ENTER VALUE FOR INTRODUCTION TO STATISTIC IN COMPUTING(COM114  2UNITS )")
        com114 = Console.ReadLine()

        Console.WriteLine("--------------------------------------")
        Console.WriteLine("ENTER VALUE FOR INTRODUCTION TO COMPUTER APPLICATION PROCESS (COM115  3UNITS)")
        com115 = Console.ReadLine()

        Console.WriteLine("--------------------------------------")
        Console.WriteLine("ENTER VALUE FOR USE OF ENGLISH LANGUAGE (GNS101  2UNITS)")
        GNS101 = Console.ReadLine()

        Console.WriteLine("--------------------------------------")
        Console.WriteLine("ENTER VALUE FOR CITIZENSHIP EDUCATE  (GNS111  2UNITS)")
        GNS111 = Console.ReadLine()

        Console.WriteLine("--------------------------------------")
        Console.WriteLine("ENTER VALUE FOR LOGICAL/LENEAR ALGIBRAL (MTH11  2UNITS)")
        MTH111 = Console.ReadLine()


        If ((com121 >= 75) And (com121 <= 100)) Then
            gpcom121 = 4.0 * 3
        ElseIf ((com121 >= 70) And (com121 <= 74.9)) Then
            gpcom121 = 3.5 * 3
        ElseIf ((com121 >= 60) And (com121 <= 69.9)) Then
            gpcom121 = 3.0 * 3
        ElseIf ((com121 >= 50) And (com121 <= 59.9)) Then
            gpcom121 = 2.5 * 3
        ElseIf ((com121 >= 40) And (com121 <= 49.9)) Then
            gpcom121 = 2.0 * 3
        Else
            gpcom121 = 1.99 * 3


            End
            If ((com122 >= 75) And (com122 <= 100)) Then
                gpcom121 = 4.0 * 3
            ElseIf ((com121 >= 70) And (com122 <= 74.9)) Then
                gpcom122 = 3.5 * 3
            ElseIf ((com121 >= 60) And (com122 <= 69.9)) Then
                gpcom122 = 3.0 * 3
            ElseIf ((com121 >= 50) And (com122 <= 59.9)) Then
                gpcom122 = 2.5 * 3
            ElseIf ((com121 >= 40) And (com122 <= 49.9)) Then
                gpcom122 = 2.0 * 3
            Else
                gpcom122 = 1.99 * 3


            End If



            If ((com123 >= 75) And (com123 <= 100)) Then
                gpcom123 = 4.0 * 3
            ElseIf ((com123 >= 70) And (com123 <= 74.9)) Then
                gpcom123 = 3.5 * 3
            ElseIf ((com123 >= 60) And (com123 <= 69.9)) Then
                gpcom123 = 3.0 * 3
            ElseIf ((com123 >= 50) And (com123 <= 59.9)) Then
                gpcom123 = 2.5 * 3
            ElseIf ((com123 >= 40) And (com123 <= 49.9)) Then
                gpcom123 = 2.0 * 3
            Else
                gpcom123 = 1.99 * 3


            End If

            If ((com124 >= 75) And (com124 <= 100)) Then
                gpcom124 = 4.0 * 3
            ElseIf ((com124 >= 70) And (com124 <= 74.9)) Then
                gpcom124 = 3.5 * 3
            ElseIf ((com124 >= 60) And (com124 <= 69.9)) Then
                gpcom124 = 3.0 * 3
            ElseIf ((com124 >= 50) And (com124 <= 59.9)) Then
                gpcom124 = 2.5 * 3
            ElseIf ((com124 >= 40) And (com124 <= 49.9)) Then
                gpcom124 = 2.0 * 3
            Else
                gpcom124 = 1.99 * 3

            End If

            If ((com125 >= 75) And (com125 <= 100)) Then
                gpcom125 = 4.0 * 2
            ElseIf ((com125 >= 70) And (com125 <= 74.9)) Then
                gpcom125 = 3.5 * 2
            ElseIf ((com125 >= 60) And (com125 <= 69.9)) Then
                gpcom125 = 3.0 * 2
            ElseIf ((com125 >= 50) And (com125 <= 59.9)) Then
                gpcom125 = 2.5 * 2
            ElseIf ((com125 >= 40) And (com125 <= 49.9)) Then
                gpcom125 = 2.0 * 2
            Else
                gpcom125 = 1.99 * 2
            End If

            If ((com126 >= 75) And (com126 <= 100)) Then
                gpcom126 = 4.0 * 3
            ElseIf ((com126 >= 70) And (com126 <= 74.9)) Then
                gpcom126 = 3.5 * 3
            ElseIf ((com126 >= 60) And (com126 <= 69.9)) Then
                gpcom126 = 3.0 * 3
            ElseIf ((com126 >= 50) And (com126 <= 59.9)) Then
                gpcom126 = 2.5 * 3
            ElseIf ((com126 >= 40) And (com126 <= 49.9)) Then
                gpcom126 = 2.0 * 3
            Else
                gpcom126 = 1.99 * 3
            End If

            If ((GNS121 >= 75) And (GNS121 <= 100)) Then
                gpgns121 = 4.0 * 2
            ElseIf ((GNS121 >= 70) And (GNS121 <= 74.9)) Then
                gpgns121 = 3.5 * 2
            ElseIf ((GNS121 >= 60) And (GNS121 <= 69.9)) Then
                gpgns121 = 3.0 * 2
            ElseIf ((GNS121 >= 50) And (GNS121 <= 59.9)) Then
                gpgns121 = 2.5 * 2
            ElseIf ((GNS121 >= 40) And (GNS121 <= 49.9)) Then
                gpgns121 = 2.0 * 2
            Else
                gpgns121 = 1.99 * 2

            End If

            If ((GNS102 >= 75) And (GNS102 <= 100)) Then
                gpgns102 = 4.0 * 2
            ElseIf ((GNS102 >= 70) And (GNS102 <= 74.9)) Then
                gpgns102 = 3.5 * 2
            ElseIf ((GNS102 >= 60) And (GNS102 <= 69.9)) Then
                gpgns102 = 3.0 * 2
            ElseIf ((GNS102 >= 50) And (GNS102 <= 59.9)) Then
                gpgns102 = 2.5 * 2
            ElseIf ((GNS102 >= 40) And (GNS102 <= 49.9)) Then
                gpgns102 = 2.0 * 2
            Else
                gpgns102 = 1.99 * 2

            End If

            If ((eed126 >= 75) And (eed126 <= 100)) Then
                gpeed126 = 4.0 * 2
            ElseIf ((eed126 >= 70) And (eed126 <= 74.9)) Then
                gpeed126 = 3.5 * 2
            ElseIf ((eed126 >= 60) And (eed126 <= 69.9)) Then
                gpeed126 = 3.0 * 2
            ElseIf ((eed126 >= 50) And (eed126 <= 59.9)) Then
                gpeed126 = 2.5 * 2
            ElseIf ((eed126 >= 40) And (eed126 <= 49.9)) Then
                gpeed126 = 2.0 * 2
            Else
                gpeed126 = 1.99 * 2

            End If
            If ((gns228 >= 75) And (gns228 <= 100)) Then
                gpgns228 = 4.0 * 2
            ElseIf ((gns228 >= 70) And (gns228 <= 74.9)) Then
                gpgns228 = 3.5 * 2
            ElseIf ((gns228 >= 60) And (gns228 <= 69.9)) Then
                gpgns228 = 3.0 * 2
            ElseIf ((gns228 >= 50) And (gns228 <= 59.9)) Then
                gpgns228 = 2.5 * 2
            ElseIf ((gns228 >= 40) And (gns228 <= 49.9)) Then
                gpgns228 = 2.0 * 2
            Else
                gpgns228 = 1.99 * 2
            End If

            totalUnit = 20
            totalpoint = gpcom121 + gpcom122 + gpcom123 + gpcom124 + gpcom125 + gpcom126 + gpgns121 + gpgns102 + gpeed126 + gpgns228
            gP = totalpoint / totalUnit

            If ((gP >= 3.5) And (gP <= 4.0)) Then
                grade = "distintion"
            ElseIf ((gP >= 3.0) And (gP <= 3.49)) Then
                grade = "upper credit"
            ElseIf ((gP >= 2.5) And (gP <= 2.99)) Then
                grade = "lower credit"
            ElseIf ((gP >= 2.0) And (gP <= 2.49)) Then
                grade = "pass"
            Else
                grade = "carry over"
            End If

            Console.WriteLine("___________________________________________")
            Console.ReadLine()


            Console.WriteLine("TOTAL SCORE IS " & totalpoint.ToString)
            Console.WriteLine("your total gp is " & Math.Round(gP, 2).ToString)
            Console.WriteLine("your grade is " & grade.ToString)






            Console.WriteLine("-------------------------------------------")

            Console.ReadLine()
    End Sub

End Module
