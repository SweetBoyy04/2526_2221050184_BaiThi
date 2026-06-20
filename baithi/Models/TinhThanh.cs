using System.ComponentModel.DataAnnotations;

namespace baithi.Models
{
    public class TinhThanh()
    {
        [Key]
        public string MaTinh{ get; set;} = default!;
        public string TenTinh{ get; set;} = default!;

        public virtual ICollection<PhuongXa>? PhuongXas{get;set;}

    }
}