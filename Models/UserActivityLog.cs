using System;

namespace ChainStoreSalesManagement.Models
{
    /// <summary>
    /// Bảng lưu lịch sử hoạt động của người dùng (SuperAdmin, ShopOwner, Cashier, Sale)
    /// </summary>
    public class UserActivityLog
    {
        public int Id { get; set; }
        // Người thực hiện
        public string UserId { get; set; }
        public ApplicationUser User { get; set; }
        // Mô tả hoạt động
        public string Activity { get; set; }
        // Thời gian thực hiện
        public DateTime Timestamp { get; set; }
    }
}
