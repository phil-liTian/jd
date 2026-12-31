using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.ClientApp.Service.ContractModel.Coupons
{
    /// <summary>
    /// 河心岛
    /// </summary>
    public class HXDCouponRuleRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public long UID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public string Mobile { get; set; }
        /// <summary>
        /// 券类型
        /// </summary>
        public int CouponType { get; set; }

        //
        // 摘要:
        //     商户ID
        public long ShopID { get; set; }

        /// <summary>
        /// 本次消费总金额
        /// </summary>
        public double Amount { get; set; }

        /// <summary>
        /// 猫酷核销商户ID
        /// </summary>
        public int McShopID { get; set; }
        /// <summary>
        /// CRM商户编号
        /// </summary>
        public object CrmShopID { get; set; }
        /// <summary>
        /// 开发者商户编号
        /// </summary>
        public object DevShopID { get; set; }
        /// <summary>
        /// 每页查询数据的数量
        /// </summary>
        public int PageSize { get; set; }

        /// <summary>
        /// 查询小于XX券ID的数据（首页则填写0）【分页查询这里传入的是本次请求返回结果中最小的那个券ID即可】
        /// </summary>
        public long MinID { get; set; }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return $"mid:{MallID},mobile:{Mobile}";
        }
    }

    #region 河心岛 查询券
    public class HXDCouponRuleResponse : ResponseModel<GetCanUseByMobileModel>
    {
    }

    public class GetCanUseByMobileModel
    {
        /// <summary>
        /// 券详情集合
        /// </summary>
        public List<GetCanUse_CouponInfo> CouponInfoList { get; set; }

        /// <summary>
        /// 当前查询条件下的数据总数量
        /// </summary>
        public int Count { get; set; }
    }
    /// <summary>
    /// 券信息-查询可以使用的券接口[实体]
    /// </summary>
    public class GetCanUse_CouponInfo
    {
        /// <summary>
        /// 券ID
        /// </summary>
        public long CouponID { get; set; }

        /// <summary>
        /// 券标题(名称)
        /// </summary>
        public string CouponName { get; set; }

        /// <summary>
        /// 卡券规则编号
        /// </summary>
        public string CouponRuleNo { get; set; }

        /// <summary>
        /// 券副标题
        /// </summary>
        public string CouponSubtitle { get; set; }

        /// <summary>
        /// 卡券类型
        /// </summary>
        public int CouponType { get; set; }

        /// <summary>
        /// 券码
        /// </summary>
        public string VCode { get; set; }

        /// <summary>
        /// 启用时间
        /// </summary>
        public DateTime EnableTime { get; set; }

        /// <summary>
        /// 过期时间
        /// </summary>
        public DateTime OverdueTime { get; set; }

        /// <summary>
        /// 部分时段集合(存储：1 [代表周一]，2 [代表周二]...)
        /// </summary>
        public List<int> PartTimeList { get; set; }

        /// <summary>
        /// 每日可用时段
        /// </summary>
        public List<DailyPartTime> DPTList { get; set; }

        /// <summary>
        /// 券简介
        /// </summary>
        public string CouponDesc { get; set; }

        /// <summary>
        /// 减免金额【代金券专用】
        /// </summary>
        public double ReduceMoney { get; set; }

        /// <summary>
        /// 抵扣条件(消费满多少元可用。如不写则默认：消费满任意金额可用)[元]【代金券专用】
        /// </summary>
        public double Deductible { get; set; }

        /// <summary>
        /// 折扣额度【折扣券专用】
        /// </summary>
        public double DiscountAmount { get; set; }

        /// <summary>
        /// 折扣抵用金额(元)【折扣券专用】
        /// </summary>
        public double DiscountMoney { get; set; }

        /// <summary>
        /// 抵用金额(元)【停车券专用】[折扣券抵扣金额]
        /// </summary>
        public double InsteadMoney { get; set; }

        /// <summary>
        /// 抵消时常(分钟)【停车券专用】
        /// </summary>
        public long InsteadTime { get; set; }

        /// <summary>
        /// 兑换说明【兑换券专用】
        /// </summary>
        public string ExchangeInfo { get; set; }

        /// <summary>
        /// 优惠说明【优惠券专用】
        /// </summary>
        public string PromotionInfo { get; set; }

        /// <summary>
        /// 默认构造函数
        /// </summary>
        public GetCanUse_CouponInfo()
        {
            PartTimeList = new List<int>();
            DPTList = new List<DailyPartTime>();
        }
    }

    //
    // 摘要:
    //     每日可用时段
    public class DailyPartTime
    {
        //
        // 摘要:
        //     适用时段[开始]
        public TimeSpan TimeBegin { get; set; }
        //
        // 摘要:
        //     适用时段[结束]
        public TimeSpan TimeEnd { get; set; }
        //
        // 摘要:
        //     星期(存储：1 [代表周一]，2 [代表周二]...)
        public int Week { get; set; }
    }

    #endregion

    #region 河心岛 核销券
    public class HXDBatchUseByVCodesResponse : ResponseModel<HXDBatchUseByVCodesModel>
    {

    }

    public class HXDBatchUseByVCodesModel
    {
        /// <summary>
        /// 猫酷核销商户ID
        /// </summary>
        public long McShopID { get; set; }

        /// <summary>
        /// CRM商户编号
        /// </summary>
        public string CrmShopID { get; set; }

        /// <summary>
        /// 开发者商户编号
        /// </summary>
        public string DevShopID { get; set; }

        /// <summary>
        /// POS机ID【第三方核销的时候传入的】
        /// </summary>
        public string POSID { get; set; }

        /// <summary>
        /// 流水号【第三方核销的时候传入的】
        /// </summary>
        public string TradeSerialNo { get; set; }

        /// <summary>
        /// 订单编号【第三方核销的时候传入的】
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 第三方核销人名称【第三方核销的时候传入的】
        /// </summary>
        public string ThirdOperator { get; set; }

        /// <summary>
        /// 券核销明细
        /// </summary>
        public List<BatchUseByVCodes_Out> UseInfoList { get; set; }
    }

    /// <summary>
    /// 批量核销卡券
    /// </summary>
    public class BatchUseByVCodes_Out
    {
        /// <summary>
        /// 券码
        /// </summary>
        public string VCode { get; set; }

        /// <summary>
        /// 核销时间
        /// </summary>
        public DateTime OperatorTime { get; set; }

        /// <summary>
        /// 核销结果代码
        /// </summary>
        public int Code { get; set; }

        /// <summary>
        /// 核销结果描述
        /// </summary>
        public string CodeMsg { get; set; }
    }


    public class HXDBatchUserByCodesRequest : RequestModel, ISearchKey
    {
        //
        // 摘要:
        //     /// 商场ID【必传】 ///
        public long MallID { get; set; }

        /// <summary>
        /// 本次消费总金额
        /// </summary>
        public double Amount { get; set; }

        public long ShopID { get; set; }

        public long UID { get; set; }

        public string Mobile { get; set; }
        //
        // 摘要:
        //     /// 核销人ID【必传】 ///
        public long OperatorID { get; set; }
        //
        // 摘要:
        //     /// 核销人名称【必传】 ///
        public string OperatorName { get; set; }

        /// <summary>
        /// 核销方 2：商场 3：商家
        /// </summary>
        public int Verification { get; set; }

        /// <summary>
        /// 猫酷核销商户ID【商户核销三选一】
        /// </summary>
        public long? McShopID { get; set; }

        /// <summary>
        /// CRM商户编号【商户核销三选一】
        /// </summary>
        public string CrmShopID { get; set; }

        /// <summary>
        /// 开发者商户编号【商户核销三选一】
        /// </summary>
        public string DevShopID { get; set; }

        /// <summary>
        /// 是否必须全部成功（如果此字段等于true，有一张券核销失败则全部券都将核销失败）【必填】
        /// </summary>
        public bool IsAllSuccess { get; set; }

        /// <summary>
        /// POS机编号【选填】【第三方核销的时候传入的】
        /// </summary>
        public string POSID { get; set; }

        /// <summary>
        /// 流水号【选填】【第三方核销的时候传入的】
        /// </summary>
        public string TradeSerialNo { get; set; }

        /// <summary>
        /// 订单编号【选填】【第三方核销的时候传入的】
        /// </summary>
        public string OrderNo { get; set; }

        /// <summary>
        /// 第三方核销人【选填】【第三方核销的时候传入的】
        /// </summary>
        public string ThirdOperator { get; set; }

        /// <summary>
        /// 券码信息集合
        /// </summary>
        public List<BatchUseByVCodes_In> UseInfoList { get; set; }

        public string GetSearchKey()
        {
            return $"mid:{MallID}";
        }
    }

    /// <summary>
    /// 批量核销卡券 入参
    /// </summary>
    public class BatchUseByVCodes_In
    {
        /// <summary>
        /// 券码
        /// </summary>
        public string VCode { get; set; }
    }
    #endregion


    #region 消费订单同步接口

    /// <summary>
    /// 河心岛
    /// </summary>
    public class HXDConsumerOrderRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 同步类型（1:销售；2:退单）
        /// </summary>
        public int Type { get; set; }
        /// <summary>
        ///  流水号（Type=1:核销流水号；Type=2:退单流水号）
        /// </summary>
        public string SerialNumber { get; set; }
        /// <summary>
        /// 订单号（Type=1:销售订单号；Type=2:退单号）
        /// </summary>
        public string OrderID { get; set; }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return $"mid:{MallID}";
        }
    }

    #endregion

    #region 券撤销核销接口

    /// <summary>
    /// 河心岛
    /// </summary>
    public class HXDCouponCancelUseRequest : RequestModel, ISearchKey
    {
        /// <summary>
        /// 
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 撤销类型（1:正常退单；2:异常退单）
        /// </summary>
        public int Type { get; set; }
        /// <summary>
        ///  原流水号
        /// </summary>
        public string SerialNumber { get; set; }

        /// <summary>
        /// 退单流水号
        /// </summary>
        public string RefundTradeSerialNo { get; set; }

        /// <summary>
        /// 订单号（Type=1:销售订单号；Type=2:退单号）
        /// </summary>
        public string OrderID { get; set; }

        ///
        // 摘要:
        //     变更人ID[必填]
        public long ChangePeopleID { get; set; }
        //
        // 摘要:
        //     变更人[必填]
        public string ChangePeople { get; set; }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return $"mid:{MallID}";
        }
    }

    public class HXDCouponCancelUseResponse : ResponseModel<List<HXDCancelUse>>
    {

    }


    public class HXDCancelUse
    {
        //
        // 摘要:
        //     券码
        public string VCode { get; set; }

        //
        // 摘要:
        //     操作是否成功
        public bool IsSuccess { get; set; }
        //
        // 摘要:
        //     操作描述
        public string Msg { get; set; }

        //
        // 摘要:
        //     类型
        public int Code { get; set; }

    }

    #endregion

}
