using Mc.Settlement.Enum;
using System;
using System.Collections.Generic;

namespace Mc.Settlement.Service.ContractModel
{
    #region PreUser

    /// <summary>
    /// 业务资金锁定结果
    /// </summary>
    public class PreUseModel
    {
        /// <summary>
        /// 流水单号
        /// </summary>
        public string No { get; set; }
        /// <summary>
        /// 可用资金
        /// </summary>
        public double AvailableMoney { get; set; }
    }
    /// <summary>
    /// 业务资金锁定
    /// </summary>
    public class PreUseRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 账号
        /// </summary>
        //public string MallCashNo { get; set; }
        /// <summary>
        /// 金额(单位分)
        /// </summary>
        public double Amount { get; set; }
        /// <summary>
        /// 资金池平台ID
        /// </summary>
        public long CashPlatformID { get; set; }
        /// <summary>
        /// 服务商账号
        /// </summary>
        public string ISPNO { get; set; }
        ///// <summary>
        ///// 商场资金池ID
        ///// </summary>
        //public long CashPoolingID { get; set; }
        /// <summary>
        /// 资金池业务ID
        /// </summary>
        public long CashBusinessID { get; set; }
        /// <summary>
        /// Mallcoo业务资金占用关联ID【资金池业务ID+RefID唯一】
        /// </summary>
        public string RefID { get; set; }
        /// <summary>
        /// 业务一级单号
        /// </summary>
        public string OneBusRefNO { get; set; }
        /// <summary>
        /// 业务二级单号
        /// </summary>
        public string TwoBusRefNO { get; set; }
        /// <summary>
        /// 业务一级ID
        /// </summary>
        public string OneBusRefID { get; set; }
        /// <summary>
        /// 业务二级ID
        /// </summary>
        public string TwoBusRefID { get; set; }
        /// <summary>
        ///操作时间
        /// </summary>
        public DateTime OptionTime { get; set; }
        /// <summary>
        ///记录创建人ID
        /// </summary>
        public long CreatorID { get; set; }

        /// <summary>
        ///创建人
        /// </summary>
        public string Creator { get; set; }
        /// <summary>
        /// 业务资金操作类型
        /// </summary>
        public PreType PreType { get; set; }
        /// <summary>
        /// 业务回调域名
        /// </summary>
        public string Domain { get; set; }
        /// <summary>
        /// 销控产品子项ID
        /// </summary>
        public string ProdSubID { get; set; }
        /// <summary>
        /// 是否不限制账户额度下限
        /// </summary>
        public bool IsNotLimitAvailableMoney { get; set; }

        /// <summary>
        /// 数量（金额模式下上传）
        /// </summary>
        public int Count { get; set; }

        /// <summary>
        /// 单价/单位（金额模式下上传）
        /// </summary>
        public double Unit { get; set; }

        /// <summary>
        /// 抵扣来源模式配置
        /// </summary>
        public DeductSourceType DeductSource { get; set; }
        public PreUseRequest()
        {
            OptionTime = DateTime.Now;
        }

    }
    public class PreUseResponse : ResponseModel<PreUseModel>
    {
      
    }
    #endregion

    #region EnsureUse
    public class EnsureUseModel
    { }
    public class EnsureUseRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 账号
        /// </summary>
        //public string MallCashNo { get; set; }
        /// <summary>
        /// 资金池平台ID
        /// </summary>
        public long CashPlatformID { get; set; }
        /// <summary>
        /// 商场资金池ID
        /// </summary>
        //public long CashPoolingID { get; set; }
        /// <summary>
        /// 资金池业务ID
        /// </summary>
        public long CashBusinessID { get; set; }
        /// <summary>
        /// Mallcoo业务资金占用关联ID【资金池业务ID+RefID唯一】
        /// </summary>
        public string RefID { get; set; }
        /// <summary>
        /// 事务操作
        /// </summary>
        public TransactionStatus TransactionStatus { get; set; }
        /// 业务资金操作类型
        /// </summary>
        public PreType PreType { get; set; }
    }
    #endregion
    #region GetMoneyModel
    /// <summary>
    /// 业务资金查询
    /// </summary>
    public class CashPoolMoneyRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 资金池平台ID
        /// </summary>
        public long CashPlatformID { get; set; }
        /// <summary>
        /// 服务商账号
        /// </summary>
        public string ISPNO { get; set; }
    }
    /// <summary>
    /// 业务资金查询
    /// </summary>
    public class CashPoolMoneyListRequest : RequestModel
    {
        /// <summary>
        /// 商场ID集合
        /// </summary>
        public List<long> MallIDList { get; set; }
        /// <summary>
        /// 资金池平台ID
        /// </summary>
        public long CashPlatformID { get; set; }
        /// <summary>
        /// 服务商账号
        /// </summary>
        public string ISPNO { get; set; }
    }
    /// <summary>
    /// 
    /// </summary>
    public class CashPoolMoneyResponse : ResponseModel<CashPoolMoneyModel>
    {

    }
    public class CashPoolMoneyListResponse : ResponseModel<List<CashPoolMoneyModel>>
    {

    }
    /// <summary>
    /// 
    /// </summary>
    public class CashPoolMoneyModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 可用资金
        /// </summary>
        public double AvailableMoney { get; set; }
        /// <summary>
        /// 占用资金
        /// </summary>
        public double OccupyMoney { get; set; }
        /// <summary>
        /// 使用资金
        /// </summary>
        public double UseMoney { get; set; }
        /// <summary>
        /// 占用锁定资金
        /// </summary>
        public double LockMoney { get; set; }
        /// <summary>
        /// 使用锁定资金
        /// </summary>
        public double UseLockMoney { get; set; }
    }
    #endregion
}
