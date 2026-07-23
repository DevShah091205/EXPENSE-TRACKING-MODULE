using System;

namespace SimpleExpenseTracker
{
    class Program
    {
        static void Main(string[] args)
        {
            // Simple arrays to store up to 10 expenses
            string[] titles = new string[10];
            double[] amounts = new double[10];
            int count = 0; // Keeps track of how many expenses we have saved

            bool isRunning = true;

            while (isRunning)
            {
                // Display the menu
                Console.WriteLine("\n--- SIMPLE EXPENSE TRACKER ---");
                Console.WriteLine("1. Add Expense");
                Console.WriteLine("2. View Expenses");
                Console.WriteLine("3. Exit");
                Console.Write("Choose an option (1-3): ");

                string choice = Console.ReadLine();

                // Main Exception Handling block to wrap user input actions
                try
                {
                    if (choice == "1")
                    {
                        // Check if our array is full
                        if (count >= 10)
                        {
                            Console.WriteLine("Error: Memory is full! You can only store 10 expenses.");
                            continue;
                        }

                        // Get expense title
                        Console.Write("Enter expense name: ");
                        string titleInput = Console.ReadLine();

                        // Check for empty input
                        if (string.IsNullOrWhiteSpace(titleInput))
                        {
                            throw new Exception("Expense name cannot be empty!");
                        }

                        // Get expense amount
                        Console.Write("Enter expense amount ($): ");
                        string amountInput = Console.ReadLine();

                        // Convert string input to a number (this throws an error if input is not a valid number)
                        double amount = Convert.ToDouble(amountInput);

                        // Check if amount is positive
                        if (amount <= 0)
                        {
                            throw new Exception("Amount must be greater than 0!");
                        }

                        // Save the data into our arrays
                        titles[count] = titleInput;
                        amounts[count] = amount;
                        count++; // Move to the next index

                        Console.WriteLine("Success: Expense saved!");
                    }
                    else if (choice == "2")
                    {
                        // Check if any expenses exist
                        if (count == 0)
                        {
                            Console.WriteLine("No expenses added yet.");
                        }
                        else
                        {
                            Console.WriteLine("\n--- YOUR EXPENSES ---");
                            double total = 0;

                            // Loop through stored expenses
                            for (int i = 0; i < count; i++)
                            {
                                Console.WriteLine((i + 1) + ". " + titles[i] + " - $" + amounts[i]);
                                total = total + amounts[i];
                            }

                            Console.WriteLine("---------------------");
                            Console.WriteLine("Total Spent: $" + total);
                        }
                    }
                    else if (choice == "3")
                    {
                        // Exit the loop
                        isRunning = false;
                        Console.WriteLine("Goodbye!");
                    }
                    else
                    {
                        // Handle invalid menu choice
                        throw new Exception("Invalid menu choice! Please enter 1, 2, or 3.");
                    }
                }
                catch (FormatException)
                {
                    // This specifically catches non-numeric inputs for amount (e.g., typing "abc")
                    Console.WriteLine("Error: Please enter numbers only for the amount!");
                }
                catch (Exception ex)
                {
                    // This catches all our custom throw statements (e.g., negative numbers, empty names)
                    Console.WriteLine("Error: " + ex.Message);
                }
            }
        }
    }
}