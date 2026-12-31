using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Service.Repository.Mongo
{
    /// <summary>
    /// 自动退支付任务（已有退款单的情况下， 自动退支付） 仓储
    /// </summary>
    public class AutoRefundPayTaskRepository : ShoppingMallBaseRepository_Mongo<AutoRefundPayTask, string>
    {
        /// <summary>
        /// 根据ID获取对应任务
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        public AutoRefundPayTask GetByID(string id)
        {
            return Get(id);
        }

        /// <summary>
        /// 删除指定ID对应的数据
        /// </summary>
        /// <param name="id"></param>
        public void DeleteByID(string id)
        {
            DeleteOne(id);
        }
    }
}
