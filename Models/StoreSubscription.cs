namespace ChainStoreSalesManagement.Models
{
    /// <summary>
    /// Bảng liên kết giữa Store và SubscriptionPlan, lưu lịch sử đăng ký gói của cửa hàng.
    /// </summary>
    public class StoreSubscription
    {
        public int Id { get; set; }
        public int StoreId { get; set; }
        public Store Store { get; set; }
        public int SubscriptionPlanId { get; set; }
        public SubscriptionPlan SubscriptionPlan { get; set; }
        // Ngày bắt đầu
        public DateTime StartDate { get; set; }
        // Ngày kết thúc
        public DateTime EndDate { get; set; }
        // Trạng thái (Active, Expired, ...)
        public string Status { get; set; }
    }
}
