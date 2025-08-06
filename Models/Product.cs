namespace ChainStoreSalesManagement.Models
{
    /// <summary>
    /// Bảng lưu thông tin sản phẩm.
    /// </summary>
    public class Product
    {
        public int Id { get; set; }
        // Tên sản phẩm
        public string Name { get; set; } = string.Empty;
        // Mô tả sản phẩm
        public string? Description { get; set; }
        // Giá bán
        public decimal Price { get; set; }
        // Số lượng tồn kho
        public int Stock { get; set; }
        // Mã vạch sản phẩm (barcode)
        public string? Barcode { get; set; }
        // Serial sản phẩm (dùng cho bảo hành, đổi trả)
        public string? SerialNumber { get; set; }
        // Ngày tạo sản phẩm
        public DateTime CreatedAt { get; set; }
        // Ngày cập nhật cuối
        public DateTime? UpdatedAt { get; set; }
        // Người tạo
        public string? CreatedBy { get; set; }
        // Người cập nhật
        public string? UpdatedBy { get; set; }
        // Trạng thái sản phẩm (Active, Inactive, Warranty, ...)
        public string Status { get; set; } = "Active";
        // Danh mục sản phẩm
        public int ProductCategoryId { get; set; }
        public ProductCategory? ProductCategory { get; set; }
        // Cửa hàng sở hữu sản phẩm
        public int StoreId { get; set; }
        public Store? Store { get; set; }
        // Danh sách ảnh sản phẩm
        public ICollection<ProductImage>? ProductImages { get; set; }
    }
}
