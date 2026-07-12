using Expense_Tracker_Pro.DTO;
using Expense_Tracker_Pro.Functions;
using System;

namespace Expense_Tracker_Pro
{
    public class Program
    {
        public static void Main(string[] args) 
        {
            Console.WriteLine("Welcome to ExpensePilot...");

            string SelectedOption = string.Empty;

            do
            {
                SelectedOption = IndexOptions.OptionSelection();

                // Method to add expenses
                if (SelectedOption == OptionEnum.OptionEnum.AddExpense.ToString())
                {
                EnterDetailsMenu:
                    Console.Write("Enter Category for expense: ");
                    string? TempCategory = Console.ReadLine();

                    Console.Write("Enter Description for expense: ");
                    string? TempDescription = Console.ReadLine();

                    Console.Write("Enter Amount for expense: ");
                    int? TempAmount = Convert.ToInt32(Console.ReadLine());

                    Console.Write("Enter Date for expense (DD-MM-YYYY): ");
                    DateTime TempDate = Convert.ToDateTime(Console.ReadLine());

                    if (string.IsNullOrEmpty(TempCategory) || TempAmount < 0 || TempAmount == null || string.IsNullOrEmpty(TempDescription) || TempDate == null)
                    {
                        Console.WriteLine("Category, Description, Amount or Date can not be empty or invalid...");
                        Thread.Sleep(3000);
                        goto EnterDetailsMenu;
                    }

                    AddExpensesDTO objRequestDetails = new AddExpensesDTO()
                    {
                        Category = TempCategory,
                        Description = TempDescription,
                        Amount = TempAmount,
                        Date = DateOnly.FromDateTime(TempDate)
                    };

                    string Response = Expenses.AddExpenses(objRequestDetails);

                    Console.WriteLine($"{TempCategory}   {TempDescription}   Rs.{TempAmount}   {TempDate}");

                    Console.WriteLine(Response);

                    Thread.Sleep(3000);
                }
                // Method to view expenses
                else if (SelectedOption == OptionEnum.OptionEnum.ViewExpenses.ToString())
                {
                    List<AddExpensesDTO> Response = Expenses.ViewExpenses();

                     if(Response != null)
                    {
                        foreach (var response in Response)
                        {
                            Console.WriteLine($"{response.Category}   {response.Description}   Rs.{response.Amount}   {response.Date}");
                            Console.WriteLine();
                        }
                        Thread.Sleep(3000);
                    }
                    else
                    {
                        Console.WriteLine("No Expense Found...");

                        Thread.Sleep(3000);
                    }
                }
                // Method to search expenses
                else if (SelectedOption == OptionEnum.OptionEnum.SearchExpenses.ToString())
                {
                    Console.Write("Enter Category to search: ");
                    string? SearchCategory = Console.ReadLine();

                    List <AddExpensesDTO> Response = Expenses.SearchExpenses(SearchCategory);

                    if (Response != null)
                    {
                        foreach (var response in Response)
                        {
                            Console.WriteLine($"{response.Category}   {response.Description}   Rs.{response.Amount}   {response.Date}");
                            Console.WriteLine();
                        }
                        Thread.Sleep(3000);
                    }
                    else
                    {
                        Console.WriteLine($"No {SearchCategory} Expense Found...");

                        Thread.Sleep(3000);
                    }
                }
                // Method to fetch monthly report
                else if (SelectedOption == OptionEnum.OptionEnum.MonthlyReport.ToString())
                {
                    Console.Write("Enter Year to search (YYYY): ");
                    int SearchYear = Convert.ToInt32(Console.ReadLine());
                    Console.Write("Enter Month to search (MM): ");
                    int SearchMonth = Convert.ToInt32(Console.ReadLine());

                    int TotalExpense = 0;

                    if (SearchMonth < 1 || SearchMonth > 12)
                    {
                        Console.WriteLine("Month must be between 1 and 12...");
                        Thread.Sleep(3000);
                        continue;
                    }
                    else if (SearchYear < 1)
                    {
                        Console.WriteLine("Year must be a positive number...");
                        Thread.Sleep(3000);
                        continue;
                    }
                    List<AddExpensesDTO> Response = Expenses.GenerateMonthlyReport(SearchYear, SearchMonth);

                    if (Response != null)
                    {
                        foreach (var response in Response)
                        {
                            Console.WriteLine($"{response.Category}   {response.Description}   {response.Amount}   Rs.{response.Date}");
                            Console.WriteLine();

                            TotalExpense += response.Amount ?? 0;
                        }

                        Console.WriteLine($"The total expense for Month {SearchMonth} of Year {SearchYear} is Rs.{TotalExpense}");
                        Thread.Sleep(3000);
                    }
                    else
                    {
                        Console.WriteLine($"No Expense Found for Year {SearchYear} and Month {SearchMonth}...");

                        Thread.Sleep(3000);
                    }
                }
                // Method to fetch category report
                else if (SelectedOption == OptionEnum.OptionEnum.CategoryReport.ToString())
                {
                    Console.Write("Enter Category to generate report: ");
                    string? reportCategory = Console.ReadLine();

                    int TotalExpense = 0;

                    if (string.IsNullOrEmpty(reportCategory))
                    {
                        Console.WriteLine("Category can not be empty...");
                        Thread.Sleep(3000);
                        continue;
                    }
                    
                    List<AddExpensesDTO> Response = Expenses.GenerateCategoryReport(reportCategory);

                    if (Response != null)
                    {
                        foreach (var response in Response)
                        {
                            Console.WriteLine($"{response.Category}   {response.Description}   Rs.{response.Amount}   {response.Date}");
                            Console.WriteLine();

                            TotalExpense += response.Amount ?? 0;
                        }

                        Console.WriteLine($"The total expense for Category is Rs.{TotalExpense}");
                        Thread.Sleep(3000);
                    }
                    else
                    {
                        Console.WriteLine($"No Expense Found for {reportCategory}...");

                        Thread.Sleep(3000);
                    }
                }
                // Method to remove expenses
                else if (SelectedOption == OptionEnum.OptionEnum.DeleteExpense.ToString())
                {
                    Console.Write("Enter Category: ");
                    string? removeCategory = Console.ReadLine();
                    Console.Write("Enter Discription: ");
                    string? removeDescription = Console.ReadLine();


                    if (string.IsNullOrEmpty(removeCategory) || string.IsNullOrEmpty(removeDescription))
                    {
                        Console.WriteLine("Category or Description can not be empty...");
                        Thread.Sleep(3000);
                        continue;
                    }

                    string Response = Expenses.RemoveExpenses(removeCategory, removeDescription);

                    
                    Console.WriteLine(Response);

                    Thread.Sleep(3000);
                }

            } while (SelectedOption != OptionEnum.OptionEnum.Exit.ToString());


            Console.WriteLine("Thank you for using ExpensePilot...");
        }
    } 
}