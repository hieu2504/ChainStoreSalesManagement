namespace ChainStoreSalesManagement.Models
{
    /// <summary>
    /// Bảng lưu thông tin thanh toán đơn hàng.
    /// </summary>
    public class Payment
    {
        public int Id { get; set; }
        // Đơn hàng liên quan
        public int OrderId { get; set; }
        public Order? Order { get; set; }
        // Số tiền thanh toán
        public decimal Amount { get; set; }
        // Thời gian thanh toán
        public DateTime PaidAt { get; set; }
        // Phương thức thanh toán (VNPAY, tiền mặt, ...)
        public string Method { get; set; } = string.Empty;
        // Trạng thái thanh toán
        public string Status { get; set; } = string.Empty;
        // Mã giao dịch cổng thanh toán (nếu có)
        public string? GatewayTransactionId { get; set; }
    }
}
