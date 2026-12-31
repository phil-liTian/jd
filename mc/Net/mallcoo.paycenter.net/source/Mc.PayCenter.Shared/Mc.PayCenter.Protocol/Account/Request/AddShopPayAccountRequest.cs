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
    /// 添加商户支付账号请求参数
    /// </summary>
    public class AddShopPayAccountRequest : RequestModel, ISearchKey, IRequestValidate
    {

        /// <summary>
        /// 商户Id
        /// </summary>
        public long MchId { get; set; }

        /// <summary>
        /// 商场mallid
        /// </summary>
        public long MallId { get; set; }
        /// <summary>
        /// 商户Id
        /// </summary>
        public long ShopId { get; set; }

        /// <summary>
        /// 支付渠道
        /// </summary>
        public int Channel { get; set; }
        /// <summary>
        ///账号名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        ///业务渠道请求体
        /// </summary>
        public string Body { get; set; }

        /// <summary>
        /// 账号类型
        /// </summary>
        public MerchantAccountType AccountType { get; set; }

        /// <summary>
        /// 应用类型（交易中心）
        /// </summary>
        public int PayTarget { get; set; }

        /// <summary>
        /// 操作人
        /// </summary>
        public string Updator { get; set; }
        /// <summary>
        /// 操作人Id
        /// </summary>
        public long UpdatorId { get; set; }
        /// <summary>
        /// Key值
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return MallId.ToString() + "-" + Name ?? "";
        }
        /// <summary>
        /// 基础验证
        /// </summary>
        /// <returns></returns>
        public bool Validate()
        {
            if (AccountType != MerchantAccountType.Shop && AccountType != MerchantAccountType.Personal)
            {
                return false;
            }

            if (MallId <= 0 || string.IsNullOrEmpty(Body) || Channel != (int)PayChannel.WxPayNew)
            {
                return false;
            }
            if (ShopId > 0 && AccountType != MerchantAccountType.Shop)
            {
                return false;
            }
            if (AccountType == MerchantAccountType.Personal && string.IsNullOrEmpty(Name))
            {
                return false;
            }

            if (ShopId<=0 && MchId<=0 && AccountType != MerchantAccountType.Personal)
            {
                return false;
            }
            return true;
        }
    }
}
