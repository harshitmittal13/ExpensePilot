using System;
using System.Collections.Generic;
using System.Text;
using Expense_Tracker_Pro.OptionEnum;

namespace Expense_Tracker_Pro.Functions
{
    public class IndexOptions
    {
        public static string OptionSelection()
        {
            OptionSelectionMenu:

            Console.WriteLine(
                """
                =========================

                Expense Tracker Pro

                =========================

                1. Add Expense

                2. View Expenses

                3. Search Expense

                4. Monthly Report

                5. Category Report

                6. Delete Expense

                7. Edit Expense

                8. Save

                9. Exit
                """);
            Console.Write("Enter your option (1 - 9): ");
            int SelectedOption = Convert.ToInt32(Console.ReadLine());

            if (SelectedOption < 1 || SelectedOption > 8)
            {
                Console.WriteLine("Please select a valid option...");
                Thread.Sleep(3000);
                goto OptionSelectionMenu;
            }

            OptionEnum.OptionEnum option = (OptionEnum.OptionEnum)SelectedOption;

            return option.ToString();
        }
    }
}
