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
    /// 本地打印中心
    /// </summary>
    public class PrintProgramRepository : ShoppingMallCustomBaseRep_Mongo<PrintProgram, long>
    {
        /// <summary>
        /// 获取商场下的产线配置
        /// </summary>
        /// <param name="mallID">商场ID</param>
        /// <param name="isSearchNormalStatus">是否只查询正常状态的</param>
        /// <returns></returns>
        public List<PrintProgram> GetList(long mallID,bool isSearchNormalStatus = false)
        {
            var filter = Filter.Eq(x => x.MallID, mallID);
            if (!isSearchNormalStatus)
            {

                filter = Filter.And(
                                filter,
                                Filter.Ne(x => x.Status, -1)
                    );
            }
            else
            {
                filter = Filter.And(
                                filter,
                                Filter.Eq(x => x.Status , 1)
                    );
            }          
            return base.GetList(filter: filter);
        }
        /// <summary>
        /// 更改状态
        /// </summary>
        /// <param name="id">主键ID</param>
        /// <param name="lineStatus">当前产线状态</param>
        /// <param name="changeStatus">更改状态</param>
        /// <param name="userId">操作人ID</param>
        /// <param name="userName">操作人</param>
        /// <returns></returns>
        public PrintProgram UpdateStatus(long id,long lineStatus,long changeStatus,long userId,string userName)
        {
            var filter = Filter.And(
                                Filter.Eq(x => x.ID, id),
                                Filter.Eq(x => x.Status, lineStatus)
                );
            var update = Update.Set(x => x.Status, changeStatus)
                               .Set(x => x.Updator,userName)
                               .Set(x => x.UpdatorID,userId)
                               .Set(x => x.UpdateTime,DateTime.Now)
                               ;
            return base.FindOneAndUpdate(filter: filter, update: update);
        }

    }
}
