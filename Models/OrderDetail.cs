namespace ChainStoreSalesManagement.Models
{
    /// <summary>
    /// Bảng chi tiết sản phẩm trong đơn hàng.
    /// </summary>
    public class OrderDetail
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public Order? Order { get; set; }
        public int ProductId { get; set; }
        public Product? Product { get; set; }
        // Số lượng mua
        public int Quantity { get; set; }
        // Giá tại thời điểm mua
        public decimal Price { get; set; }
    }
}
