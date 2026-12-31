using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.ClientUser.API.ContractModel
{
    public class BonusHistoryTCModel
    {
        public double TotalBonus { get; set; }

        public string TotalBonusStr
        {
            get
            {
                string[] str = TotalBonus.ToString().Split('.');
                if (str.Length > 1)
                {
                    return String.Format("{0:N" + str[1].ToString().Length + "}", TotalBonus);
                }
                else
                {
                    return String.Format("{0:N0}", TotalBonus);
                }
            }
        }
        /// <summary>
        /// 商家电话
        /// </summary>
        public string TelPhone { get; set; }

        public List<BonusHistoryCModel> GetBonusHistoryList { get; set; }
        /// <summary>
        /// 剩余活动积分
        /// </summary>
        public double? ActiveBonus { get; set; }
    }

    public class BonusHistoryCModel
    {
        public string ID { get; set; }
        /// <summary>
        /// 积分类型
        /// </summary>
        public string BonusType { get; set; }
        /// <summary>
        /// 积分值
        /// </summary>
        public double Bonus { get; set; }
        /// <summary>
        /// 积分时间
        /// </summary>
        public string BonusTime { get; set; }

        /// <summary>
        /// 备注描述
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 订单单号
        /// </summary>
        public string Remark1 { get; set; }
        /// <summary>
        /// 商户名称
        /// </summary>
        public string Remark2 { get; set; }
        /// <summary>
        /// 消费金额
        /// </summary>
        public string Remark3 { get; set; }
        /// <summary>
        /// 消费时间
        /// </summary>
        public string Remark4 { get; set; }
        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }
        /// <summary>
        /// 订单总金额
        /// </summary>
        public double TotalAmount { get; set; }
        /// <summary>
        /// 优惠金额
        /// </summary>
        public double PromotionAmount { get; set; }
        /// <summary>
        /// Sku 明细
        /// </summary>
        public List<ConsumeSkuCModel> ConsumeSkuList { get; set; }
    }

    public class ConsumeSkuCModel
    {
        /// <summary>
        /// 商品名称
        /// </summary>
        public string ShopName { get; set; }
        /// <summary>
        /// sku编号
        /// </summary>
        public string SkuNumber { get; set; }
        /// <summary>
        /// 商品类别
        /// </summary>
        public string ShopType { get; set; }
        /// <summary>
        /// 商品单价
        /// </summary>
        public double ShopUnitCost { get; set; }
        /// <summary>
        /// 数量
        /// </summary>
        public double ShopNumber { get; set; }
        /// <summary>
        /// 总价（原价）
        /// </summary>
        public double ShopTotalPrice { get; set; }
        /// <summary>
        /// 优惠金额
        /// </summary>
        public double DiscountsAmount { get; set; }
        /// <summary>
        /// 应付金额
        /// </summary>
        public double DealWithAmount { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string Remark { get; set; }
    }

    public class BonusHistoryCModelResponse : ResponseModel<BonusHistoryTCModel>
    {
    }

    public class GetBonusHistoryListRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        public long UserID { get; set; }
        /// <summary>
        /// 积分开始时间
        /// </summary>
        public string BonusStartTime { get; set; }
        /// <summary>
        /// 积分结束时间
        /// </summary>
        public string BonusEndTime { get; set; }
        /// <summary>
        /// 页码
        /// </summary>
        public int PageIndex { get; set; }
        /// <summary>
        /// 页数
        /// </summary>
        public int PageSize { get; set; }
    }
}
