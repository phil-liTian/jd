using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Coupon.Model
{
    public class GetCouponListByMarketingProductIDResult
    {
        /// <summary>
        /// 数量
        /// </summary>
        public long Count { get; set; }

        /// <summary>
        /// 券列表
        /// </summary>
        public List<GetCouponListByMarketingProductIDModel> Coupons { get; set; }
    }

    public class GetCouponListByMarketingProductIDModel
    {
        /// <summary>
        /// 营销产品ID
        /// </summary>
        public string MarketingProductID { get; set; }


        /// <summary>
        /// 券ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>  
        ///  项目主数据编号
        /// </summary>    
        public string MainPrjID { get; set; }

        /// <summary>
        /// 券模板ID
        /// </summary>
        public long CVRID { get; set; }

        /// <summary>
        /// 券模板编号
        /// </summary>
        public string RuleNo { get; set; }

        /// <summary>
        /// 券属性 1:猫酷券
        /// </summary>
        public int PlatformType { get; set; }
       
        /// <summary>
        /// 卡券类型  1:代金券,2:折扣券,3:兑换券,4:优惠券,5:停车券,6:团购券,7:入场券
        /// </summary>
        public int Type { get; set; }

        /// <summary>
        /// 卡券名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 券码
        /// </summary>
        public string VCode { get; set; }

        /// <summary>
        /// 核销商户ID
        /// </summary>
        public long OperatorShopID { get; set; }

        /// <summary>
        /// 核销商户名称
        /// </summary>
        public string OperatorShopName { get; set; }

        /// <summary>
        ///  核销商户主数据ID
        /// </summary>
        public string OperatorMainShopID { get; set; }

        /// <summary>
        /// 用户手机号
        /// </summary>
        public string Mobile { get; set; }

        /// <summary>
        /// 会员卡号
        /// </summary>
        public string CardNo { get; set; }

        /// <summary>
        /// 核销方（1:不用核销 2：商场 3：商家）
        /// </summary>
        public int Verification { get; set; }

        /// <summary>
        /// 核销时间
        /// </summary>
        public DateTime OperatorTime { get; set; }

        /// <summary>
        ///  核销商场
        /// </summary>
        public string OperatorMallName { get; set; }

        /// <summary>
        /// 券状态  1已使用  5已撤销
        /// </summary>
        public int State { get; set; }

        /// <summary>
        /// 1：已领取  2：未领取
        /// </summary>
        public int ReceiveState { get; set; }

        /// <summary>
        /// 核销业务 1:猫管家 2：后台 3：口令核销 4 系统
        /// </summary>
        public int VerificationSource { get; set; }

        /// <summary>
        /// 核销人
        /// </summary>
        public string OperatorName { get; set; }

        /// <summary>
        /// 发券时间 
        /// </summary>
        public DateTime CreateTime { get; set; }

        /// <summary>
        /// 发券渠道
        /// </summary>
        public int SendChannel { get; set; }

        /// <summary>
        /// 发券渠道名称
        /// </summary>
        public string SendChannelName { get; set; }
    }
}
