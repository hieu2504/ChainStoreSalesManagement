using System;

namespace ChainStoreSalesManagement.Models
{
    /// <summary>
    /// Bảng lưu báo cáo bán hàng cá nhân hoặc tổng hợp.
    /// </summary>
    public class SaleReport
    {
        public int Id { get; set; }
        // Người lập báo cáo
        public string? UserId { get; set; }
        public ApplicationUser? User { get; set; }
        // Cửa hàng liên quan
        public int StoreId { get; set; }
        public Store? Store { get; set; }
        // Ngày lập báo cáo
        public DateTime ReportDate { get; set; }
        // Tổng doanh thu
        public decimal TotalRevenue { get; set; }
    }
}
