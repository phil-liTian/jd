using Mc.CatCoupon.API.ContractModel.DTO;
using Mc.CatCoupon.Enum;
using Raven.Rpc.IContractModel;

namespace Mc.CatCoupon.API.ContractModel
{
    /// <summary>
    /// 设置banner例外商场
    /// </summary>
    public class SetExceptMallRequest : BaseParam, ISearchKey
    {
        /// <summary>
        /// mallid
        /// </summary>
        public long MallId { get; set; }

        /// <summary>
        /// 渠道
        /// </summary>
        public MenuChannel Source { get; set; }

        /// <summary>
        /// 是否是例外
        /// </summary>
        public bool IsExcept { get; set; }

        /// <summary>
        /// search key
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return MallId.ToString();
        }
    }
}
