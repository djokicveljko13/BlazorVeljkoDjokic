using BlazorVeljkoDjokic.Data;

namespace BlazorVeljkoDjokic
{
    public static class SD
    {
        public const string Role_Admin = "Admin";
        public const string Role_User = "User";

        public static string StatusPending="Na čekanju";
        public static string StatusApproved="Odobreno";

        public static List<OrderDetail> ConvertShoppingCartToOrderDetail(List<ShoppingCart> shoppingCarts)
        {

            List<OrderDetail> orderDetails = new List<OrderDetail>();
            foreach (var carts in shoppingCarts)
            {
                OrderDetail orderDetail = new OrderDetail()
                {
                    ProductId = carts.ProductId,
                    Count = carts.Count,
                    Price = Convert.ToDouble(carts.Product.Price),
                    ProductName = carts.Product.Name


                };
                orderDetails.Add(orderDetail);
            }
            return orderDetails;

        }

    }
}
