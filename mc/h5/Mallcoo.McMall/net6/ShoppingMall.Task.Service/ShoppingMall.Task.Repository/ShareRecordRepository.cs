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
    public class ShareRecordRepository : ShoppingMallBaseRepository_Mongo<ShareRecord, long>
    {

        /// <summary>
        /// 获取待推送数据
        /// </summary>
        /// <param name="count"></param>
        /// <returns></returns>
        public List<ShareRecord> GetList(int count) {
            var endTime=DateTime.Now;
            var startTime = endTime.AddDays(-1);
            var filter = Filter.Where(x => x.Pushed==false && x.CreateTime>startTime&& x.CreateTime< endTime);
            var sort = Sort.Ascending(x => x.CreateTime);
            return GetList(filter:filter, sort:sort, limit:count);
        }

        /// <summary>
        /// 更新记录
        /// </summary>
        /// <param name="id"></param>
        /// <param name="pushed"></param>
        public void UpdateRecord(long id,bool pushed) {
            this.UpdateOne(x => x.ID == id,x=>x.Set(t=>t.Pushed,pushed).Set(t=>t.UpdateTime,DateTime.Now));
        }
    }
}
