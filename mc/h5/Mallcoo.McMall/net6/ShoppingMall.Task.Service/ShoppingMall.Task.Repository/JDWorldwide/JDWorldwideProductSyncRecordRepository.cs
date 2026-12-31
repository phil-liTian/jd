using MongoDB.Driver;
using ShoppingMall.Entity;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository
{
    public class JDWorldwideProductSyncRecordRepository : ShoppingMallBaseRepository_Mongo<JDWorldwideProductSyncRecord, string>
    {
        /// <summary>
        /// 获取同步记录
        /// </summary>
        /// <param name="limit"></param>
        /// <param name="executeCount"></param>
        /// <returns></returns>
        public JDWorldwideProductSyncRecord GetRecord()
        {
            var record = base.Get(x => true);

            if (record == null)
            {
                record = new JDWorldwideProductSyncRecord()
                {
                    LastSyncTime = DateTime.MinValue// 新增的数据为最小时间
                };

                base.Insert(record);
            }

            return record;
        }
    }
}
