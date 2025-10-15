using System.ComponentModel.DataAnnotations;
using CoreBusiness.Model;

namespace MVCApp.ViewModels;

public class TransactionsViewModel
{
    [Display(Name = "Cashier Name")]
    public string? CashierName { get; set; }

    [Display(Name = "Start Date")]
    public DateTime StartDate { get; set; } = DateTime.UtcNow;

    [Display(Name = "End Date")]
    public DateTime EndDate { get; set; } = DateTime.UtcNow;

    public IEnumerable<Transaction> Transactions { get; set; } = new List<Transaction>();
}
