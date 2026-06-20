using System.ComponentModel.DataAnnotations;

namespace baithi.Models
{
    public class PhuongXa()
    {
        [Key]
        public string MaPhuongXa{ get; set;} = default!;
        public string TenPhuongXa{ get; set;} = default!;

         public string MaTinh{ get; set;} = default!;
         public virtual TinhThanh? TinhThanh{get;set;} = default!;

    }
}