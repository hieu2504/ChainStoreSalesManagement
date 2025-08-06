namespace ChainStoreSalesManagement.Models
{
    /// <summary>
    /// Bảng lưu các gói đăng ký sử dụng hệ thống cho cửa hàng.
    /// </summary>
    public class SubscriptionPlan
    {
        public int Id { get; set; }
        // Tên gói
        public string Name { get; set; } = string.Empty;
        // Mô tả gói
        public string? Description { get; set; }
        // Giá gói
        public decimal Price { get; set; }
        // Thời hạn (tháng)
        public int DurationMonths { get; set; }
        // Ngày tạo
        public DateTime CreatedAt { get; set; }
        // Ngày cập nhật
        public DateTime? UpdatedAt { get; set; }
    }
}
