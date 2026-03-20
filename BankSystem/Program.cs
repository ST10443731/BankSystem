using System;
using System.Collections.Generic;
using System.Speech.Synthesis; 
using static System.Console;

namespace BankSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            // Initialize voice
            SpeechSynthesizer synth = new SpeechSynthesizer();
            synth.SetOutputToDefaultAudioDevice();

            List<BankAccount> accounts = new List<BankAccount>();

            // Create sample accounts
            accounts.Add(new BankAccount("A001", "1234"));
            accounts.Add(new BankAccount("A002", "5678"));

            Write("Enter Account Number: ");
            string accNo = ReadLine();
            synth.Speak("You entered account number " + accNo);

            BankAccount current = accounts.Find(a => a.AccountNumber == accNo);

            if (current == null)
            {
                WriteLine("Account not found.");
                synth.Speak("Account not found");
                return;
            }

            Write("Enter PIN: ");
            string pin = ReadLine();
            synth.Speak("PIN entered");

            if (!current.Authenticate(pin))
            {
                WriteLine("Invalid PIN.");
                synth.Speak("Invalid PIN. Exiting program.");
                return;
            }

            int choice = 0;

            do
            {
                WriteLine("\n--- Banking Menu ---");
                WriteLine("1. Deposit");
                WriteLine("2. Withdraw");
                WriteLine("3. Check Balance");
                WriteLine("4. Transfer");
                WriteLine("5. Transaction History");
                WriteLine("6. Exit");

                Write("Choose an option: ");

                try
                {
                    choice = Convert.ToInt32(ReadLine());
                    synth.Speak("You chose option " + choice);

                    switch (choice)
                    {
                        case 1: // Deposit
                            Write("Enter amount: ");
                            double dep = Convert.ToDouble(ReadLine());
                            synth.Speak("You are depositing " + dep);
                            current.Deposit(dep);
                            synth.Speak("Deposit successful");
                            break;

                        case 2: // Withdraw
                            Write("Enter amount: ");
                            double wit = Convert.ToDouble(ReadLine());
                            synth.Speak("You are withdrawing " + wit);
                            current.Withdraw(wit);
                            synth.Speak("Withdrawal successful");
                            break;

                        case 3: // Check Balance
                            current.CheckBalance();
                            synth.Speak("Your current balance is " + current.GetBalance());
                            break;

                        case 4: // Transfer
                            Write("Enter receiver account: ");
                            string rAcc = ReadLine();
                            synth.Speak("You want to transfer to account " + rAcc);

                            BankAccount receiver = accounts.Find(a => a.AccountNumber == rAcc);

                            if (receiver == null)
                            {
                                WriteLine("Receiver not found.");
                                synth.Speak("Receiver account not found");
                                break;
                            }

                            Write("Enter amount: ");
                            double amt = Convert.ToDouble(ReadLine());
                            synth.Speak("You are transferring " + amt + " to account " + rAcc);

                            current.Transfer(receiver, amt);
                            synth.Speak("Transfer successful");
                            break;

                        case 5: // Transaction History
                            current.ShowTransactions();
                            synth.Speak("Here is your transaction history");
                            break;

                        case 6: // Exit
                            WriteLine("Exiting...");
                            synth.Speak("Exiting program. Goodbye!");
                            break;

                        default:
                            WriteLine("Invalid option.");
                            synth.Speak("Invalid option. Try again.");
                            break;
                    }
                }
                catch (FormatException)
                {
                    WriteLine("Invalid input! Please enter numbers only.");
                    synth.Speak("Invalid input! Please enter numbers only.");
                }
                catch (Exception ex)
                {
                    WriteLine("Error: " + ex.Message);
                    synth.Speak("Error occurred: " + ex.Message);
                }

            } while (choice != 6);
        }
    }
}