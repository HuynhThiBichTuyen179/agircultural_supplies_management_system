using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QLVTNN.Data.Entities
{
    [Table("PhieuThuNo")]
    public class PhieuThuNo
    {
        [Key]
        [StringLength(20)]
        public string MaPT { get; set; }

        [StringLength(20)]
        public string MaHD { get; set; }

        [StringLength(20)]
        public string MaKH { get; set; }

        [StringLength(20)]
        public string MaNV { get; set; }

        public DateTime NgayThu { get; set; }
        public decimal TienThu { get; set; }

        [StringLength(500)]
        public string GhiChu { get; set; }
    }
}
