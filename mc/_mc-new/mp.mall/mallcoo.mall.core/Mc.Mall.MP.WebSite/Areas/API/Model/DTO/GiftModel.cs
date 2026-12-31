using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using Mc.Gift.Enum;
using Mc.Lottery.Enum;

namespace Mc.Mall.MP.WebSite.Areas.API.Model.DTO
{
    public class GiftModel
    {
        /// <summary>
        /// 编号
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 名称
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// 库存
        /// </summary>
        public int StockCount { get; set; }

        /// <summary>
        /// 归属分类
        /// </summary>
        public string GiftCategoryName { get; set; }

        /// <summary>
        /// 库存来源
        /// </summary>
        public string GiftTypeName { get; set; }

        /// <summary>
        /// 支付方式
        /// </summary>
        public string PayTypeName { get; set; }

        /// <summary>
        /// 所需积分
        /// </summary>
        public double Bonus { get; set; }

        /// <summary>
        /// 需支付金额
        /// </summary>
        public double PayMoney { get; set; }

        /// <summary>
        /// 物流方式
        /// </summary>
        public string ExpressTypeName { get; set; }
        /// <summary>
        ///状态 
        /// </summary>
        public GiftStatus Status { get; set; }
        /// <summary>
        ///状态 
        /// </summary>
        public string StatusName { get; set; }

    }
}