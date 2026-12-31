using Mc.PayCenter.Enum;
using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.PayCenter.Protocol
{
    /// <summary>
    /// 标记线下渠道用户授权
    /// </summary>
    public class SignUserAuthRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserId { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 店铺ID
        /// </summary>
        public long ShopId { get; set; }

        /// <summary>
        /// appId
        /// </summary>
        public string AppId { get; set; }

        /// <summary>
        /// 渠道用户Id
        /// </summary>
        public string OpenId { get; set; }

        /// <summary>
        /// 签约状态
        /// </summary>
        public AuthorizeState AuthorizeState { get; set; }

        /// <summary>
        /// 线下支付渠道
        /// </summary>
        public OffLinePayChannel OffLinePayChannel { get; set; }
        /// <summary>
        /// 授权时间
        /// </summary>
        public DateTime? AuthorizeTime { get; set; }
        /// <summary>
        ///微信小程序openId
        /// </summary>
        public string WxMiniOpenId { get; set; }

        /// <summary>
        /// tracing查询字段
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return UserId.ToString();
        }
    }
}
