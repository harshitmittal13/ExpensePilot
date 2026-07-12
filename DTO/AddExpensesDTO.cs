using System;
using System.Collections.Generic;
using System.Text;

namespace Expense_Tracker_Pro.DTO
{
    public class AddExpensesDTO
    {
        public int? Amount { get; set; } = 0;
        public string? Category { get; set; } = string.Empty;
        public string? Description { get; set; } = String.Empty;
        public DateOnly Date { get; set; }
    }
}
