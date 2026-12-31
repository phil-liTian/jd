using Mallcoo.Lib.Enum;
using ShoppingMall.Entity.Custom;
using ShoppingMall.Enum;
using ShoppingMall.Enum.Custom;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.BusinessModel.Custom.Dto
{
    /// <summary>
    /// 寄存配置Dto
    /// </summary>
    public class DepositConfigDto
    {
        /// <summary>
        /// 主键Id
        /// </summary>
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }

        /// <summary>
        /// 商户ID
        /// </summary>
        public long ShopID { get; set; }

        /// <summary>
        /// 最长时效 /年
        /// </summary>
        public int EffectTime { get; set; }

        /// <summary>
        /// 寄存超时开始计费时间
        /// </summary>
        public int BillTime { get; set; }

        /// <summary>
        /// 寄存超时开始计费 时间类型
        /// </summary>
        public DateTimePeriodType BillType { get; set; }

        /// <summary>
        /// 寄存超时 回收时间
        /// </summary>
        public int RecycleTime { get; set; }

        /// <summary>
        /// 寄存超时 回收时间类型
        /// </summary>
        public DateTimePeriodType RecycleType { get; set; }

        /// <summary>
        /// 寄存即将预期 开始续费时间
        /// </summary>
        public int RenewTime { get; set; }

        /// <summary>
        /// 寄存即将预期 开始续费时间类型
        /// </summary>
        public DateTimePeriodType RenewType { get; set; }

        /// <summary>
        /// 寄存规则说明
        /// </summary>
        public string Desc { get; set; }

        /// <summary>
        /// 简介
        /// </summary>
        public string Intro { get; set; }

        /// <summary>
        /// 寄存方式
        /// </summary>
        public List<DepositItem> Items { get; set; }

     

        /// <summary>
        /// 数据状态
        /// </summary>
        public Status Status { get; set; }

    }
}
