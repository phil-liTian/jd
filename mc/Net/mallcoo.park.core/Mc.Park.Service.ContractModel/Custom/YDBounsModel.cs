using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Park.Service.ContractModel
{
    public class YDBounsModel
    {
    }

    #region 优惠配置
    public class YDBonusGetRightSetRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 请求戳
        /// </summary>
        public string ReqUnix { get; set; }

        public string GetSearchKey()
        {
            return $"{MallID}";
        }
    }

    /// <summary>
    /// 优惠配置
    /// </summary>
    public class YDBonusSetModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }
        
        /// <summary>
        /// 商场Logo
        /// </summary>
        public string MallLogo { get; set; }

        /// <summary>
        /// 商场电话
        /// </summary>
        public string MallTel { get; set; }

        /// <summary>
        /// 渠道来源
        /// </summary>
        public string ChannelSource { get; set; }

        /// <summary>
        /// 合作者标识
        /// </summary>
        public string PartnerId { get; set; }

        /// <summary>
        /// 标题配置
        /// </summary>
        public string Title { get; set; }

        /// <summary>
        /// 规则明细
        /// </summary>
        public string RuleContent { get; set; }

    }

    public class YDBonusGetRightSetResponse : ResponseModel<YDBonusSetModel>
    {
    }
    #endregion

    public class YDBonusUseInfoModel
    {
        /// <summary>
        /// 积分
        /// </summary>
        public int Bonus { get; set; }

        /// <summary>
        /// 金额
        /// </summary>
        public int Amount { get; set; }

        /// <summary>
        /// 状态
        /// </summary>
        public int Status { get; set; }

        /// <summary>
        /// 兑换时间
        /// </summary>
        public string ExchageTime { get; set; }

        /// <summary>
        /// 兑换结果
        /// </summary>
        public string ExchangeResult { get; set; }
    }

    public class YDBonusGetUseListResponse : ResponseModel<List<YDBonusUseInfoModel>>
    {
    }

    public class YDBonusGetResultResponse : ResponseModel<YDBonusUseInfoModel>
    {
    }

    public class YDBonusNotifyResquest : RequestModel
    {
        public string partnerId { get; set; }
        public string requestId { get; set; }
        public string reqTime { get; set; }
        public string mobile { get; set; }
        public string orderId { get; set; }
        public string orderTime { get; set; }
        public string pointType { get; set; }
        public string orderStatus { get; set; }
        public string productType { get; set; }
        public string productList { get; set; }
        public string Sign { get; set; }
        public string filedMsg { get; set; }
    }

    public class YDBounsProduct
    {
        public string productId { get; set; }
        public string points { get; set; }
    }


}
