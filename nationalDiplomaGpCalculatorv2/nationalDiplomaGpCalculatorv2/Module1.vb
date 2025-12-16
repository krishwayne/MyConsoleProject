Module Module1


    Sub Main()
        Dim com111, com112, com113, com114, com115, gns111, gns101, mth111, com121, com122, com123, com124, com125, com126, gns228, gns102, gns121, eed126 As Double
        Dim com211, com212, com213, com214, com215, com216, eed216, gns201, sws210, com221, com222, com223, com224, com225, com226, com229, gns202 As Double
        Dim gpcom111, gpcom112, gpcom113, gpcom114, gpcom115, gpgns101, gpgns111, gpmth111, gpcom121, gpcom122, gpcom123, gpcom124, gpcom125, gpcom126, gpgns228, gpgns102, gpgns121, gpeed126 As Double
        Dim gpcom211, gpcom212, gpcom213, gpcom214, gpcom215, gpcom216, gpeed216, gpgns201, gpsws210, gpcom221, gpcom222, gpcom223, gpcom224, gpcom225, gpcom226, gpcom229, gpgns202 As Double
        Dim choice, selectedChoice, totalUnit1, totalUnit2, totalUnit3, totalUnit4, totalScorePoint, gradePoint As Double
        Dim grade As String


        Console.WriteLine("MAPOLY - COMPUTER SCIENCE NATIONAL DIPLOMA CGPA CALCULATOR")
        Console.WriteLine("_________________________________________________")

        Console.WriteLine("PRESS 1 TO CALCULATE ND 1 GRADE POINT")
        Console.WriteLine("PRESS 2 TO CALCULATE ND 2 GRADE POINT")
        Console.WriteLine("----------------------------------------------------------")
        choice = Console.ReadLine()

        If (choice = 1) Then
            Console.WriteLine("ND1 Selected")
            Console.WriteLine("PRESS 1 TO CALCULATE ND 1 FIRST SEMESTER")
            Console.WriteLine("PRESS 2 TO CALCULATE ND 2 SECOND SEMESTER")
            Console.WriteLine("----------------------------------------------------------")
            selectedChoice = Console.ReadLine()
            Console.WriteLine()

            If (selectedChoice = 1) Then
                Console.WriteLine("FIRST SEMESTER ORDINARY NATIONAL DIPLOMA 1")
                Console.WriteLine("__________________________________________")
                Console.WriteLine("ENTER SCORE FOR INTRODUCTION TO COMPUTING (COM111  3-UNIT )")
                com111 = Console.ReadLine()

                Console.WriteLine("----------------------------------------------------------")

                Console.WriteLine("ENTER SCORE FOR INTRODUCTION TO DIGITAL ELECTRONICS (COM112  3-UNIT)")
                com112 = Console.ReadLine()
                Console.WriteLine("----------------------------------------------------------")

                Console.WriteLine("ENTER SCORE FOR INTRODUCTION TO PROGRAMMING (COM113  3-UNIT)")
                com113 = Console.ReadLine()
                Console.WriteLine("----------------------------------------------------------")

                Console.WriteLine("ENTER SCORE FOR  STATISTICS FOR COMPUTING (COM114   2-UNIT)")
                com114 = Console.ReadLine()
                Console.WriteLine("----------------------------------------------------------")

                Console.WriteLine("ENTER SCORE FOR COMPUTER APPLICATION PACAKAGES 1 (COM115 3-UNIT)")
                com115 = Console.ReadLine()
                Console.WriteLine("----------------------------------------------------------")

                Console.WriteLine("ENTER SCORE FOR USE OF ENGLISH LANGUAGE 1 (GNS101 2-UNIT)")
                gns101 = Console.ReadLine()
                Console.WriteLine("----------------------------------------------------------")

                Console.WriteLine("ENTER SCORE FOR CITIZENSHIP EDUCATION 1 (GNS111 2-UNIT)")
                gns111 = Console.ReadLine()
                Console.WriteLine("----------------------------------------------------------")

                Console.WriteLine("ENTER SCORE LOGIC AND LINEAR ALGEBRA FOR ( MTH111 2-UNIT)")
                mth111 = Console.ReadLine()
                Console.WriteLine("----------------------------------------------------------")

                If ((com111 > 100) Or (com112 > 100) Or (com113 > 100) Or (com114 > 100) Or (com115 > 100) Or (gns101 > 100) Or (gns111 > 100) Or (mth111 > 100)) Then
                    Console.WriteLine("error! score must not exceed 100")
                Else

                    If ((com111 >= 75) And (com111 <= 100)) Then
                        gpcom111 = 4 * 3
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
                        gpcom112 = 4 * 3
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
                        gpcom113 = 4 * 3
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
                        gpcom114 = 4 * 2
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
                        gpcom115 = 4 * 3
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


                    If ((gns101 >= 75) And (gns101 <= 100)) Then
                        gpgns101 = 4 * 2
                    ElseIf ((gns101 >= 70) And (gns101 <= 74.9)) Then
                        gpgns101 = 3.5 * 2
                    ElseIf ((gns101 >= 60) And (gns101 <= 69.9)) Then
                        gpgns101 = 3.0 * 2
                    ElseIf ((gns101 >= 50) And (gns101 <= 59.9)) Then
                        gpgns101 = 2.5 * 2
                    ElseIf ((gns101 >= 40) And (gns101 <= 49.9)) Then
                        gpgns101 = 2.0 * 2
                    Else
                        gpgns101 = 1.99 * 2

                    End If

                    If ((gns111 >= 75) And (gns111 <= 100)) Then
                        gpgns111 = 4 * 2
                    ElseIf ((gns111 >= 70) And (gns111 <= 74.9)) Then
                        gpgns111 = 3.5 * 2
                    ElseIf ((gns111 >= 60) And (gns111 <= 69.9)) Then
                        gpgns111 = 3.0 * 2
                    ElseIf ((gns111 >= 50) And (gns111 <= 59.9)) Then
                        gpgns111 = 2.5 * 2
                    ElseIf ((gns111 >= 40) And (gns111 <= 49.9)) Then
                        gpgns111 = 2.0 * 2
                    Else
                        gpgns111 = 1.99 * 2

                    End If


                    If ((mth111 >= 75) And (mth111 <= 100)) Then
                        gpmth111 = 4 * 2
                    ElseIf ((mth111 >= 70) And (mth111 <= 74.9)) Then
                        gpmth111 = 3.5 * 2
                    ElseIf ((mth111 >= 60) And (mth111 <= 69.9)) Then
                        gpmth111 = 3.0 * 2
                    ElseIf ((mth111 >= 50) And (mth111 <= 59.9)) Then
                        gpmth111 = 2.5 * 2
                    ElseIf ((mth111 >= 40) And (mth111 <= 49.9)) Then
                        gpmth111 = 2.0 * 2
                    Else
                        gpmth111 = 1.99 * 2

                    End If


                    totalUnit1 = 20
                    totalScorePoint = gpcom111 + gpcom112 + gpcom113 + gpcom114 + gpcom115 + gpgns101 + gpgns111 + gpmth111
                    gradePoint = totalScorePoint / totalUnit1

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
                End If


                Console.WriteLine("TOTAL SCORE IS " & totalScorePoint.ToString)
                Console.WriteLine("GRADE POINT IS " & Math.Round(gradePoint, 2))
                Console.WriteLine("GRADE " & grade.ToString)


            ElseIf (selectedChoice = 2) Then
                Console.WriteLine("SECOND SEMESTER ORDINIARY NATIONAL DIPLOMA 1")
                Console.WriteLine("____________________________________________")

                Console.WriteLine("ENTER SCORE FOR PROGRAMMING USING C LANGUAGE (COM121  3-UNIT)")
                com121 = Console.ReadLine()
                Console.WriteLine("-----------------------------------------------")

                Console.WriteLine("ENTER SCORE FOR INTRODUCTION TO COMPUTING (COM122  3-UNIT)")
                com122 = Console.ReadLine()
                If (com122 > 100) Then
                    Console.WriteLine("ERROR !! INPUT CORRECT SCORE !!")
                End If
                Console.ReadLine()
                Console.WriteLine("-----------------------------------------------")

                Console.WriteLine("ENTER SCORE FOR PROGRAMMING LANGUAGE USING JAVA 1 (COM123  3-UNIT)")
                com123 = Console.ReadLine()
                If (com123 > 100) Then
                    Console.WriteLine("ERROR !! INPUT CORRECT SCORE !!")
                End If
                Console.ReadLine()
                Console.WriteLine("-----------------------------------------------")

                Console.WriteLine("ENTER SCORE FOR DATA STRUCTURES AND ALGORITHMS (COM124  3-UNIT)")
                com124 = Console.ReadLine()
                If (com124 > 100) Then
                    Console.WriteLine("ERROR !! INPUT CORRECT SCORE !!")
                End If
                Console.ReadLine()
                Console.WriteLine("-----------------------------------------------")

                Console.WriteLine("ENTER SCORE FOR INTRODUCTION TO SYSTEM ANALYSIS AND DESIGN (COM125  3-UNIT)")
                com125 = Console.ReadLine()
                If (com125 > 100) Then
                    Console.WriteLine("ERROR !! INPUT CORRECT SCORE !!")
                End If
                Console.ReadLine()
                Console.WriteLine("-----------------------------------------------")

                Console.WriteLine("ENTER SCORE FOR PC UPGRADE AND MAINTENANCE  (COM126  3-UNIT)")
                com126 = Console.ReadLine()
                If (com126 > 100) Then
                    Console.WriteLine("ERROR !! INPUT CORRECT SCORE !!")
                End If
                Console.ReadLine()
                Console.WriteLine("-----------------------------------------------")

                Console.WriteLine("ENTER SCORE FOR RESEARCH METHODS (GNS228  2-UNIT)")
                gns228 = Console.ReadLine()
                If (gns228 > 100) Then
                    Console.WriteLine("ERROR !! INPUT CORRECT SCORE !!")
                End If
                Console.ReadLine()
                Console.WriteLine("-----------------------------------------------")

                Console.WriteLine("ENTER SCORE FOR PRACTICE OF ENTREPRENEURSHIP 1 (EED126  2-UNIT)")
                eed126 = Console.ReadLine()
                If (eed126 > 100) Then
                    Console.WriteLine("ERROR !! INPUT CORRECT SCORE !!")
                End If
                Console.ReadLine()
                Console.WriteLine("-----------------------------------------------")

                Console.WriteLine("ENTER SCORE FOR  COMMUNICATION IN ENGLISH (GNS102  2-UNIT)")
                gns102 = Console.ReadLine()
                If (gns102 > 100) Then
                    Console.WriteLine("ERROR !! INPUT CORRECT SCORE !!")
                End If
                Console.ReadLine()
                Console.WriteLine("-----------------------------------------------")

                Console.WriteLine("ENTER SCORE FOR CITIZENSHIP EDUCATION II (GNS121  2-UNIT)")
                gns121 = Console.ReadLine()
                If (gns121 > 100) Then
                    Console.WriteLine("ERROR !! INPUT CORRECT SCORE !!")
                End If
                Console.ReadLine()
                Console.WriteLine("-----------------------------------------------")

                If ((com121 >= 75) And (com121 <= 100)) Then
                    gpcom121 = 4 * 3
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


                End If

                If ((com122 >= 75) And (com122 <= 100)) Then
                    gpcom122 = 4 * 3
                ElseIf ((com122 >= 70) And (com122 <= 74.9)) Then
                    gpcom122 = 3.5 * 3
                ElseIf ((com122 >= 60) And (com122 <= 69.9)) Then
                    gpcom122 = 3.0 * 3
                ElseIf ((com122 >= 50) And (com122 <= 59.9)) Then
                    gpcom122 = 2.5 * 3
                ElseIf ((com122 >= 40) And (com122 <= 49.9)) Then
                    gpcom122 = 2.0 * 3
                Else
                    gpcom122 = 1.99 * 3
                End If

                If ((com123 >= 75) And (com123 <= 100)) Then
                    gpcom123 = 4 * 3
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
                    gpcom124 = 4 * 3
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
                    gpcom125 = 4 * 3
                ElseIf ((com125 >= 70) And (com125 <= 74.9)) Then
                    gpcom125 = 3.5 * 3
                ElseIf ((com125 >= 60) And (com125 <= 69.9)) Then
                    gpcom125 = 3.0 * 3
                ElseIf ((com125 >= 50) And (com125 <= 59.9)) Then
                    gpcom125 = 2.5 * 3
                ElseIf ((com125 >= 40) And (com125 <= 49.9)) Then
                    gpcom125 = 2.0 * 3
                Else
                    gpcom125 = 1.99 * 3
                End If

                If ((com126 >= 75) And (com126 <= 100)) Then
                    gpcom126 = 4 * 3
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

                If ((gns228 >= 75) And (gns228 <= 100)) Then
                    gpgns228 = 4 * 2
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

                If ((eed126 >= 75) And (eed126 <= 100)) Then
                    gpeed126 = 4 * 2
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

                If ((gns102 >= 75) And (gns102 <= 100)) Then
                    gpgns102 = 4 * 2
                ElseIf ((gns102 >= 70) And (gns102 <= 74.9)) Then
                    gpgns102 = 3.5 * 2
                ElseIf ((gns102 >= 60) And (gns102 <= 69.9)) Then
                    gpgns102 = 3.0 * 2
                ElseIf ((gns102 >= 50) And (gns102 <= 59.9)) Then
                    gpgns102 = 2.5 * 2
                ElseIf ((gns102 >= 40) And (gns102 <= 49.9)) Then
                    gpgns102 = 2.0 * 2
                Else
                    gpgns102 = 1.99 * 2

                End If

                If ((gns121 >= 75) And (gns121 <= 100)) Then
                    gpgns121 = 4 * 2
                ElseIf ((gns121 >= 70) And (gns121 <= 74.9)) Then
                    gpgns121 = 3.5 * 2
                ElseIf ((gns121 >= 60) And (gns121 <= 69.9)) Then
                    gpgns121 = 3.0 * 2
                ElseIf ((gns121 >= 50) And (gns121 <= 59.9)) Then
                    gpgns121 = 2.5 * 2
                ElseIf ((gns121 >= 40) And (gns121 <= 49.9)) Then
                    gpgns121 = 2.0 * 2
                Else
                    gpgns121 = 1.99 * 2

                End If



                totalUnit2 = 26
                totalScorePoint = gpcom121 + gpcom122 + gpcom123 + gpcom124 + gpcom125 + gpcom126 + gpgns228 + gpeed126 + gpgns102 + gpgns121
                gradePoint = totalScorePoint / totalUnit2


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

                Console.WriteLine("TOTAL SCORE IS " & totalScorePoint.ToString)
                Console.WriteLine("GRADE POINT IS " & Math.Round(gradePoint, 2))
                Console.WriteLine("GRADE " & grade.ToString)
            Else
                Console.WriteLine("INVALID SEMESTER CHOICE")
                Console.ReadLine()
            End If

            ElseIf (choice = 2) Then
                Console.WriteLine("ND2 Selected")
                Console.WriteLine("PRESS 1 TO CALCULATE FIRST SEMESTER (ND2)")
                Console.WriteLine("PRESS 2 TO CALCULATE SECOND SEMESTER (ND2)")
                Console.WriteLine("---------------------------------------------")
                selectedChoice = Console.ReadLine()
                Console.WriteLine()

                If (selectedChoice = 1) Then
                    Console.WriteLine("first semester nd2")
                    Console.WriteLine("ENTER SCORE FOR  PROGRAMMING LANGUAGE USING JAVA II (COM211 3-UNIT)")
                    com211 = Console.ReadLine()
                    If (com211 > 100) Then
                        Console.WriteLine("ERROR !! INPUT CORRECT SCORE !!")
                    End If
                    Console.ReadLine()
                    Console.ReadLine()
                    Console.WriteLine("------------------------------------------")

                    Console.WriteLine("ENTER SCORE FOR INTRODUCTION TO SYSTEMS PROGRAMMING (COM212  2-UNIT)")
                    com212 = Console.ReadLine()
                    If (com212 > 100) Then
                        Console.WriteLine("ERROR !! INPUT CORRECT SCORE !!")
                    End If

                    Console.ReadLine()
                    Console.WriteLine("------------------------------------------")

                    Console.WriteLine("ENTER SCORE FOR  UNIFIED MODELLING LANGUAGE  (COM213 3- UNIT)")
                    com213 = Console.ReadLine()
                    If (com213 > 100) Then
                        Console.WriteLine("ERROR !! INPUT CORRECT SCORE !!")
                    End If

                    Console.ReadLine()
                    Console.WriteLine("------------------------------------------")

                    Console.WriteLine("ENTER SCORE FOR  COMPUTER SYSTEM TROUBLESHOOTING (COM214  3-UNIT)")
                    com214 = Console.ReadLine()
                    If (com214 > 100) Then
                        Console.WriteLine("ERROR !! INPUT CORRECT SCORE !!")
                    End If
                    Console.ReadLine()
                    Console.WriteLine("------------------------------------------")

                    Console.WriteLine("ENTER SCORE FOR  CPMPUTER PACAKAGES II (COM215  3-UNIT)")
                    com215 = Console.ReadLine()
                    If (com215 > 100) Then
                        Console.WriteLine("ERROR !! INPUT CORRECT SCORE !!")
                    End If
                    Console.ReadLine()
                    Console.WriteLine("------------------------------------------")

                    Console.WriteLine("ENTER SCORE FOR STATISTICS FOR COMPUTING II(COM216 2 -UNIT)")
                    com216 = Console.ReadLine()
                    If (com216 > 100) Then
                        Console.WriteLine("ERROR !! INPUT CORRECT SCORE !!")
                    End If

                    Console.ReadLine()
                    Console.WriteLine("------------------------------------------")

                    Console.WriteLine("ENTER SCORE FOR PRACTICE OF ENTREPRENEUERSHIP (EED216 2-UNIT)")
                    eed216 = Console.ReadLine()
                    If (eed216 > 100) Then
                        Console.WriteLine("ERROR !! INPUT CORRECT SCORE !!")
                    End If

                    Console.ReadLine()
                    Console.WriteLine("------------------------------------------")

                    Console.WriteLine("ENTER SCORE FOR  USE OF ENGLISH (GNS201  2-UNIT)")
                    gns201 = Console.ReadLine()
                    If (gns201 > 100) Then
                        Console.WriteLine("ERROR !! INPUT CORRECT SCORE !!")
                    End If

                    Console.ReadLine()
                    Console.WriteLine("------------------------------------------")

                    Console.WriteLine("ENTER SCORE FOR  SUPERVISED INDUSTRIAL WORK EXPERIENCE (SWS210 4-UNIT)")
                    sws210 = Console.ReadLine()
                    If (sws210 > 100) Then
                        Console.WriteLine("ERROR !! INPUT CORRECT SCORE !!")
                    End If

                    Console.ReadLine()
                    Console.WriteLine("------------------------------------------")

                    If ((com211 >= 75) And (com211 <= 100)) Then
                        gpcom221 = 4.0 * 2
                    ElseIf ((com211 >= 70) And (com211 <= 74.9)) Then
                        gpcom211 = 3.5 * 2
                    ElseIf ((com211 >= 60) And (com211 <= 69.9)) Then
                        gpcom221 = 3.0 * 2
                    ElseIf ((com211 >= 50) And (com211 <= 59.9)) Then
                        gpcom221 = 2.5 * 2
                    ElseIf ((com211 >= 40) And (com211 <= 49.9)) Then
                        gpcom221 = 2.0 * 2
                    Else
                        gpcom221 = 1.99 * 2


                    End If

                    If ((com212 >= 75) And (com212 <= 100)) Then
                        gpcom212 = 4.0 * 2
                    ElseIf ((eed126 >= 70) And (com212 <= 74.9)) Then
                        gpcom212 = 3.5 * 2
                    ElseIf ((com212 >= 60) And (com212 <= 69.9)) Then
                        gpcom212 = 3.0 * 2
                    ElseIf ((com212 >= 50) And (com212 <= 59.9)) Then
                        gpcom212 = 2.5 * 2
                    ElseIf ((com212 >= 40) And (com212 <= 49.9)) Then
                        gpcom212 = 2.0 * 2
                    Else
                        gpcom212 = 1.99 * 2
                    End If

                    If ((com213 >= 75) And (com213 <= 100)) Then
                        gpcom213 = 4.0 * 3
                    ElseIf ((com213 >= 70) And (com213 <= 74.9)) Then
                        gpcom213 = 3.5 * 3
                    ElseIf ((com213 >= 60) And (com213 <= 69.9)) Then
                        gpcom213 = 3.0 * 3
                    ElseIf ((com213 >= 50) And (com213 <= 59.9)) Then
                        gpcom213 = 2.5 * 3
                    ElseIf ((com213 >= 40) And (com213 <= 49.9)) Then
                        gpcom213 = 2.0 * 3
                    Else
                        gpcom213 = 1.99 * 3
                    End If

                    If ((com214 >= 75) And (com214 <= 100)) Then
                        gpcom214 = 4.0 * 3
                    ElseIf ((com214 >= 70) And (com214 <= 74.9)) Then
                        gpcom214 = 3.5 * 3
                    ElseIf ((com214 >= 60) And (com214 <= 69.9)) Then
                        gpcom214 = 3.0 * 3
                    ElseIf ((com214 >= 50) And (com214 <= 59.9)) Then
                        gpcom214 = 2.5 * 3
                    ElseIf ((com214 >= 40) And (com214 <= 49.9)) Then
                        gpcom214 = 2.0 * 3
                    Else
                        gpcom214 = 1.99 * 3
                    End If

                    If ((com215 >= 75) And (com215 <= 100)) Then
                        gpcom215 = 4.0 * 3
                    ElseIf ((com215 >= 70) And (com215 <= 74.9)) Then
                        gpcom215 = 3.5 * 3
                    ElseIf ((com215 >= 60) And (com215 <= 69.9)) Then
                        gpcom215 = 3.0 * 3
                    ElseIf ((com215 >= 50) And (com215 <= 59.9)) Then
                        gpcom215 = 2.5 * 3
                    ElseIf ((com215 >= 40) And (com215 <= 49.9)) Then
                        gpcom215 = 2.0 * 3
                    Else
                        gpcom215 = 1.99 * 3
                    End If

                    If ((com216 >= 75) And (com216 <= 100)) Then
                        gpcom216 = 4.0 * 2
                    ElseIf ((com216 >= 70) And (com216 <= 74.9)) Then
                        gpcom216 = 3.5 * 2
                    ElseIf ((com216 >= 60) And (com216 <= 69.9)) Then
                        gpcom216 = 3.0 * 2
                    ElseIf ((com216 >= 50) And (com216 <= 59.9)) Then
                        gpcom216 = 2.5 * 2
                    ElseIf ((com216 >= 40) And (com216 <= 49.9)) Then
                        gpcom216 = 2.0 * 2
                    Else
                        gpcom216 = 1.99 * 2
                    End If

                    If ((eed216 >= 75) And (eed216 <= 100)) Then
                        gpeed216 = 4.0 * 2
                    ElseIf ((eed216 >= 70) And (eed216 <= 74.9)) Then
                        gpeed216 = 3.5 * 2
                    ElseIf ((eed216 >= 60) And (eed216 <= 69.9)) Then
                        gpeed216 = 3.0 * 2
                    ElseIf ((eed216 >= 50) And (eed216 <= 59.9)) Then
                        gpeed216 = 2.5 * 2
                    ElseIf ((eed216 >= 40) And (eed216 <= 49.9)) Then
                        gpeed216 = 2.0 * 2
                    Else
                        gpeed216 = 1.99 * 2

                    End If

                    If ((gns201 >= 75) And (gns201 <= 100)) Then
                        gpgns201 = 4.0 * 2
                    ElseIf ((gns201 >= 70) And (gns201 <= 74.9)) Then
                        gpgns201 = 3.5 * 2
                    ElseIf ((gns201 >= 60) And (gns201 <= 69.9)) Then
                        gpgns201 = 3.0 * 2
                    ElseIf ((gns201 >= 50) And (gns201 <= 59.9)) Then
                        gpgns201 = 2.5 * 2
                    ElseIf ((gns201 >= 40) And (gns201 <= 49.9)) Then
                        gpgns201 = 2.0 * 2
                    Else
                        gpgns201 = 1.99 * 2

                    End If

                    If ((sws210 >= 75) And (sws210 <= 100)) Then
                        gpsws210 = 4.0 * 4
                    ElseIf ((sws210 >= 70) And (sws210 <= 74.9)) Then
                        gpsws210 = 3.5 * 4
                    ElseIf ((sws210 >= 60) And (sws210 <= 69.9)) Then
                        gpsws210 = 3.0 * 4
                    ElseIf ((sws210 >= 50) And (sws210 <= 59.9)) Then
                        gpsws210 = 2.5 * 4
                    ElseIf ((sws210 >= 40) And (sws210 <= 49.9)) Then
                        gpsws210 = 2.0 * 4
                    Else
                        gpsws210 = 1.99 * 4

                    End If


                    totalUnit3 = 24
                    totalScorePoint = gpcom211 + gpcom212 + gpcom213 + gpcom214 + gpcom215 + gpcom216 + gpeed216 + gpgns201 + gpsws210
                    gradePoint = totalScorePoint / totalUnit3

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
                    Console.WriteLine("TOTAL SCORE IS " & totalScorePoint.ToString)
                    Console.WriteLine("GRADE POINT IS " & Math.Round(gradePoint, 2))
                    Console.WriteLine("GRADE " & grade.ToString)
                    Console.ReadLine()

                ElseIf (selectedChoice = 2) Then
                    Console.WriteLine("second semester nd2")
                    Console.WriteLine("ENTER SCORE FOR BASIC COMPUTER NETWORKING (COM221 3-UNIT)")
                    com221 = Console.ReadLine()
                    If (com221 > 100) Then
                        Console.WriteLine("ERROR !! INPUT CORRECT SCORE !!")
                    End If

                    Console.ReadLine()
                    Console.WriteLine("--------------------------------")

                    Console.WriteLine("ENTER SCORE FOR SEMINAR ON COMPUTER AND SOCIETY (COM222 2-UNIT)")
                    com222 = Console.ReadLine()
                    If (com222 > 100) Then
                        Console.WriteLine("ERROR !! INPUT CORRECT SCORE !!")
                    End If

                    Console.ReadLine()
                    Console.WriteLine("--------------------------------")

                    Console.WriteLine("ENTER SCORE FOR BASIC HARDWARE MAINTENANCE (COM223 2-UNIT)")
                    com223 = Console.ReadLine()
                    If (com223 > 100) Then
                        Console.WriteLine("ERROR !! INPUT CORRECT SCORE !!")
                    End If

                    Console.ReadLine()
                    Console.WriteLine("--------------------------------")

                    Console.WriteLine("ENTER SCORE FOR MANAGEMENT INFORMATION SYSTEM (COM224 2-UNIT)")
                    com224 = Console.ReadLine()
                    If (com224 > 100) Then
                        Console.WriteLine("ERROR !! INPUT CORRECT SCORE !!")
                    End If
                    Console.ReadLine()
                    Console.WriteLine("--------------------------------")

                    Console.WriteLine("ENTER SCORE FOR WEB TECHNOLOGY (COM225 3-UNIT)")
                    com225 = Console.ReadLine()
                    If (com225 > 100) Then
                        Console.WriteLine("ERROR !! INPUT CORRECT SCORE !!")
                    End If
                    Console.ReadLine()
                    Console.WriteLine("--------------------------------")

                    Console.WriteLine("ENTER SCORE FOR FILE ORGANISATION AND MANAGEMENT (COM226 2-UNIT)")
                    com226 = Console.ReadLine()
                    If (com226 > 100) Then
                        Console.WriteLine("ERROR !! INPUT CORRECT SCORE !!")
                    End If
                    Console.ReadLine()
                    Console.WriteLine("--------------------------------")

                    Console.WriteLine("ENTER SCORE FOR PROJECT (COM229 4-UNIT)")
                    com229 = Console.ReadLine()
                    If (com229 > 100) Then
                        Console.WriteLine("ERROR !! INPUT CORRECT SCORE !!")
                    End If
                    Console.ReadLine()
                    Console.WriteLine("--------------------------------")

                    Console.WriteLine("ENTER SCORE FOR COMMUNICATION IN ENGLISH (GNS202 2-UNIT)")
                    gns202 = Console.ReadLine()
                    If (gns202 > 100) Then
                        Console.WriteLine("ERROR !! INPUT CORRECT SCORE !!")
                    End If
                    Console.ReadLine()
                    Console.WriteLine("--------------------------------")

                    If ((com221 >= 75) And (com221 <= 100)) Then
                        gpcom221 = 4.0 * 3
                    ElseIf ((com221 >= 70) And (com221 <= 74.9)) Then
                        gpcom221 = 3.5 * 3
                    ElseIf ((com221 >= 60) And (com221 <= 69.9)) Then
                        gpcom221 = 3.0 * 3
                    ElseIf ((com221 >= 50) And (com221 <= 59.9)) Then
                        gpcom221 = 2.5 * 3
                    ElseIf ((com221 >= 40) And (com221 <= 49.9)) Then
                        gpcom221 = 2.0 * 3
                    Else
                        gpcom221 = 1.99 * 3
                    End If

                    If ((com222 >= 75) And (com222 <= 100)) Then
                        gpcom222 = 4.0 * 2
                    ElseIf ((com222 >= 70) And (com222 <= 74.9)) Then
                        gpcom222 = 3.5 * 2
                    ElseIf ((com222 >= 60) And (com222 <= 69.9)) Then
                        gpcom222 = 3.0 * 2
                    ElseIf ((com222 >= 50) And (com222 <= 59.9)) Then
                        gpcom222 = 2.5 * 2
                    ElseIf ((com222 >= 40) And (com222 <= 49.9)) Then
                        gpcom222 = 2.0 * 2
                    Else
                        gpcom222 = 1.99 * 2
                    End If

                    If ((com223 >= 75) And (com223 <= 100)) Then
                        gpcom223 = 4.0 * 2
                    ElseIf ((com223 >= 70) And (com223 <= 74.9)) Then
                        gpcom223 = 3.5 * 2
                    ElseIf ((com223 >= 60) And (com223 <= 69.9)) Then
                        gpcom223 = 3.0 * 2
                    ElseIf ((com223 >= 50) And (com223 <= 59.9)) Then
                        gpcom223 = 2.5 * 2
                    ElseIf ((com223 >= 40) And (com223 <= 49.9)) Then
                        gpcom223 = 2.0 * 2
                    Else
                        gpcom223 = 1.99 * 2

                    End If

                    If ((com224 >= 75) And (com224 <= 100)) Then
                        gpcom224 = 4 * 2
                    ElseIf ((com224 >= 70) And (com224 <= 74.9)) Then
                        gpcom224 = 3.5 * 2
                    ElseIf ((com224 >= 60) And (com224 <= 69.9)) Then
                        gpcom224 = 3.0 * 2
                    ElseIf ((com224 >= 50) And (com224 <= 59.9)) Then
                        gpcom224 = 2.5 * 2
                    ElseIf ((com224 >= 40) And (com224 <= 49.9)) Then
                        gpcom224 = 2.0 * 2
                    Else
                        gpcom224 = 1.99 * 2

                    End If

                    If ((com225 >= 75) And (com225 <= 100)) Then
                        gpcom225 = 4.0 * 3
                    ElseIf ((com225 >= 70) And (com225 <= 74.9)) Then
                        gpcom225 = 3.5 * 3
                    ElseIf ((com225 >= 60) And (com225 <= 69.9)) Then
                        gpcom225 = 3.0 * 3
                    ElseIf ((com225 >= 50) And (com225 <= 59.9)) Then
                        gpcom225 = 2.5 * 3
                    ElseIf ((com225 >= 40) And (com225 <= 49.9)) Then
                        gpcom225 = 2.0 * 3
                    Else
                        gpcom225 = 1.99 * 2

                    End If

                    If ((com226 >= 75) And (com226 <= 100)) Then
                        gpcom226 = 4.0 * 2
                    ElseIf ((com226 >= 70) And (com226 <= 74.9)) Then
                        gpcom226 = 3.5 * 2
                    ElseIf ((com226 >= 60) And (com226 <= 69.9)) Then
                        gpcom226 = 3.0 * 2
                    ElseIf ((com226 >= 50) And (com226 <= 59.9)) Then
                        gpcom226 = 2.5 * 2
                    ElseIf ((com226 >= 40) And (com226 <= 49.9)) Then
                        gpcom226 = 2.0 * 2
                    Else
                        gpcom226 = 1.99 * 2

                    End If

                    If ((com229 >= 75) And (com229 <= 100)) Then
                        gpcom229 = 4.0 * 4
                    ElseIf ((com229 >= 70) And (com229 <= 74.9)) Then
                        gpcom229 = 3.5 * 4
                    ElseIf ((com229 >= 60) And (com229 <= 69.9)) Then
                        gpcom229 = 3.0 * 4
                    ElseIf ((com229 >= 50) And (com229 <= 59.9)) Then
                        gpcom229 = 2.5 * 4
                    ElseIf ((com229 >= 40) And (com229 <= 49.9)) Then
                        gpcom229 = 2.0 * 4
                    Else
                        gpcom229 = 1.99 * 4

                    End If

                    If ((gns202 >= 75) And (gns202 <= 100)) Then
                        gpgns202 = 4.0 * 2
                    ElseIf ((gns202 >= 70) And (gns202 <= 74.9)) Then
                        gpgns202 = 3.5 * 2
                    ElseIf ((gns202 >= 60) And (gns202 <= 69.9)) Then
                        gpgns202 = 3.0 * 2
                    ElseIf ((gns202 >= 50) And (gns202 <= 59.9)) Then
                        gpgns202 = 2.5 * 2
                    ElseIf ((gns202 >= 40) And (gns202 <= 49.9)) Then
                        gpgns202 = 2.0 * 2
                    Else
                        gpgns202 = 1.99 * 2

                    End If

                    totalUnit4 = 20
                    totalScorePoint = gpcom221 + gpcom222 + gpcom223 + gpcom224 + gpcom225 + gpcom226 + gpcom229 + gpgns202
                    gradePoint = totalScorePoint / totalUnit4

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

                    Console.WriteLine("TOTAL SCORE IS " & totalScorePoint.ToString)
                    Console.WriteLine("GRADE POINT IS " & Math.Round(gradePoint, 2).ToString("N"))
                    Console.WriteLine("GRADE " & grade.ToString)
                    Console.ReadLine()
                Else
                    Console.WriteLine("INVALID SEMESTER")
                    Console.ReadLine()
                End If
            Else
                Console.WriteLine("INVALID CHOICE")
                Console.ReadLine()
            End If

            Console.ReadLine()


    End Sub

End Module
