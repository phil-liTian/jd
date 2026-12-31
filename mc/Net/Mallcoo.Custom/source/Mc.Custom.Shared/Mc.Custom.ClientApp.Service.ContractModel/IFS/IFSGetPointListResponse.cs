using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.IFS
{
    public class IFSGetPointListResponse : ResponseModel<IEnumerable<IFSPointListItemModel>>
    {
        public IFSGetPointListResponse()
        {

        }
    }

    public class IFSPointListItemModel
    {
        public double Bonus { get; set; }
        public bool IsConsume { get; set; }
        public string BonusType { get; set; }
        public string ShopName { get; set; }
        public string Desc { get; set; }
        public DateTime? BonusTime { get; set; }
    }
}
