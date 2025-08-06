using System;

namespace ChainStoreSalesManagement.Models
{
    /// <summary>
    /// Bảng lưu yêu cầu nhập hàng từ Cashier/ShopOwner.
    /// </summary>
    public class RestockRequest
    {
        public int Id { get; set; }
        // Sản phẩm cần nhập
        public int ProductId { get; set; }
        public Product Product { get; set; }
        // Số lượng yêu cầu
        public int Quantity { get; set; }
        // Người yêu cầu
        public string? RequesterId { get; set; }
        public ApplicationUser Requester { get; set; }
        // Ngày yêu cầu
        public DateTime RequestDate { get; set; }
        // Trạng thái xử lý
        public string Status { get; set; }
    }
}
