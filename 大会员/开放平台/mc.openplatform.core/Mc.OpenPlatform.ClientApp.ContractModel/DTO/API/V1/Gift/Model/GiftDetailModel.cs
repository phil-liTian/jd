using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.OpenPlatform.ClientApp.ContractModel.DTO.API.V1.Gift
{
    /// <summary>
    /// 礼品详情
    /// </summary>
    public class GiftDetailModel
    {
        public long GiftID { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 分类ID
        /// </summary>
        public long? GiftCategoryID { get; set; }

        /// <summary>
        /// 头图
        /// </summary>
        public string Photo { get; set; }

        /// <summary>
        /// 排序权重
        /// </summary>
        public int Rank { get; set; }

        /// <summary>
        /// 货币类型（1|积分）
        /// </summary>
        public int CurrencyType { get; set; }

        /// <summary>
        /// 货币值
        /// </summary>
        public double CurrencyValue { get; set; }

        /// <summary>
        /// 库存
        /// </summary>
        public int Stock { get; set; }

        /// <summary>
        ///上架时间
        /// </summary>
        public DateTime OnlineTime { get; set; }

        /// <summary>
        ///下架时间
        /// </summary>
        public DateTime OfflineTime { get; set; }

        /// <summary>
        /// 是否仅限会员购买
        /// </summary>
        public bool IsNeedCard { get; set; }

        /// <summary>
        /// 可购买的会员等级（如果IsNeedCard为true,则一定返回）
        /// </summary>
        public string MallCardTypes { get; set; }

        /// <summary>
        /// 礼品兑换说明（富文本）
        /// </summary>
        public string Content { get; set; }

        /// <summary>
        /// 对应的url
        /// </summary>
        public string PageUrl { get; set; }

        //
        // 摘要:
        //     支付方式
        public int PayType { get; set; }

        //
        // 摘要:
        //     支付金额
        public double PayMoney { get; set; }
    }
}
