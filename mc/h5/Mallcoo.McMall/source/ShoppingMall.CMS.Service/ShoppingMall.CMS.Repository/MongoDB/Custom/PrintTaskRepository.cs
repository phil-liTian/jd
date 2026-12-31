using MongoDB.Driver;
using ShoppingMall.Entity.Custom.ERP;
using ShoppingMall.Repository.Mongo;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingMall.CMS.Repository.MongoDB.Custom
{
    /// <summary>
    /// 打印任务
    /// </summary>
    public class PrintTaskRepository : ShoppingMallCustomBaseRep_Mongo<PrintTask, long>
    {
        #region 修改任务数据
        /// <summary>
        /// 修改任务数据
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="originalAreaNo">原来的产线</param>
        /// <param name="areaNo">变更后的产线</param>
        public void ResetPrintTaskByAreaNo(long mallID,string originalAreaNo, string areaNo)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.MallId, mallID),
                                Filter.Eq(x => x.AreaNo, originalAreaNo),
                                Filter.Or(
                                       Filter.Eq(x => x.TaskStatus, 1),
                                       Filter.Eq(x => x.TaskStatus, 2) // 已完成与失败的不处理
                                    )
                );
            var update = Update.Set(x => x.AreaNo, areaNo)
                               .Set(x => x.UpdateTime,DateTime.Now)
                               .Set(x => x.Remark,$"由[{originalAreaNo}]产线变更为[{areaNo}]");
            //base.UpdateMany()
        }
        #endregion
    }
}
