using System.Globalization;

namespace Chapter02;

class Program
{
    static void Main(string[] args)
    {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("en-US");
            const decimal VatRate = 0.07m;
            const decimal DiscountRate = 0.10m;
            const decimal MinimumDiscount = 1000m;
            // TODO 1-3: Input
            Console.Write("Product name: ");
            string? productName = Console.ReadLine();   
            Console.Write("Unit price: ");
            string? priceText = Console.ReadLine();
            Console.Write("Quantity: ");
            string? quantityText = Console.ReadLine(); 

            // TODO 4: Validation
            bool validPrice = decimal.TryParse(priceText, out decimal unitPrice);
            bool validQuantity = int.TryParse(quantityText, out int quantity);
            if (string.IsNullOrWhiteSpace(productName)
                || !validPrice || !validQuantity
                || unitPrice < 0 || quantity <= 0)
            {
                Console.WriteLine("Invalid input.");
                return;
            }

            // TODO 5a: Total and discount
            decimal total = unitPrice * quantity;
            decimal discount = 0m;
            if (total >= MinimumDiscount)
            {
                discount = total * DiscountRate;
            }

            // TODO 5b: VAT and net amount
            decimal subtotal = total - discount;
            decimal vat = (total - discount) * VatRate;
            decimal netAmount = total - discount + vat;
            // TODO 6: Output

            Console.WriteLine($"Product: {productName}");
            Console.WriteLine($"Unit Price: {unitPrice:C}");
            Console.WriteLine($"Quantity: {quantity}");

            Console.WriteLine("==== Product Summary ====");
            Console.WriteLine($"Total: {total:C}");
            Console.WriteLine($"Discount: {discount:C}");
            Console.WriteLine($"Subtotal: {subtotal:C}");
            Console.WriteLine($"VAT: {vat:C}");
            Console.WriteLine($"Net Amount: {netAmount:C}");
        }
    }

