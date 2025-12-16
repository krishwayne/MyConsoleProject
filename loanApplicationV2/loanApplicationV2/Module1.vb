Module Module1


    Sub Main()

        Dim loanAmount, loanDuration, fixedInterest, userInput As String
        Dim monthlyRepayment, monthlyInterest, totalMontlyRepayment, balance, totalInterest, totalLoanRepayment As Double
        Dim totalAnountPaid As Double = 0
        Dim totalInterestPaid As Double = 0

        userInput = "yes"
        Do Until (userInput = "no")


            Console.WriteLine("LOAN APPLICATION CALCULATOR")
            Console.WriteLine("*************************************")

            Console.WriteLine(" ENTER LOAN AMOUNT ")
            loanAmount = Console.ReadLine

                If loanAmount <= 0 Then
                Console.ForegroundColor = ConsoleColor.Red
                    Console.WriteLine("ENTER TO CONTINUE" & vbNewLine.ToString)
                    Console.WriteLine("ERROR!!! Loan amount cannot be processed")


                    Console.WriteLine("*************************************")

                Else
                    Console.WriteLine(" ENTER YOUR LOAN DURATION (MONTHS) ")
                    loanDuration = Console.ReadLine
                    If loanDuration <= 0 Then
                        Console.WriteLine("ERROR!!! Duration must be greater  than 0")
                        Console.WriteLine("*************************************")
                    End If


                    fixedInterest = 1.5


                    monthlyRepayment = loanAmount / loanDuration
                    balance = loanAmount

                    Console.WriteLine("MONTHLY REPAYMENT (NO INTEREST): " & monthlyRepayment.ToString("N2"))
                    For i As Integer = 1 To loanDuration

                        monthlyInterest = balance * fixedInterest / 100

                        totalMontlyRepayment = monthlyRepayment + monthlyInterest
                        totalInterestPaid += monthlyInterest
                        totalAnountPaid += totalMontlyRepayment

                        Console.WriteLine("Month " & i)
                        Console.WriteLine("Interest: " & monthlyInterest.ToString("N2"))




                        Console.WriteLine(" TOTAL MONTHLY REPAYMENT: " & totalMontlyRepayment.ToString("N2"))
                        Console.WriteLine("----------------------")
                        balance -= monthlyRepayment
                    Next
                    totalLoanRepayment += totalAnountPaid
                    totalInterest += totalInterestPaid
                    Console.WriteLine(" TOTAL INTEREST (" & loanDuration & "MONTHS): " & totalInterest.ToString("N2"))
                    Console.WriteLine(" TOTAL LOAN REPAYMENT (" & loanDuration & "MONTHS): " & totalLoanRepayment.ToString("N2"))



                    Console.WriteLine(" DO YOU  WANT TO CALCULATE ANOTHER LOAN?  (ENTER yes OR no)")
                    userInput = Console.ReadLine
                End If
        Loop

        Console.ReadLine()

    End Sub

End Module
