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
    public class JDCPTProductSyncRecordRepository : ShoppingMallBaseRepository_Mongo<JDCPTProductSyncRecord, string>
    {
        /// <summary>
        /// 获取同步记录
        /// </summary>
        /// <param name="limit"></param>
        /// <param name="executeCount"></param>
        /// <returns></returns>
        public JDCPTProductSyncRecord GetRecord()
        {
            var record = base.Get(x => true);

            if (record == null)
            {
                record = new JDCPTProductSyncRecord() {
                    LastSyncTime = DateTime.MinValue// 新增的数据为最小时间
                };

                base.Insert(record);
            }

            return record;
         }
    }
}
