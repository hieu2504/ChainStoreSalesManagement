using Microsoft.AspNetCore.Identity;

namespace ChainStoreSalesManagement.Models
{
    /// <summary>
    /// Người dùng hệ thống, kế thừa từ IdentityUser để sử dụng Identity phân quyền.
    /// </summary>
    public class ApplicationUser : IdentityUser
    {
        // Họ tên người dùng
        public string? FullName { get; set; }
        // Liên kết đến cửa hàng (nếu là nhân viên)
        public int? StoreId { get; set; }
    }
}
