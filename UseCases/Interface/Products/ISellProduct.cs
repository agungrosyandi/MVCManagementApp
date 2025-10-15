namespace UseCases.Interface.Products;

public interface ISellProduct
{
    void Execute(string cashierName, int productId, int qtyToSell);
}
