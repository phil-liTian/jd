using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V3.Coupon
{
    /// <summary>
    /// 获取券投放数据接口入参【V3】
    /// </summary>
    public class GetPutInAllParam : BaseParam
    {
        /// <summary>
        /// 投放ID集合
        /// </summary>
        public List<string> PICMIDList { get; set; }

        /// <summary>
        /// 每页展示条数
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        /// 当前页数
        /// </summary>
        public int PageIndex { get; set; }

        /// <summary>
        /// 构造函数
        /// </summary>
        public GetPutInAllParam()
        {
            PageSize = 20;
            PageIndex = 1;
        }
    }
}
