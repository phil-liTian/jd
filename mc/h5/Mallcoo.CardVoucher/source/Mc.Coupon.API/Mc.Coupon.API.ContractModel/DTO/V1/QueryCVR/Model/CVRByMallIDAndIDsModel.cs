using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.QueryCVR
{
    /// <summary>
    /// 通过商场ID+券模板ID查询券模板接口 回参
    /// </summary>
    public class CVRByMallIDAndIDsModel
    {
        public List<CVRByMallIDAndIDs> CVRModelList { get; set; }
    }
}
