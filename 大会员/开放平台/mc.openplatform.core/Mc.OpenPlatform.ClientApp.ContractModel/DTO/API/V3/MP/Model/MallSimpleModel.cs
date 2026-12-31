using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V3.MP
{
    /// <summary>
    /// 用户商场
    /// </summary>
    public class MallSimpleModel
    {
        public long MainID { get; set; }

        public long MallID { get; set; }

        public long PrivateCRMMallID { get; set; }

        public string Name { get; set; }
    }
}
