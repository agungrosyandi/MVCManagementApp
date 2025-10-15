using Microsoft.AspNetCore.Mvc;
using UseCases.Interface.Transactions;

namespace MVCApp.ViewComponents;

[ViewComponent]
public class TransactionsViewComponent(IGetTodayTransactions getTodayTransactionsUseCase) : ViewComponent
{
    public IViewComponentResult Invoke(string userName)
    {
        var transactions = getTodayTransactionsUseCase.Execute(userName);

        return View(transactions);
    }
}
