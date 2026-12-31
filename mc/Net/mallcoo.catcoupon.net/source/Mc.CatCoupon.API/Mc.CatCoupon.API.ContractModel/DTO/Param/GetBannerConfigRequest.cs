using Mc.CatCoupon.API.ContractModel.DTO;
using Mc.CatCoupon.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CatCoupon.API.ContractModel
{
    /// <summary>
    /// 获取banner配置
    /// </summary>
    public class GetBannerConfigRequest : BaseParam, ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 当前环境
        /// </summary>
        public MenuChannel Source { get; set; }

        /// <summary>
        /// 查询key
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return MallId.ToString();
        }
    }
}
