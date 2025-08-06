namespace ChainStoreSalesManagement.Models
{
    /// <summary>
    /// Bảng lưu thông tin khách hàng.
    /// </summary>
    public class Customer
    {
        public int Id { get; set; }
        // Họ tên khách hàng
        public string Name { get; set; }
        // Số điện thoại
        public string PhoneNumber { get; set; }
        // Email
        public string Email { get; set; }
        // Địa chỉ
        public string Address { get; set; }
        // Danh sách đơn hàng
        public ICollection<Order> Orders { get; set; }
    }
}
