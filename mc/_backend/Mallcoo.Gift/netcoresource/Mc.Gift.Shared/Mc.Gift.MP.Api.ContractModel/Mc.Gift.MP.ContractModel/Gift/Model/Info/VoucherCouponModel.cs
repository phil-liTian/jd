using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Gift.MP.ContractModel.Gift.Model.Info
{
    public  class VoucherCouponModel
    {
        /// <summary>
        /// 券ID
        /// </summary>
        public string ID { get; set; }

        /// <summary>
        /// 券种类
        /// </summary>
        public string TypeName { get; set; }

        /// <summary>
        /// 券编号
        /// </summary>
        public string RuleNo { get; set; }

        /// <summary>
        /// 券名称
        /// </summary>                              
        public string Name { get; set; }

        /// <summary>
        /// 单次兑换发放数量
        /// </summary>
        public int Count { get; set; }

        /// <summary>
        /// 库存
        /// </summary>
        public string StoreCount { get; set; }

        /// <summary>
        /// 可用库存
        /// </summary>
        public string StoreOverCount { get; set; }
        /// <summary>
        /// 核销方
        /// </summary>
        public string Verification { get; set; }
        /// <summary>
        /// 核销商户
        /// </summary>
        public string JoinShopStr { get; set; }
        /// <summary>
        /// 核销商户
        /// </summary>
        public List<long> ShopIDList { get; set; }
        /// <summary>
        /// 是否支持口令验证
        /// </summary>
        public string IsPwdForVerify { get; set; }
        /// <summary>
        /// 券状态
        /// </summary>
        public string StatuName { get; set; }

        /// <summary>
        /// 有效期
        /// </summary>
        public string YXQ { get; set; }

        /// <summary>
        /// 开始时间  
        /// </summary>
        public DateTime BeginTime { get; set; }

        /// <summary>
        /// 结束时间  
        /// </summary>
        public DateTime EndTime { get; set; }
    }
}
