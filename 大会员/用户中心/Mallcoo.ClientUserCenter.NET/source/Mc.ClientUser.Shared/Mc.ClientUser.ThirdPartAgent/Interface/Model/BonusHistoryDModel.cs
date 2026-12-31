using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Mc.Consume.Service.ContractModel;

namespace Mc.ClientUser.ThirdPartAgent.Model
{
    public class BonusHistoryListDModel : BaseModel
    {
        /// <summary>
        /// 总积分
        /// </summary>
        public double Bonus { get; set; }
        public List<BonusHistoryDModel> BonusHistoryList { get; set; }
        /// <summary>
        /// 剩余活动积分
        /// </summary>
        public double? ActiveBonus { get; set; }

    }
    public class BonusHistoryDModel
    {
        /// <summary>
        ///积分动作
        /// </summary>
        public Enum.BonusAction? BonusAction { get; set; }
        /// <summary>
        /// 积分类型名称
        /// </summary>
        public string BonusType { get; set; }
        /// <summary>
        /// 备注描述
        /// </summary>
        public string Desc { get; set; }
        /// <summary>
        /// 积分值
        /// </summary>
        public double Bonus { get; set; }
        /// <summary>
        /// 积分时间
        /// </summary>
        public DateTime? BonusTime { get; set; }
        /// <summary>
        /// 积分历史记录ID
        /// </summary>
        public string BonusHistoryID { get; set; }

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

        public List<ConsumeSkuDModel> ConsumeSkuList { get; set; }
        /// <summary>
        /// 订单总金额
        /// </summary>
        public double TotalAmount { get; set; }
        /// <summary>
        /// 优惠金额
        /// </summary>
        public double PromotionAmount { get; set; }
    }

    public class ConsumeSkuDModel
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
}
