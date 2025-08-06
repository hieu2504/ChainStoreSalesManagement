namespace ChainStoreSalesManagement.Models
{
    /// <summary>
    /// Bảng lưu thông tin cửa hàng trong hệ thống chuỗi cửa hàng.
    /// </summary>
    public class Store
    {
        public int Id { get; set; }
        // Tên cửa hàng
        public string? Name { get; set; }
        // Địa chỉ cửa hàng
        public string? Address { get; set; }
        // Số điện thoại liên hệ
        public string? PhoneNumber { get; set; }
        // Chủ cửa hàng (ShopOwner) - navigation đến ApplicationUser
        public string? OwnerId { get; set; }
        public ApplicationUser? Owner { get; set; }
        // Danh sách nhân viên (ApplicationUser có StoreId = Store.Id)
        public ICollection<ApplicationUser>? Employees { get; set; }
    }
}
