using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.GYYSFZ
{
    /// <summary>
    /// 贵阳云上方舟扫码登录
    /// </summary>
    public class IbdbotsQRLoginRequest : RequestModel, ISearchKey
    {
        public long MallID { get; set; }
        public string Device { get; set; }
        public string Mobile { get; set; }
        /// <summary>
        /// 是否VIP 0是，1否
        /// </summary>
        public string vipFlag { get; set; }
        public string GetSearchKey()
        {
            return $"mid:{MallID},mobile:{Mobile}";
        }
    }

    public class DiscountConfigRequest : RequestModel, ISearchKey
    {
        //
        // 摘要:
        //     卡号
        public string CardNO { get; set; }
        //
        // 摘要:
        //     商场ID
        public long MallID { get; set; }
        //
        // 摘要:
        //     手机
        public string Mobile { get; set; }
        //
        // 摘要:
        //     用户ID
        public long UserID { get; set; }

        public string GetSearchKey()
        {
            return $"mid:{MallID},mobile:{Mobile}";
        }

    }

    /// <summary>
    /// 卡等级 折扣
    /// </summary>
    public class DiscountConfigResponse : ResponseModel<DiscountConfigModel>
    {

    }

    /// <summary>
    /// 卡等级 折扣
    /// </summary>
    public class DiscountInfoResponse : ResponseModel<CardDiscountConfigModel>
    {

    }

    public class DiscountConfigModel
    {
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 卡等级对应折扣信息
        /// </summary>
        public List<CardDiscountConfigModel> CardDiscountList { get; set; }
    }


    public class CardDiscountConfigModel
    {
        public long CardID { get; set; }

        /// <summary>
        /// 卡标题
        /// </summary>
        public string CardTitle { get; set; }

        /// <summary>
        /// 卡Code
        /// </summary>
        public string CardCode { get; set; }

        /// <summary>
        /// 等级
        /// </summary>
        public int CardLevel { get; set; }

        /// <summary>
        /// 折扣
        /// </summary> 
        public float CardDiscount { get; set; } 
    }


}
