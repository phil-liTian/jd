using Mc.Custom.BaseRepository.Mongo;
using Mc.Custom.Entity.Deposit;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Mc.Custom.MP.Repository
{
    public class DepositPayListRepository : CustomBaseRepository_Mongo<DepositPay, long>
    {
        #region 构造函数
        /// <summary>
        /// 构造函数 使用标准版
        /// </summary>
        public DepositPayListRepository() : base()
        {

        }

        #endregion



        public async Task ChangeStatusByOrderNoAsync(DepositPay entity)
        {
            await UpdateOneAsync(Filter.Where(o => o.MallID == entity.MallID && o.OrderNo == entity.OrderNo), Builders<DepositPay>.Update
                .Set(o => o.Status, entity.Status)
                .Set(o => o.UpdateTime, DateTime.Now)
                .Set(o => o.Logs, entity.Logs)
                );
        }

    }
}
