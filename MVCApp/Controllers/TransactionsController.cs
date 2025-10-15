using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MVCApp.ViewModels;
using UseCases.Interface.Transactions;

namespace MVCApp.Controllers;

//[Authorize(Policy = "Cashiers")]
public class TransactionsController(ISearchTransactions searchTransactionsUseCase) : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        var transactionsViewModel = new TransactionsViewModel();

        return View(transactionsViewModel);
    }

    [HttpGet]
    public IActionResult Search(TransactionsViewModel transactionsViewModel)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var transactions = searchTransactionsUseCase.Execute(
              transactionsViewModel.CashierName ?? string.Empty,
              transactionsViewModel.StartDate,
              transactionsViewModel.EndDate);

        transactionsViewModel.Transactions = transactions;

        return View("Index", transactionsViewModel);
    }
}
