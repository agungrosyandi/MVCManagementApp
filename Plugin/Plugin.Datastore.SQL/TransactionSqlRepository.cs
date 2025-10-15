using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using CoreBusiness.Model;
using Microsoft.EntityFrameworkCore;
using Plugin.Datastore.SQL.Database;
using UseCases.Interface.DataStorePluginInterface;

namespace Plugin.Datastore.SQL;

public class TransactionSqlRepository : ITransactionRepository
{
    private readonly AppDbContext db;

    public TransactionSqlRepository(AppDbContext db)
    {
        this.db = db;
    }

    public void Add(string cashierName, int productId, string productName, double price, int beforeQty, int soldQty)
    {
        var transaction = new Transaction
        {
            ProductId = productId,
            ProductName = productName,
            TimeStamp = DateTime.UtcNow,
            Price = price,
            BeforeQuantity = beforeQty,
            SoldQuantity = soldQty,
            CashierName = cashierName,
        };

        db.Transactions.Add(transaction);

        db.SaveChanges();
    }

    public IEnumerable<Transaction> GetByDayAndCashier(string cashierName, DateTime date)
    {
        if (string.IsNullOrWhiteSpace(cashierName))
        {
            return db.Transactions.Where(x => x.TimeStamp.Date == date);
        }
        else
        {
            return db.Transactions.Where(x =>
                EF.Functions.Like(x.CashierName, $"%{cashierName}") &&
                x.TimeStamp.Date == date.Date);
        }
    }

    public IEnumerable<Transaction> Search(string cashierName, DateTime startDate, DateTime endDate)
    {
        if (string.IsNullOrWhiteSpace(cashierName))
        {
            return db.Transactions.Where(x =>
                x.TimeStamp.Date >= startDate.Date &&
                x.TimeStamp.Date <= endDate.Date);
        }
        else
        {
            return db.Transactions.Where(x =>
                EF.Functions.Like(x.CashierName, $"%{cashierName}") &&
                x.TimeStamp.Date >= startDate.Date &&
                x.TimeStamp.Date <= endDate.Date);
        }
    }
}
