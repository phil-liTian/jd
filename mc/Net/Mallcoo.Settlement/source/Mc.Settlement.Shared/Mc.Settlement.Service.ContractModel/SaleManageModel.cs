using Mc.Settlement.Enum;
using System;
using System.Collections.Generic;
using System.Text;

namespace Mc.Settlement.Service.ContractModel
{
    #region PreUser

    public class SaleManageProd
    {
        /// <summary>
        /// 销控产品子项ID
        /// </summary>
        public string ProdSubID { get; set; }
        /// <summary>
        /// 销控产品Code（对应服务商帐号MchNo）
        /// </summary>
        public string ProdCode { get; set; }
        /// <summary>
        /// 销控产品名称
        /// </summary>
        public string ProdName { get; set; }
    }
    /// <summary>
    /// 
    /// </summary>
    public class SaleManage_PreUseRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 金额(单位分)/点数
        /// </summary>
        public double Amount { get; set; }
        /// <summary>
        /// 销控产品列表
        /// </summary>
        public List<SaleManageProd> SaleManageProds { get; set; }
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
        /// 数量（金额模式下上传）
        /// </summary>
        public int Count { get; set; }

        /// <summary>
        /// 业务资金操作类型
        /// </summary>
        public PreType PreType { get; set; }
        public SaleManage_PreUseRequest()
        {
            OptionTime=DateTime.Now;
        }

    }


    /// <summary>
    /// 业务资金锁定结果
    /// </summary>
    public class SaleManage_PreUseModel
    {
        /// <summary>
        /// 流水单号
        /// </summary>
        public string No { get; set; }
        /// <summary>
        /// 可用资金
        /// </summary>
        public double AvailableMoney { get; set; }
        /// <summary>
        /// 销控产品子项ID(按权重命中)
        /// </summary>
        public string ProdSub_ID { get; set; }
        /// <summary>
        /// 销控产品Code（对应服务商帐号MchNo）(按权重命中)
        /// </summary>
        public string Prod_Code { get; set; }

    }
    public class SaleManage_PreUseResponse : ResponseModel<SaleManage_PreUseModel>
    {

    }
    #endregion

    #region EnsureUse
    public class SaleManage_EnsureUseRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 销控产品子项ID（废弃）
        /// </summary>
        public string ProdSubID { get; set; }
        /// <summary>
        /// 销控产品Code（对应服务商帐号MchNo）
        /// </summary>
        public string ProdCode { get; set; }
        /// <summary>
        /// 销控产品名称
        /// </summary>
        public string ProdName { get; set; }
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

    public class SaleManage_CashPoolMoneyRequest : RequestModel
    {
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 销控产品子项ID
        /// </summary>
        public string ProdSubID { get; set; }
        /// <summary>
        /// 销控产品Code（对应服务商帐号MchNo）
        /// </summary>
        public string ProdCode { get; set; }

    }

    #endregion


   

}
