using ShoppingMall.Entity;
using ShoppingMall.Enum.SCActivity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.BusinessModel
{
    public class SCItemBModel
    {
        /// <summary>
        /// 补差活动ID
        /// </summary>
        public long SCID { get; set; }

        /// <summary>
        /// 补差关联活动ID，指优惠活动ID、秒杀活动ID，满减活动ID
        /// </summary>
        public long RefID { get; set; }

        /// <summary>
        /// 补差优惠项目 1|优惠券 2| 秒杀 3|满减 4| 拼团
        /// </summary>
        public RefType RefType { get; set; }

        /// <summary>
        /// 优惠总金额
        /// </summary>
        public decimal TotalPromotionPrice { get; set; }

        /// <summary>
        /// 补差比例
        /// </summary>
        public double SCRate { get; set; }
        
        /// <summary>
        /// 优惠明细
        /// </summary>
        public List<PromotionItem> PromotionItemList { get; set; }

        /// <summary>
        /// 获取当前应补差总金额
        /// </summary>
        /// <returns></returns>
        public decimal GetTotalSCAmount()
        {
            return Math.Floor(Convert.ToDecimal(TotalPromotionPrice * Convert.ToDecimal(SCRate))) / 100; //获取补差总金额
        }
    }
}
