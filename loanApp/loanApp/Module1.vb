Module Module1

    Sub Main()

        Dim MonthlyRepayment, loanAmount, fixedInterest, totalmonthlyRepayment, totalmonthlyInterest, totalRepayment As Double
        Dim month1, month2, month3, month4, month5, month6 As Double
        Dim loanDuration As Integer


        Console.WriteLine("          LOAN APPLICATION   ")
        Console.WriteLine("  ELIGIBILITY STATUS (1000-900000)")
        Console.WriteLine("  --------------------------------")
        Console.WriteLine("ENTER LOAN AMOUNT ")
        loanAmount = Console.ReadLine()

        If (loanAmount > 900000) Then
            Console.ForegroundColor = ConsoleColor.Red
            Console.WriteLine("LOAN DECLINED!!! YOU ARE UNABLE TO BORROW THIS LOAN AMOUNT ")
            Console.WriteLine("CHECK ELIGIBILITY STATUS")
            Console.WriteLine("#1000-#900000")
        ElseIf (loanAmount <= 900000) Then

            Console.WriteLine("MY LOAN REPAYMENT OPTONS")
            Console.WriteLine(" ---------------------- ")
            Console.WriteLine("DURATION OF 3MONTHS")
            Console.WriteLine("DURATION OF 5MONTHS")
            Console.WriteLine("DURATION OF 6MONTHS")
            Console.WriteLine("FIXED INTEREST; 1.5% EVERY MONTH")
            Console.WriteLine("ENTER LOAN DURATION")
            Console.WriteLine("-------------------")
            loanDuration = Console.ReadLine()


            fixedInterest = 0.015
            MonthlyRepayment = loanAmount / loanDuration

            If (loanDuration = 3) Then
                Console.ForegroundColor = ConsoleColor.Green
                Console.WriteLine("DEAR CUSTOMER YOUR LOAN DURATION FOR 3MONTHS HAS BEEN APPROVED SUCCESSFULLY!!")
                Console.WriteLine("ENTER TO CONTINUE" & vbNewLine.ToString)
                Console.ReadLine()

                month1 = 3 * fixedInterest * MonthlyRepayment
                Console.WriteLine("YOUR INTEREST  FOR FIRST MONTH:NGN " & month1.ToString("N"))
                month2 = 2 * fixedInterest * MonthlyRepayment
                Console.WriteLine("YOUR INTEREST FOR SECOND MONTH:NGN " & month2.ToString("N"))
                month3 = 1 * fixedInterest * MonthlyRepayment
                Console.WriteLine("YOUR INTEREST  FOR THIRD MONTH:NGN " & month3.ToString("N"))
                totalmonthlyInterest = month1 + month2 + month3
                Console.WriteLine("--------------------------------------------------------------------")
                Console.WriteLine("TOTAL LOAN INTEREST (3MONTHS):NGN " & totalmonthlyInterest.ToString("N"))
                Console.WriteLine("==========================================================")
                Console.ReadLine()
                If (loanDuration = 3) Then
                    month1 = MonthlyRepayment + month1
                    Console.WriteLine("YOUR LOAN REPAYMENT  FOR FIRST MONTH :NGN" & month1.ToString("N"))
                    month2 = MonthlyRepayment + month2
                    Console.WriteLine("YOUR LOAN REPAYMENT FOR SECOND MONTH :NGN" & month2.ToString("N"))
                    month3 = MonthlyRepayment + month3
                    Console.WriteLine("YOUR LOAN REPAYMENT  FOR THIRD MONTH :NGN" & month3.ToString("N"))
                Else
                    totalmonthlyRepayment = month1 + month2 + month3
                    Console.WriteLine("TOTAL REPAYMENT  (3MONTH):NGN " & totalmonthlyRepayment.ToString("N"))
                    Console.ReadLine()
                End If

                totalRepayment = totalmonthlyInterest + loanAmount
                Console.ReadLine()

                Console.WriteLine("LOAN AMOUNT :NGN" & loanAmount.ToString & ("N"))
                Console.WriteLine("=======================")
                Console.WriteLine("LOAN DURATION : " & loanDuration.ToString & "MONTHS")
                Console.WriteLine("==========================")
                Console.WriteLine("YOUR MONTHLY REPAYMENT :NGN" & MonthlyRepayment.ToString("N2"))
                Console.WriteLine("======================================")
                Console.WriteLine("YOUR TOTAL REPAYMENT LOAN :NGN" & totalRepayment.ToString("N2"))
                Console.WriteLine("========================================")


            ElseIf (loanDuration = 5) Then
                Console.ForegroundColor = ConsoleColor.Green
                Console.WriteLine("DEAR CUSTOMER YOUR LOAN DURATION FOR 3MONTHS HAS BEEN SUCCESSFULLY APPROVED!!")
                Console.WriteLine("ENTER TO CONTINUE" & vbNewLine.ToString)
                Console.ReadLine()
                month1 = 5 * fixedInterest * MonthlyRepayment
                Console.WriteLine("YOUR INTEREST FOR  FIRST MONTH:NGN" & month1.ToString("N"))
                month2 = 4 * fixedInterest * MonthlyRepayment
                Console.WriteLine("YOUR INTEREST FOR SECOND MONTH:NGN" & month2.ToString("N"))
                month3 = 3 * fixedInterest * MonthlyRepayment
                Console.WriteLine("YOUR INTEREST FOR  THIRD MONTH:NGN" & month3.ToString("N"))
                month4 = 2 * fixedInterest * MonthlyRepayment
                Console.WriteLine("YOUR INTEREST FOR FOURTH MONTH:NGN" & month4.ToString("N"))
                month5 = 1 * fixedInterest * MonthlyRepayment
                Console.WriteLine("YOUR INTEREST FOR  FIFTH MONTH:NGN" & month5.ToString("N"))

                totalmonthlyInterest = month1 + month2 + month3 + month4 + month5
                Console.WriteLine("___________________________________________")
                Console.WriteLine("YOUR TOTAL LOAN INTEREST FOR 5MONTHS: NGN" & totalmonthlyInterest.ToString)
                Console.WriteLine("===========================================")

                If (loanDuration = 5) Then
                    month1 = MonthlyRepayment + month1
                    Console.WriteLine("YOUR LOAN REPAYMENT FOR FIRST MONTH:NGN" & month1.ToString("N"))
                    month2 = MonthlyRepayment + month2
                    Console.WriteLine("YOUR LOAN REPAYMENT FOR SECOND MONTH:NGN" & month2.ToString("N"))
                    month3 = MonthlyRepayment + month3
                    Console.WriteLine("YOUR LOAN REPAYMENT FOR THIRD MONTH:NGN" & month3.ToString("N"))
                    month4 = MonthlyRepayment + month4
                    Console.WriteLine("YOUR LOAN REPAYMENT FOR FOURTH MONTH:NGN" & month4.ToString("N"))
                    month5 = MonthlyRepayment + month5
                    Console.WriteLine("YOUR LOAN REPAYMENT FOR FIFTH MONTH:NGN" & month5.ToString("N"))
                Else
                    totalmonthlyRepayment = month1 + month2 + month3 + month4 + month5
                    Console.WriteLine("YOUR TOTAL LOAN REPAYMENT FOR 5MONTHS:NGN" & totalmonthlyRepayment.ToString("N") & "NAIRA")
                End If

                totalRepayment = totalmonthlyInterest + loanAmount
                Console.ReadLine()
                Console.WriteLine("LOAN AMOUNT :NGN" & loanAmount.ToString & ("N"))
                Console.WriteLine("=======================")
                Console.WriteLine("LOAN DURATION : " & loanDuration.ToString & "MONTHS")
                Console.WriteLine("==========================")
                Console.WriteLine("YOUR MONTHLY REPAYMENT :NGN" & MonthlyRepayment.ToString("N2"))
                Console.WriteLine("======================================")
                Console.WriteLine("YOUR TOTAL REPAYMENT LOAN :NGN" & totalRepayment.ToString("N2"))
                Console.WriteLine("========================================")



            ElseIf (loanDuration = 6) Then
                Console.ForegroundColor = ConsoleColor.Green
                Console.WriteLine("DEAR CUSTOMER YOUR LOAN DURATION FOR 6MONTHS HAS BEEN SUCCESSFULLY APPROVED!!")
                Console.WriteLine("ENTER TO CONTINUE" & vbNewLine.ToString)
                Console.ReadLine()
                month1 = 6 * fixedInterest * MonthlyRepayment
                Console.WriteLine("YOUR INTEREST FOR FIRST MONTH:NGN" & month1.ToString("N"))
                month2 = 5 * fixedInterest * MonthlyRepayment
                Console.WriteLine("YOUR INTEREST FOR SECOND MONTH:NGN " & month2.ToString("N"))
                month3 = 4 * fixedInterest * MonthlyRepayment
                Console.WriteLine("YOUR INTEREST FOR THIRD MONTH:NGN" & month3.ToString("N"))
                month4 = 3 * fixedInterest * MonthlyRepayment
                Console.WriteLine("YOUR INTEREST FOR FOURTH MONTH:NGN " & month4.ToString("N"))
                month5 = 2 * fixedInterest * MonthlyRepayment
                Console.WriteLine("YOUR INTEREST FOR FIFTH MONTH:NGN " & month5.ToString("N"))
                month6 = 1 * fixedInterest * MonthlyRepayment
                Console.WriteLine("YOUR INTEREST FOR SIXTH MONTH:NGN " & month6.ToString("N"))
                totalmonthlyInterest = month1 + month2 + month3 + month4 + month5 + month6
                Console.WriteLine("------------------------------------------------------------------------------")
                Console.WriteLine("YOUR TOTAL LOAN INTEREST FOR 6MONTHS :NGN " & totalmonthlyInterest.ToString("N"))
                Console.WriteLine("====================================================")

                If (loanDuration = 6) Then
                    month1 = MonthlyRepayment + month1
                    Console.WriteLine("YOUR LOAN REPAYMENT FOR FIRST MONTH:NGN " & month1.ToString("N"))
                    month2 = MonthlyRepayment + month2
                    Console.WriteLine("YOUR LOAN REPAYMENT FOR SECOND MONTH:NGN" & month2.ToString("N"))
                    month3 = MonthlyRepayment + month3
                    Console.WriteLine("YOUR LOAN REPAYMENT FOR THIRD MONTH:NGN " & month3.ToString("N"))
                    month4 = MonthlyRepayment + month4
                    Console.WriteLine("YOUR LOAN REPAYMENT FOR FOURTH MONTH:NGN" & month4.ToString("N"))
                    month5 = MonthlyRepayment + month5
                    Console.WriteLine("YOUR LOAN REPAYMENT FOR FIFTH MONTH:NGN" & month5.ToString("N"))
                    month6 = MonthlyRepayment + month6
                    Console.WriteLine("YOUR LOAN REPAYMENT FOR SIX MONTHTHS :NGN" & month6.ToString("N"))
                Else

                    totalmonthlyRepayment = month1 + month2 + month3 + month4 + month5 + month6
                    Console.WriteLine("YOUR TOTAL LOAN REPAYMENT :NGN" & totalmonthlyRepayment.ToString("N"))
                    Console.WriteLine("=======================================================")
                End If

                If (loanDuration > 6) Then
                    Console.WriteLine("invalid 6 DURATION !! CLICK ON THE AVAILABLE LOAN DURATION")
                End If

                totalRepayment = totalmonthlyInterest + loanAmount
                Console.ReadLine()
                Console.WriteLine("LOAN AMOUNT :NGN" & loanAmount.ToString & ("N"))
                Console.WriteLine("=======================")
                Console.WriteLine("LOAN DURATION : " & loanDuration.ToString & "MONTHS")
                Console.WriteLine("==========================")
                Console.WriteLine("YOUR MONTHLY REPAYMENT :NGN" & MonthlyRepayment.ToString("N2"))
                Console.WriteLine("======================================")
                Console.WriteLine("YOUR TOTAL REPAYMENT LOAN :NGN" & totalRepayment.ToString("N2"))
                Console.WriteLine("========================================")
            Else
                Console.WriteLine("LOAN DECLINED")
            End If
        End If





        Console.ReadLine()
    End Sub

End Module
