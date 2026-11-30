public class Cashier {
    int customer { get; set; }
    int n { get; set; }
    int discount { get; set; }
    Dictionary<int, int> prices { get; set; }

    public Cashier(int n, int discount, int[] products, int[] prices) {
        this.customer = 0;
        this.n = n;
        this.discount = discount;
        this.prices = new Dictionary<int, int>();

        for (int i = 0; i < products.Length; i++)
            this.prices[products[i]] = prices[i];
    }
    
    public double GetBill(int[] product, int[] amount) {
        this.customer++;
        double result = 0;
        double discount = this.customer % n == 0 ? (100d - this.discount) / 100 : 1;

        for (int i = 0; i < product.Length; i++)
            result += amount[i] * this.prices[product[i]] * discount;
        
        return result;
    }
}

/**
 * Your Cashier object will be instantiated and called as such:
 * Cashier obj = new Cashier(n, discount, products, prices);
 * double param_1 = obj.GetBill(product,amount);
 */