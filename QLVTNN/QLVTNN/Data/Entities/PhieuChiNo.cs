using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QLVTNN.Data.Entities
{
    [Table("PhieuChiNo")]
    public class PhieuChiNo
    {
        [Key]
        [StringLength(20)]
        public string MaPhieuChi { get; set; }

        public DateTime NgayChi { get; set; }

        [StringLength(20)]
        public string MaNCC { get; set; }

        [StringLength(20)]
        public string MaNV { get; set; }

        public decimal SoTienChi { get; set; }

        [StringLength(500)]
        public string GhiChu { get; set; }

        [StringLength(20)]
        public string MaPN { get; set; }
    }
}
