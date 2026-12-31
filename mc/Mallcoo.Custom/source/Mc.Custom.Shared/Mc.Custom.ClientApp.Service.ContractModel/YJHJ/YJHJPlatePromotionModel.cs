using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.YJHJ
{
    /// <summary>
    /// 查询 车牌 优惠
    /// </summary>
    public class PlatePromotionRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// MallID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 车牌号
        /// </summary>
        public string PlateNo { get; set; }

        /// <summary>
        /// Uid
        /// </summary>
        public long UID { get; set; }

        /// <summary>
        /// 生成查询参数
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return string.Format($"MallID:{MallID},PlateNo:{PlateNo},UID:{UID}");
        }
    }
    /// <summary>
    /// 车牌优惠返回参数
    /// </summary>
    public class PlatePromotionResponse : ResponseModel<PlatePromotionModel>
    {

    }
    /// <summary>
    /// 车牌可用优惠金额
    /// </summary>
    public class PlatePromotionModel
    {
        /// <summary>
        /// 优惠金额
        /// </summary>
        public string Amount { get; set; }
    }

}
