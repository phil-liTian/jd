using Mallcoo.Lib.Enum;
using ShoppingMall.Entity.Other;
using ShoppingMall.Enum;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Repository.Mongo
{
    /// <summary>
    /// 重复提交追踪
    /// </summary>
    public class TransactionRepository : ShoppingMallBaseRepository_Mongo<Transaction, long>
    {
        /// <summary>
        /// 查询当前标识下的当前类型的事物是否已经提交过
        /// </summary>
        /// <param name="trakingID">唯一标识</param>
        /// <param name="transactionType">类别</param>
        /// <returns></returns>
        public Transaction GetByTrakingID(string trakingID, TransactionType transactionType)
        {
            return base.Get(x => x.TrakingID == trakingID && x.TransactionType == transactionType && x.Status == Status.Normal);
        }

        /// <summary>
        /// 查询当前标识下的当前类型的事物是否已经提交过
        /// </summary>
        /// <param name="trakingID">唯一标识</param>
        /// <param name="transactionType">类别</param>
        /// <returns></returns>
        public bool IsExists(string trakingID, TransactionType transactionType)
        {
            return base.Exists(x => x.TrakingID == trakingID && x.TransactionType == transactionType && x.Status == Status.Normal);
        }

        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="transaction"></param>
        public void Add(Transaction transaction)
        {
            base.Insert(transaction);
        }
        
    }
}
