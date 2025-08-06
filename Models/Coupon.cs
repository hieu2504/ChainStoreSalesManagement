namespace ChainStoreSalesManagement.Models
{
    /// <summary>
    /// Bảng lưu thông tin mã giảm giá/coupon.
    /// </summary>
    public class Coupon
    {
        public int Id { get; set; }
        // Mã coupon
        public string Code { get; set; } = string.Empty;
        // Mô tả
        public string? Description { get; set; }
        // Giá trị giảm giá (theo % hoặc số tiền)
        public decimal DiscountValue { get; set; }
        // Loại giảm giá (Percent/Amount)
        public string DiscountType { get; set; } = string.Empty;
        // Ngày bắt đầu
        public DateTime StartDate { get; set; }
        // Ngày kết thúc
        public DateTime EndDate { get; set; }
        // Số lượng còn lại
        public int Quantity { get; set; }
        // Cửa hàng áp dụng
        public int StoreId { get; set; }
        public Store? Store { get; set; }
    }
}
