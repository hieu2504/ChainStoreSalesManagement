namespace ChainStoreSalesManagement.Models
{
    /// <summary>
    /// Bảng lưu log lỗi hệ thống.
    /// </summary>
    public class ErrorLog
    {
        public int Id { get; set; }
        // Thời gian lỗi
        public DateTime Timestamp { get; set; }
        // Mô tả lỗi
        public string Message { get; set; }
        // StackTrace
        public string? StackTrace { get; set; }
        // Người thực hiện (nếu có)
        public string? UserId { get; set; }
        public ApplicationUser? User { get; set; }
    }
}
