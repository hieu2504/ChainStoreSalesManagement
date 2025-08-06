using System;

namespace ChainStoreSalesManagement.Models
{
    /// <summary>
    /// Bảng lưu danh mục sản phẩm, dùng để phân loại sản phẩm.
    /// </summary>
    public class ProductCategory
    {
        public int Id { get; set; }
        // Tên danh mục
        public string? Name { get; set; }
        // Mô tả danh mục
        public string? Description { get; set; }
        // Danh sách sản phẩm thuộc danh mục
        public ICollection<Product>? Products { get; set; }
        // Trạng thái hoạt động
        public bool IsActive { get; set; } = true;
        // Ngày tạo
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        // Người tạo
        public string? CreatedBy { get; set; }
        // Ngày cập nhật
        public DateTime? UpdatedAt { get; set; }
        // Người cập nhật
        public string? UpdatedBy { get; set; }
        // Đường dẫn ảnh đại diện
        public string? ImageUrl { get; set; }
    }
}
