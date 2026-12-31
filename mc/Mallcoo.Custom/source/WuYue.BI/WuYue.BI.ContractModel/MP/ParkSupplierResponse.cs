using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WuYue.BI.ContractModel.MP
{
    public class GetParkSupplierListResponse : ResponseModel<ParkSupplierListModel>
    {

    }

    public class GetParkSupplierResponse : ResponseModel<ParkSupplierModel>
    {

    }
    public class ParkSupplierListModel
    {
        public long Count { get; set; }
        public IEnumerable<ParkSupplierModel> Items { get; set; }
    }
    public class ParkSupplierModel
    {
        public long ID { get; set; }
        public string SupplierName { get; set; }
        ///// <summary>
        ///// 创建人
        ///// </summary>
        //public long CreatorID { get; set; }

        ///// <summary>
        ///// 创建人
        ///// </summary>
        //public string Creator { get; set; }

        ///// <summary>
        ///// 记录时间
        ///// </summary>
        //public DateTime CreateTime { get; set; }

        ///// <summary>
        ///// 更新人ID
        ///// </summary>
        //public long UpdatorID { get; set; }

        ///// <summary>
        ///// 更新人
        ///// </summary>
        //public string Updator { get; set; }

        ///// <summary>
        ///// 更新时间
        ///// </summary>
        //public DateTime UpdateTime { get; set; }
    }
}
