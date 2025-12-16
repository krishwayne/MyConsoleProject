Module Module1

    Sub Main()
        Dim initialPressure, initialVolume, finalPressure, finalVolume, choice As Double
        Dim userInput As String
        userInput = "yes"
        Do Until (userInput = "no")

            Console.WriteLine("THIS SOFTWARE CALCULATE BOYLES LAW")
            Console.WriteLine("---------------------------------------")

            Console.WriteLine("ENTER 1 TO CALCULATE FOR INITIAL PRESSURE (P1)")
            Console.WriteLine("---------------------------------------")

            Console.WriteLine("ENTER 2 TO CALCULATE FOR  INITIAL VOLUME (V1)")
            Console.WriteLine("---------------------------------------")

            Console.WriteLine("ENTER 3 TO CALCULATE FOR  FINAL PRESSURE (P2)")
            Console.WriteLine("---------------------------------------")

            Console.WriteLine("ENTER 4 TO CALCULATE FOR  FINAL VOLUME (V2)")
            Console.WriteLine("---------------------------------------")

            Console.WriteLine("ENTER YOUR CHOICE")
            choice = Console.ReadLine

            If (choice < 1) Or (choice > 4) Then
                Console.WriteLine("ERROR INVALID CHOICE!!ENTER CHOICE 1,2,3,4 ONLY ")
            End If
            If (choice = 1) Then
                Console.WriteLine("CALCULATION FOR INITIAL PRESSURE (P1) ")
                Console.WriteLine("---------------------------------------")

                Console.WriteLine("ENTER VALUE FOR  FINAL PRESSURE (P2) ")
                finalPressure = Console.ReadLine
                Console.WriteLine("---------------------------------------")

                Console.WriteLine("ENTER VALUE FOR  FINAL VOLUME (V2) ")
                finalVolume = Console.ReadLine
                Console.WriteLine("---------------------------------------")

                Console.WriteLine("ENTER VALUE FOR  INITIAL VOLUME (V1) ")
                initialVolume = Console.ReadLine
                Console.WriteLine("---------------------------------------")



                initialPressure = finalPressure * finalVolume / initialVolume
                Console.WriteLine("FIRST PRESSURE (P1) IS " & Math.Round(initialPressure, 2).ToString & (" atm "))

            ElseIf (choice = 2) Then
                Console.WriteLine("CALCULATION  FOR INITIAL VOLUME (V1) ")
                Console.WriteLine("---------------------------------------")

                Console.WriteLine("ENTER VALUE FOR  FINAL PRESSURE (P2) ")
                finalPressure = Console.ReadLine
                Console.WriteLine("---------------------------------------")

                Console.WriteLine("ENTER VALUE FOR  FINAL VOLUME (V2) ")
                finalVolume = Console.ReadLine
                Console.WriteLine("---------------------------------------")

                Console.WriteLine("ENTER VALUE FOR  INITIAL PRESSURE (P1) ")
                initialPressure = Console.ReadLine
                Console.WriteLine("---------------------------------------")

                initialVolume = finalPressure * finalVolume / initialPressure


                Console.WriteLine("FIRST VOLUME (V1) IS " & Math.Round(initialVolume, 2).ToString(" cm3 "))

            ElseIf (choice = 3) Then
                Console.WriteLine("CALCULATION FOR FINAL PRESSURE (P2) ")
                Console.WriteLine("---------------------------------------")

                Console.WriteLine("ENTER VALUE FOR  INITIAL PRESSURE (P1) ")
                initialPressure = Console.ReadLine
                Console.WriteLine("---------------------------------------")

                Console.WriteLine("ENTER VALUE FOR  INITIAL VOLUME (V1) ")
                initialVolume = Console.ReadLine
                Console.WriteLine("---------------------------------------")

                Console.WriteLine("ENTER VALUE FOR  FINAL VOLUME (V2) ")
                finalVolume = Console.ReadLine
                Console.WriteLine("---------------------------------------")


                finalPressure = initialPressure * initialVolume / finalVolume
                Console.WriteLine("SECOND PRESSURE (P2)  IS " & Math.Round(finalPressure, 2).ToString & ("cm3"))

            ElseIf (choice = 4) Then
                Console.WriteLine("CALCULATION FOR FINAL VOLUME (v2) ")
                Console.WriteLine("---------------------------------------")

                Console.WriteLine("ENTER VALUE FOR  INITIAL PRESSURE (P1) ")
                initialPressure = Console.ReadLine
                Console.WriteLine("---------------------------------------")

                Console.WriteLine("ENTER VALUE FOR  INITIAL VOLUME (V1) ")
                initialVolume = Console.ReadLine
                Console.WriteLine("---------------------------------------")

                Console.WriteLine("ENTER VALUE FOR  FINAL PRESSURE (P2) ")
                finalPressure = Console.ReadLine
                Console.WriteLine("---------------------------------------")


                finalVolume = initialPressure * initialVolume / finalPressure
                Console.WriteLine("SECOND VOLUME (V2)  IS " & Math.Round(finalVolume, 2).ToString & ("L"))



            End If

            Console.WriteLine(" DO YOU  WANT TO CALCULATE AGAIN?  (ENTER yes OR no)")
            userInput = Console.ReadLine

        Loop
        Console.WriteLine("NO SELECTED. EXITING...")


        Console.WriteLine("THANKS FOR USING")



        Console.ReadLine()

    End Sub

End Module

