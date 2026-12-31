using MongoDB.Driver;
using ShoppingMall.Entity.JDHK;
using ShoppingMall.Enum;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.Task.Repository.JDHK
{
    public class JDPOPHKImportRecordRepository : ShoppingMallBaseRepository_Mongo<JDPOPHKImportRecord, string>
    {
        /// <summary>
        /// 获取可执行任务
        /// </summary>
        /// <param name="limit"></param>
        /// <returns></returns>
        public List<JDPOPHKImportRecord> GetList(int limit) {
            var filter = Filter.Where(x => x.Status == Mallcoo.Lib.Enum.Status.Normal && x.ImportStatus == Enum.ImportStatusEnum.UnImport);
            var sort = Sort.Ascending(x => x.CreateTime);
            var project = Projection.Include(x => x.ID);
            return this.GetList(filter: filter, sort: sort, limit: limit, readPreference: MongoDB.Driver.ReadPreference.PrimaryPreferred);
        }

        /// <summary>
        /// 更新状态
        /// </summary>
        /// <param name="ids"></param>
        /// <param name="importStatus"></param>
        public void UpdateStatus(List<string> ids, ImportStatusEnum importStatus) {
            UpdateMany(x => ids.Contains(x.ID), x => x.Set(t => t.ImportStatus, importStatus).Inc(t => t.Count, 1).Set(t=>t.UpdateTime,DateTime.Now));
        }
        
        /// <summary>
        /// 更新状态
        /// </summary>
        /// <param name="id"></param>
        /// <param name="importStatus"></param>
        public void UpdateStatus(string id, ImportStatusEnum importStatus,string msg) {
            DateTime? now = null;
            if (importStatus == ImportStatusEnum.Imported) {
                now = DateTime.Now;
            }
            UpdateOne(x => id==x.ID, x => x.Set(t => t.ImportStatus, importStatus).Set(t=>t.Message,msg).Set(t=>t.ImportTime,now).Set(t=>t.UpdateTime,DateTime.Now));
        }
    }
}
