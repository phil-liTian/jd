using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Mc.Settlement.Service.ContractModel
{
    public class ChangeCashPoolModel
    {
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
    public class ChangeCashPoolRequest : RequestModel
    {
        /// <summary>
        ///变更关联单号
        /// </summary>
        public string RefID { get; set; }
        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 商场名称
        /// </summary>
        public string MallName { get; set; }
        /// <summary>
        /// 产品ID
        /// </summary>
        public string ProdID { get; set; }
        /// <summary>
        /// 产品编号
        /// </summary>
        public string ProdCode { get; set; }
        /// <summary>
        /// 产品名称
        /// </summary>
        public string ProdName { get; set; }
        /// <summary>
        /// 变更类型:1-增加次数 2-减少次数
        /// </summary>
        public int ChangeType { get; set; }
        /// <summary>
        /// 变更点数
        /// </summary>
        public int ChangeCount { get; set; }

    }
    public class ChangeCashPoolResponse : ResponseModel<ChangeCashPoolModel>
    {

    }
}
