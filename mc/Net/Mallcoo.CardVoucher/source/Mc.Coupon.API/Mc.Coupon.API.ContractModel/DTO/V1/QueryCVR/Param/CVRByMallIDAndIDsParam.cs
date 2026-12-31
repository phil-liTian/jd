using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Coupon.API.ContractModel.DTO.V1.QueryCVR
{
    /// <summary>
    /// 通过商场ID+券模板ID查询券模板接口 入参
    /// </summary>
    public class CVRByMallIDAndIDsParam : BaseParam
    {
        /// <summary>
        /// 需要查询的券模板入参集合
        /// </summary>
        public List<CVRSearch> CVRSearchList { get; set; }
    }

    /// <summary>
    /// 
    /// </summary>
    public class CVRSearch
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }


        /// <summary>
        /// 券模板ID
        /// </summary>
        public long CVRID { get; set; }
    }
}
