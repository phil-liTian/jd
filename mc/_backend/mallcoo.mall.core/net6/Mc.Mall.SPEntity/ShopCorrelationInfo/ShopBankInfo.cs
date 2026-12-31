using Mc.Mall.Enum;
using MongoDB.Bson.Serialization.Attributes;
using Repository.IEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Mall.Entity
{
    /// <summary>
    /// 商家银行信息
    /// </summary>
    [BsonIgnoreExtraElements]
    public class ShopBankInfo : IAutoIncr<long>
    {
        /// <summary>
        /// 编号
        /// </summary>
        [BsonId]
        public long ID { get; set; }

        /// <summary>
        /// 商场ID
        /// </summary>
        public long MallID { get; set; }
        /// <summary>
        /// 商家ID
        /// </summary>
        public long ShopID { get; set; }
        /// <summary>
        /// 账户类型	 
        /// </summary>
        public int BankAccountType { get; set; }
        /// <summary>
        /// 开户银行		 
        /// </summary>
        public int AccountBank { get; set; }
        /// <summary>
        /// 开户名称		 
        /// </summary>
        public string AccountName { get; set; }
        /// <summary>
        /// 开户银行省市编码【开户地址】		 
        /// </summary>
        public string BankAddressCode { get; set; }
        /// <summary>
        /// 开户银行联行号【银行账号】
        /// </summary>
        public string BankBranchId { get; set; }

        #region 如果账户类型选择了其他银行 则展示如下信息
        /// <summary>
        /// 开户银行全称 （含支行)	bank_name	 
        /// </summary>
        public string BankName { get; set; }

        /// <summary>
        /// 开户银行类型(非17家直连银行)
        /// </summary>
        public int BankInfoType { get; set; }
        /// <summary>
        /// 银行帐号	account_number	 
        /// </summary>
        public string AccountNumber { get; set; }
        #endregion


        /// <summary>
        /// 记录状态
        /// </summary>
        public Status Status { get; set; }

        #region 操作信息

        /// <summary>
        /// 创建时间
        /// </summary>
        public DateTime CreateTime { get; set; }
        /// <summary>
        /// 创建人ID
        /// </summary>
        public long CreateID { get; set; }
        /// <summary>
        /// 创建人
        /// </summary>
        public string Creator { get; set; }
        /// <summary>
        /// 修改时间
        /// </summary>
        public DateTime UpdateTime { get; set; }
        /// <summary>
        /// 修改人ID
        /// </summary>
        public long UpdateID { get; set; }
        /// <summary>
        /// 修改人
        /// </summary>
        public string Updator { get; set; }

        #endregion

        /// <summary>
        /// 构造函数
        /// </summary>
        public ShopBankInfo()
        {
            Status = Status.Normal;
            CreateTime = DateTime.Now;
            UpdateTime = DateTime.Now;
        }

    }
}
