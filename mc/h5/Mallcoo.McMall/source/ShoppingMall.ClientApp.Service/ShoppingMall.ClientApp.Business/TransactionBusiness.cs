using ShoppingMall.ClientApp.Repository.Mongo;
using ShoppingMall.Entity.Other;
using ShoppingMall.Enum;
using ShoppingMall.Repository;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.ClientApp.Business
{
    /// <summary>
    /// 防止重复提交事务
    /// </summary>
    public class TransactionBusiness
    {
        #region GetInstance
        private static Lazy<TransactionBusiness> _instance = new Lazy<TransactionBusiness>(() => new TransactionBusiness());

        public static TransactionBusiness GetInstance
        {
            get
            {
                return _instance.Value;
            }
        }
        #endregion

        private TransactionBusiness()
        { }

        TransactionRepository TransactionRep
        {
            get { return RepositoryContainer.Resolve<TransactionRepository>(); }
        }
        /// <summary>
        /// 查询当前标识下的当前类型的事物是否已经提交过
        /// </summary>
        /// <param name="trakingID">唯一标识</param>
        /// <param name="transactionType">类别</param>
        /// <returns></returns>
        public Transaction GetByTrakingID(string trakingID, TransactionType transactionType)
        {
            return TransactionRep.GetByTrakingID(trakingID, transactionType);
        }

        /// <summary>
        /// 新增
        /// </summary>
        /// <param name="transaction"></param>
        public void Add(Transaction transaction)
        {
            TransactionRep.Add(transaction);
        }
    }
}
