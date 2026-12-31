using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Gift.MP.ContractModel.Gift.Model.Order
{
    public  class CouponItemModel
    {
        /// <summary>
        /// 猫酷券码
        /// </summary>
        public string MallCooVCode { get; set; }

        /// <summary>
        /// 猫酷券ID
        /// </summary>
        public long CouponID { get; set; }

        /// <summary>
        /// 券过期时间
        /// </summary>
        public DateTime ExpiredTime { get; set; }
        /// <summary>
        /// 卡券投放ID
        /// </summary>
        public string CardVoucherRealID { get; set; }
        #region 后端展示不计入数据库
        /// <summary>
        /// 券种类
        /// </summary>
        public string TypeStr { get; set; }

        /// <summary>
        /// 券名称
        /// </summary>    
        public string Name { get; set; }
        /// <summary>
        /// 使用状态（单券状态）
        /// </summary>
        public string UseStateStr { get; set; }
        #endregion
    }
}
