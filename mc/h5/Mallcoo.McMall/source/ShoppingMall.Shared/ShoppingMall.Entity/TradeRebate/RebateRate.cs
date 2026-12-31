using ShoppingMall.Enum;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Entity
{
    /// <summary>
    /// 分账比例，用于后台配置、交易分账表等数据
    /// </summary>
    public class RebateRate
    {
        /// <summary>
        /// 分账账号ID - 支付中心接口获取
        /// </summary>
        public long AccountID { get; set; }

        /// <summary>
        /// 分账账号名称 - 支付中心接口获取
        /// </summary>
        public string AccountName { get; set; }

        /// <summary>
        /// 分账账号类型 - 如商户、商场、猫酷、第三方账户等
        /// </summary>
        public AccountType AccountType { get; set; }

        /// <summary>
        /// 是否服务商
        /// </summary>
        public bool IsISP { get; set; }

        /// <summary>
        /// 分账比例，[0-100]的正整数
        /// </summary>
        public double Rate { get; set; }

        /// <summary>
        /// 是否为主账号
        /// </summary>
        public bool IsMainAccount { get; set; }
    }

    /// <summary>
    /// TODO:需要支付中心提供
    /// </summary>
    public enum AccountType
    {
        /// <summary>
        /// 商户
        /// </summary>
        [Description("商户")]
        Shop =1,

        /// <summary>
        /// 商场
        /// </summary>
        [Description("商场")]
        Mall =2,

        /// <summary>
        /// 平台账号
        /// </summary>
        [Description("平台账号")]
        Platform =3
    }

    ///// <summary>
    ///// 分账记录金额、比例，用于支付时记录及后续退款
    ///// </summary>
    //public class RebateRecord
    //{
    //    /// <summary>
    //    /// 分账方商户ID 
    //    /// </summary>
    //    public string SubMchId { get; set; }

    //    /// <summary>
    //    /// 分账方商户名称
    //    /// </summary>
    //    public string SubMchName { get; set; }

    //    /// <summary>
    //    /// 分账方分账金额
    //    /// </summary>
    //    public decimal Amount { get; set; }

    //    /// <summary>
    //    /// 分账方退款金额(由TradeRebateReturn对应退款Amount的之和)
    //    /// </summary>
    //    public decimal ReturnAmount { get; set; }
        
    //    /// <summary>
    //    /// 是否为主账号
    //    /// </summary>
    //    public bool IsMainAccount { get; set; }

    //    /// <summary>
    //    /// 分账记录明细类型
    //    /// </summary>
    //    public RebateRecordType RebateRecordType { get; set; }
    //}

}
