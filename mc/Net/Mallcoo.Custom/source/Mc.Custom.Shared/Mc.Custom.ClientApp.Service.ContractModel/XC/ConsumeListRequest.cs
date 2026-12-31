using Raven.Rpc.IContractModel;
using System;
using System.Collections.Generic;

namespace Mc.Custom.ClientApp.Service.ContractModel.XC
{
    /// <summary>
    /// 
    /// </summary>
    public class ConsumeDetailsRequest : RequestModel, ISearchKey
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
        public string TradeID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public string GetSearchKey()
        {
            return $"MallID:{MallID},UID:{UID}";
        }
    }

    /// <summary>
    /// 
    /// </summary>
    public class ConsumeDetailsModel : ResponseModel<ConsumeDetailsEntity>
    {

    }

    /// <summary>
    /// 
    /// </summary>
    public class ConsumeDetailsEntity
    {
        //
        // 摘要:
        //     订单总金额
        public double TotalAmount { get; set; }
        //
        // 摘要:
        //     Sku List
        public List<ConsumeSkuEntity> ConsumeSkuList { get; set; }
        public string Pay { get; set; }
        //
        // 摘要:
        //     积分
        public double Bonus { get; set; }
        //
        // 摘要:
        //     记录创建时间
        public DateTime CreateTime { get; set; }
        //
        // 摘要:
        //     交易时间
        public DateTime? TradeTime { get; set; }
        //
        // 摘要:
        //     设备ID
        public string DeviceID { get; set; }
        //
        // 摘要:
        //     内部交易单号
        public string TradeID { get; set; }
        //
        // 摘要:
        //     优惠金额
        public double PromotionAmount { get; set; }
        //
        // 摘要:
        //     交易单号
        public string TradeNO { get; set; }
        //
        // 摘要:
        //     消费金额
        public double Amount { get; set; }
        //
        // 摘要:
        //     商户编号（ShopID、ShopCode）
        public string ShopCode { get; set; }
        //
        // 摘要:
        //     商家名称
        public string ShopName { get; set; }
        //
        // 摘要:
        //     商家ID
        public long ShopID { get; set; }
        //
        // 摘要:
        //     用户手机
        public string Mobile { get; set; }
        //
        // 摘要:
        //     会员卡No
        public string CardNo { get; set; }
        //
        // 摘要:
        //     用户ID
        public long UserID { get; set; }
        //
        // 摘要:
        //     商场ID
        public long MallID { get; set; }
        //
        // 摘要:
        //     消费ID
        public long ID { get; set; }
        //
        // 摘要:
        //     交易流水号
        public string TradeSerialNo { get; set; }
        //
        // 摘要:
        //     预留拓展字段
        public string Other { get; set; }
    }


    public class ConsumeSkuEntity
    {

        //
        // 摘要:
        //     商品名称
        public string ShopName { get; set; }
        //
        // 摘要:
        //     sku编号
        public string SkuNumber { get; set; }
        //
        // 摘要:
        //     商品类别
        public string ShopType { get; set; }
        //
        // 摘要:
        //     商品单价
        public double ShopUnitCost { get; set; }
        //
        // 摘要:
        //     数量
        public double ShopNumber { get; set; }
        //
        // 摘要:
        //     总价（原价）
        public double ShopTotalPrice { get; set; }
        //
        // 摘要:
        //     优惠金额
        public double DiscountsAmount { get; set; }
        //
        // 摘要:
        //     应付金额
        public double DealWithAmount { get; set; }
        //
        // 摘要:
        //     备注
        public string Remark { get; set; }
    }
}
