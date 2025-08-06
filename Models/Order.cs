using System;
using System.Collections.Generic;

namespace ChainStoreSalesManagement.Models
{
    /// <summary>
    /// Bảng lưu thông tin đơn hàng.
    /// </summary>
    public class Order
    {
        public int Id { get; set; }
        // Mã khách hàng
        public string? CustomerId { get; set; }
        public ApplicationUser? Customer { get; set; }
        // Cửa hàng thực hiện đơn hàng
        public int StoreId { get; set; }
        public Store? Store { get; set; }
        // Ngày tạo đơn hàng
        public DateTime CreatedAt { get; set; }
        // Tổng tiền
        public decimal TotalAmount { get; set; }
        // Danh sách sản phẩm trong đơn hàng
        public ICollection<OrderDetail>? OrderDetails { get; set; }
    }
}
