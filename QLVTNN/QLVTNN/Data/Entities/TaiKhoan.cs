using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QLVTNN.Data.Entities
{
    [Table("TaiKhoan")]
    public class TaiKhoan
    {
        [Key]
        [StringLength(50)]
        public string TenTK { get; set; }

        [StringLength(100)]
        public string MatKhau { get; set; }

        [StringLength(50)]
        public string Quyen { get; set; }

        [StringLength(20)]
        public string MaNV { get; set; }

        [ForeignKey(nameof(MaNV))]
        public virtual NhanVien NhanVien { get; set; }
    }
}
