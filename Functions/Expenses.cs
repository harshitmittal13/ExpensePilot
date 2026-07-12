using Expense_Tracker_Pro.DTO;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace Expense_Tracker_Pro.Functions
{
    public class Expenses
    {
        // Method to add expenses
        public static string AddExpenses(AddExpensesDTO objRequestDetails)
        {
            string folderPath = Path.Combine(AppContext.BaseDirectory, "DataStore");

            Directory.CreateDirectory(folderPath);

            string filePath = Path.Combine(folderPath, "Expenses.json");

            List<AddExpensesDTO> expenses = new();

            if (File.Exists(filePath))
            {
                string existingJson = File.ReadAllText(filePath);

                if (!string.IsNullOrWhiteSpace(existingJson))
                {
                    expenses = JsonSerializer.Deserialize<List<AddExpensesDTO>>(existingJson)
                               ?? new List<AddExpensesDTO>();
                }
            }

            expenses.Add(objRequestDetails);

            string jsonExpenseDetails = JsonSerializer.Serialize(expenses, new JsonSerializerOptions
            {
                WriteIndented = true
            });

            File.WriteAllText(filePath, jsonExpenseDetails);

            return "Expense added successfully";
        }

        // Method to view expenses
        public static List<AddExpensesDTO> ViewExpenses()
        {
            string folderPath = Path.Combine(AppContext.BaseDirectory, "DataStore");

            Directory.CreateDirectory(folderPath);

            string filePath = Path.Combine(folderPath, "Expenses.json");

            List<AddExpensesDTO> expenses = new();

            if (File.Exists(filePath))
            {
                string existingJson = File.ReadAllText(filePath);

                if (!string.IsNullOrWhiteSpace(existingJson))
                {
                    expenses = JsonSerializer.Deserialize<List<AddExpensesDTO>>(existingJson)
                               ?? new List<AddExpensesDTO>();
                }
            }

            return expenses;
        }

        // Method to search expenses
        public static List<AddExpensesDTO> SearchExpenses(string? SearchCategory)
        {
            string folderPath = Path.Combine(AppContext.BaseDirectory, "DataStore");

            Directory.CreateDirectory(folderPath);

            string filePath = Path.Combine(folderPath, "Expenses.json");

            List<AddExpensesDTO> expenses = new();

            if (File.Exists(filePath))
            {
                string existingJson = File.ReadAllText(filePath);

                if (!string.IsNullOrWhiteSpace(existingJson))
                {
                    expenses = JsonSerializer.Deserialize<List<AddExpensesDTO>>(existingJson)
                               ?? new List<AddExpensesDTO>();
                }
            }

            List<AddExpensesDTO> filterExpenseList = new List<AddExpensesDTO>();

            foreach (var expense in expenses) 
            {
                if (expense?.Category?.ToLower() == SearchCategory?.ToLower()) 
                {
                    filterExpenseList.Add(expense);
                }
            }

            return filterExpenseList;
        }

        // Method to generate monthly report
        public static List<AddExpensesDTO> GenerateMonthlyReport(int searchYear, int searchMonth)
        {
            string folderPath = Path.Combine(AppContext.BaseDirectory, "DataStore");

            Directory.CreateDirectory(folderPath);

            string filePath = Path.Combine(folderPath, "Expenses.json");

            List<AddExpensesDTO> expenses = new();

            if (File.Exists(filePath))
            {
                string existingJson = File.ReadAllText(filePath);

                if (!string.IsNullOrWhiteSpace(existingJson))
                {
                    expenses = JsonSerializer.Deserialize<List<AddExpensesDTO>>(existingJson)
                               ?? new List<AddExpensesDTO>();
                }
            }

            List<AddExpensesDTO> filterExpenseList = new List<AddExpensesDTO>();

            foreach (var expense in expenses)
            {
                if (expense.Date.Month == searchMonth && expense.Date.Year == searchYear)
                {
                    filterExpenseList.Add(expense);
                }
            }

            return filterExpenseList;
        }

        // Method to generate category report
        public static List<AddExpensesDTO> GenerateCategoryReport(string reportCategory)
        {
            string folderPath = Path.Combine(AppContext.BaseDirectory, "DataStore");

            Directory.CreateDirectory(folderPath);

            string filePath = Path.Combine(folderPath, "Expenses.json");

            List<AddExpensesDTO> expenses = new();

            if (File.Exists(filePath))
            {
                string existingJson = File.ReadAllText(filePath);

                if (!string.IsNullOrWhiteSpace(existingJson))
                {
                    expenses = JsonSerializer.Deserialize<List<AddExpensesDTO>>(existingJson)
                               ?? new List<AddExpensesDTO>();
                }
            }

            List<AddExpensesDTO> filterExpenseList = new List<AddExpensesDTO>();

            foreach (var expense in expenses)
            {
                if (expense.Category.ToLower() == reportCategory.ToLower())
                {
                    filterExpenseList.Add(expense);
                }
            }

            return filterExpenseList;
        }

        // Method to Remove expenses
        public static string RemoveExpenses(string? removeCategory, string? removeDescription)
        {
            string folderPath = Path.Combine(AppContext.BaseDirectory, "DataStore");

            Directory.CreateDirectory(folderPath);

            string filePath = Path.Combine(folderPath, "Expenses.json");

            List<AddExpensesDTO> expenses = new();

            if (File.Exists(filePath))
            {
                string existingJson = File.ReadAllText(filePath);

                if (!string.IsNullOrWhiteSpace(existingJson))
                {
                    expenses = JsonSerializer.Deserialize<List<AddExpensesDTO>>(existingJson)
                               ?? new List<AddExpensesDTO>();
                }
            }

            AddExpensesDTO? tempExpense = null;

            foreach(AddExpensesDTO expense in expenses)
            {
                if(expense.Category.ToLower() == removeCategory && expense.Description.ToLower() == removeDescription)
                {
                    tempExpense = expense;
                }
            }

            if (tempExpense == null)
            {
                return ($"Expense not found with category {removeCategory} and description {removeDescription}");
            }

            expenses.Remove(tempExpense);

            string jsonExpenseDetails = JsonSerializer.Serialize(expenses, new JsonSerializerOptions
            {
                WriteIndented = true
            }); 

            File.WriteAllText(filePath, jsonExpenseDetails);

            return "Expense removed successfully";
        }
    }
}
