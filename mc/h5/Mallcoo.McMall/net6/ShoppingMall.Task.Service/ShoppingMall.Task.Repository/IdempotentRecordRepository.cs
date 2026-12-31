using ShoppingMall.Entity;
using ShoppingMall.Entity.Other;
using ShoppingMall.Enum.other;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository
{
    /// <summary>
    /// 数据幂等记录
    /// </summary>
    public class IdempotentRecordRepository : ShoppingMallBaseRepository_Mongo<IdempotentRecord, string>
    {

        /// <summary>
        /// 查询记录是否存在
        /// </summary>
        /// <param name="type"></param>
        /// <param name="targetID"></param>
        /// <param name="dimension"></param>
        /// <returns></returns>
        public bool Exist(IdempotentType type, string targetID, string dimension) {
            return this.Exists(x => x.Type == type && x.TargetID == targetID && x.Dimension == dimension, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
        }

        /// <summary>
        /// 插入数据
        /// </summary>
        /// <param name="type"></param>
        /// <param name="targetID"></param>
        /// <param name="dimension"></param>
        public void Insert(IdempotentType type, string targetID, string dimension) {
            IdempotentRecord record = new IdempotentRecord(type,targetID,dimension);
            this.Insert(record);
        }
    }
}
