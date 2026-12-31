using Mc.CardVoucher.Entity;
using Mc.CardVoucher.Enum;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.CardVoucher.ContractModel
{
    /// <summary>
    /// 返回卡券选择列表
    /// </summary>
    public class RefCouponListModel
    {
        /// <summary>
        /// 主键ID
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 卡券模板ID
        /// </summary>
        public long CVRID { get; set; }

        /// <summary>
        /// 卡券模板名称
        /// </summary>
        public string CVRName { get; set; }

        /// <summary>
        /// 投放ID
        /// </summary>
        public long PICMID { get; set; }

        /// <summary>
        /// 卡券类型
        /// </summary>
        public CardVoucherType Type { get; set; }

        /// <summary>
        /// 投放券状态(1正常券、2无库存券、3过期券)
        /// </summary>
        public int PutCouponStatus { get; set;}
        
        /// <summary>
        /// 剩余库存
        /// </summary>
        public int StoreOverCount { get; set; }

        /// <summary>
        /// 有效期描述(拼接)
        /// </summary>
        public string CVRValidity { get; set; }

    }
}
